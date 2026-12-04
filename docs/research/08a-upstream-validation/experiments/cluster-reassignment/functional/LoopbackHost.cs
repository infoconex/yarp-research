// Test-only public host. No external network or production changes.
using System.Collections.Concurrent;
using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Options;
using Yarp.ReverseProxy;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Forwarder;
using Yarp.ReverseProxy.Health;
using Yarp.ReverseProxy.Model;
using Yarp.Research.ClusterReassignment;

internal sealed record HostSettings(bool EmptyB=false,bool DefaultPipeline=false,bool Auth=false,bool Guard=false,
    bool PassiveA=false,bool PassiveB=false,bool ActualHealth=false,string RateA=".8",string RateB=".2",
    bool AffA=false,bool AffB=false,string PolicyA="HashCookie",string PolicyB="Cookie",string Failure="Redistribute");
internal sealed class LabRequest
{
    internal readonly string Id,Mode,Outcome,Identity;
    internal readonly bool Fixed,Hold;
    internal readonly string? Cookie;
    internal readonly CancellationTokenSource Cancel=new();
    internal readonly TaskCompletionSource<bool> Entered=LoopbackHost.Signal(),Release=LoopbackHost.Signal(),Completed=LoopbackHost.Signal();
    internal readonly ConcurrentQueue<string> Policies=new();
    internal Task<LabResponse>? Task;
    internal Hit? Hit;
    internal ClusterState? RouteState,EffectiveState;
    internal ClusterModel? Model;
    internal DestinationState? Destination;
    internal string? Endpoint,EndpointPolicy,Route,Error,ExceptionType;
    internal bool ClientCanceled,ResponseStarted;
    internal int BackendCalls,ForwarderCalls,ServerStatus;
    internal LabRequest(string id,string mode,string outcome,string identity,bool fixedCandidate,bool hold,string? cookie)
    {Id=id;Mode=mode;Outcome=outcome;Identity=identity;Fixed=fixedCandidate;Hold=hold;Cookie=cookie;}
}
internal sealed record Hit(string Destination,string Host,string Cluster,int Handler,string Marker,string Version);
internal sealed record LabResponse(int? Status,string Body,string[] Cookies,LabRequest Request);
internal sealed record HealthOutput(ClusterState State,DestinationState Destination,DestinationHealth Health,TimeSpan Period);
internal sealed record PassiveCall(ClusterState State,DestinationState Destination,string? Error,bool Canceled,int DestinationCount);
internal sealed class LoopbackHost : IAsyncDisposable
{
    internal static readonly TimeSpan Gate=TimeSpan.FromSeconds(5);
    internal static TaskCompletionSource<bool> Signal()=>new(TaskCreationOptions.RunContinuationsAsynchronously);
    internal readonly CrTrace Trace;
    internal readonly RecordedClock Clock;
    internal readonly CrTelemetry Telemetry;
    internal readonly HostSettings Settings;
    internal readonly ConcurrentQueue<HealthOutput> HealthOutputs=new();
    internal readonly ConcurrentQueue<PassiveCall> PassiveCalls=new();
    internal readonly ConcurrentQueue<(string Cluster,int Handler)> Disposals=new();
    private readonly ConcurrentDictionary<string,LabRequest> _requests=new();
    private readonly ConcurrentQueue<Task> _pendingHealth=new();
    private readonly Applied _applied=new();
    private readonly WebApplication _app;
    private readonly InMemoryConfigProvider _provider;
    private readonly IProxyStateLookup _lookup;
    private readonly AvailabilityRecorder _recorder;
    private readonly string _keys;
    private HttpClient? _client;
    private int _revision,_inflight;
    private static int _sequence;
    internal static int RequestsStarted=>Volatile.Read(ref _sequence);
    internal Uri Address=>_client!.BaseAddress!;
    internal ClusterState A=>Cluster("A");
    internal ClusterState B=>Cluster("B");
    internal ClusterState Cluster(string id)=>_lookup.TryGetCluster(id,out var c)?c:throw new InvalidOperationException("Missing cluster "+id);
    internal bool HasB=>_lookup.TryGetCluster("B",out _);
    private RouteModel Route(string id)=>_lookup.TryGetRoute(id,out var r)?r:throw new InvalidOperationException("Missing route "+id);
    // Read-only pinned implementation evidence, not a supported public API.
    internal static int Count(ClusterState state)
    {
        var counter=typeof(ClusterState).GetProperty("ConcurrencyCounter",BindingFlags.NonPublic|BindingFlags.Instance)?.GetValue(state)
            ?? throw new InvalidOperationException("Pinned counter accessor missing");
        return (int)(counter.GetType().GetProperty("Value")?.GetValue(counter)
            ?? throw new InvalidOperationException("Pinned count value missing"));
    }
    internal void Snapshot(string label,params ClusterState[] states)
    {
        Trace.Event("counts",new {label,clusters=states.Select(c=>new {state=Trace.Id(c),model=Trace.Id(c.Model),
            id=c.ClusterId,count=Count(c),destinations=c.DestinationsState.AllDestinations.Select(d=>new {state=Trace.Id(d),
                d.DestinationId,count=d.ConcurrentRequestCount,passive=d.Health.Passive.ToString()}).ToArray(),
            available=c.DestinationsState.AvailableDestinations.Select(d=>d.DestinationId).ToArray()}).ToArray()});
    }
    internal bool Zero(params ClusterState[] states)=>states.All(c=>Count(c)==0&&c.DestinationsState.AllDestinations.All(d=>d.ConcurrentRequestCount==0));
    internal bool Eligible(ClusterState c,DestinationState d)=>c.DestinationsState.AvailableDestinations.Contains(d);

    private sealed class Applied:IConfigChangeListener
    {
        private readonly ConcurrentDictionary<string,TaskCompletionSource<bool>> _events=new();
        internal Task Wait(string revision)=>_events.GetOrAdd(revision,_=>Signal()).Task.WaitAsync(Gate);
        public void ConfigurationLoaded(IReadOnlyList<IProxyConfig> configs){}
        public void ConfigurationApplied(IReadOnlyList<IProxyConfig> configs)
        {foreach(var c in configs)_events.GetOrAdd(c.RevisionId,_=>Signal()).TrySetResult(true);}
        public void ConfigurationLoadingFailed(IProxyConfigProvider provider,Exception exception)
        {foreach(var t in _events.Values)t.TrySetException(exception);}
        public void ConfigurationApplyingFailed(IReadOnlyList<IProxyConfig> configs,Exception exception)
        {foreach(var c in configs)_events.GetOrAdd(c.RevisionId,_=>Signal()).TrySetException(exception);}
    }
    private sealed class ManualActive:IActiveHealthCheckMonitor
    {
        public bool InitialProbeCompleted=>true;
        public Task CheckHealthAsync(IEnumerable<ClusterState> clusters)=>Task.CompletedTask;
    }
    private sealed class AvailabilityRecorder:IClusterDestinationsUpdater
    {
        private readonly IClusterDestinationsUpdater _actual;
        private readonly CrTrace _trace;
        private readonly object _lock=new();
        private readonly Dictionary<ClusterState,int> _versions=new();
        private readonly Dictionary<ClusterState,TaskCompletionSource<bool>> _signals=new();
        internal AvailabilityRecorder(IClusterDestinationsUpdater actual,CrTrace trace){_actual=actual;_trace=trace;}
        internal int Version(ClusterState c){lock(_lock)return _versions.GetValueOrDefault(c);}
        internal Task After(ClusterState c,int old)
        {
            lock(_lock)
            {
                if(_versions.GetValueOrDefault(c)>old)return Task.CompletedTask;
                if(!_signals.TryGetValue(c,out var s))_signals[c]=s=Signal();
                return s.Task.WaitAsync(Gate);
            }
        }
        private void Observe(ClusterState c,string kind)
        {
            lock(_lock)
            {
                _versions[c]=_versions.GetValueOrDefault(c)+1;
                _trace.Event(kind,new {cluster=c.ClusterId,state=_trace.Id(c),available=c.DestinationsState.AvailableDestinations
                    .Select(d=>new {d.DestinationId,state=_trace.Id(d)}).ToArray()});
                if(_signals.Remove(c,out var s))s.TrySetResult(true);
            }
        }
        public void UpdateAllDestinations(ClusterState c){_actual.UpdateAllDestinations(c);Observe(c,"all-destinations");}
        public void UpdateAvailableDestinations(ClusterState c){_actual.UpdateAvailableDestinations(c);Observe(c,"availability");}
    }
    private sealed class HealthRecorder:IDestinationHealthUpdater,IDisposable
    {
        private readonly LoopbackHost _host;
        private readonly IDestinationHealthUpdater _actual;
        private readonly AvailabilityRecorder _recorder;
        internal HealthRecorder(LoopbackHost host,IDestinationHealthUpdater actual,AvailabilityRecorder recorder)
        {_host=host;_actual=actual;_recorder=recorder;}
        public void SetPassive(ClusterState c,DestinationState d,DestinationHealth value,TimeSpan period)
        {
            int v=_recorder.Version(c);bool changed=d.Health.Passive!=value;
            _host.HealthOutputs.Enqueue(new(c,d,value,period));
            _host.Trace.Event("actual-policy-output",new {cluster=c.ClusterId,state=_host.Trace.Id(c),destination=d.DestinationId,
                destinationState=_host.Trace.Id(d),health=value.ToString(),period=period.TotalSeconds,time=_host.Clock.Now});
            _actual.SetPassive(c,d,value,period);
            if(changed)_host._pendingHealth.Enqueue(_recorder.After(c,v));
        }
        public void SetActive(ClusterState c,IEnumerable<NewActiveDestinationHealth> states)=>_actual.SetActive(c,states);
        public void Dispose(){if(_actual is IDisposable d)d.Dispose();}
    }
    private sealed class PassiveSpy:IPassiveHealthCheckPolicy
    {
        private readonly LoopbackHost _host;
        public string Name=>"ResearchSpy";
        internal PassiveSpy(LoopbackHost host)=>_host=host;
        public void RequestProxied(HttpContext context,ClusterState c,DestinationState d)
        {
            var call=new PassiveCall(c,d,context.GetForwarderErrorFeature()?.Error.ToString(),context.RequestAborted.IsCancellationRequested,d.ConcurrentRequestCount);
            _host.PassiveCalls.Enqueue(call);
            _host.Trace.Event("passive-spy",new {cluster=c.ClusterId,state=_host.Trace.Id(c),destination=d.DestinationId,
                destinationState=_host.Trace.Id(d),call.Error,call.Canceled,call.DestinationCount});
        }
    }
    private sealed class LoggerProvider:ILoggerProvider
    {
        private readonly CrTrace _trace;
        internal LoggerProvider(CrTrace trace)=>_trace=trace;
        public ILogger CreateLogger(string category)=>new Entry(_trace,category);
        public void Dispose(){}
        private sealed class Entry:ILogger
        {
            private readonly CrTrace _trace;private readonly string _category;
            internal Entry(CrTrace t,string c){_trace=t;_category=c;}
            public IDisposable? BeginScope<TState>(TState state) where TState:notnull=>null;
            public bool IsEnabled(LogLevel level)=>_category.StartsWith("Yarp.ReverseProxy",StringComparison.Ordinal);
            public void Log<TState>(LogLevel level,EventId id,TState state,Exception? error,Func<TState,Exception?,string> formatter)
            {
                if(!IsEnabled(level))return;
                // Do not persist raw logger messages/headers/cookies; selected identity fields only.
                var fields=state is IEnumerable<KeyValuePair<string,object?>> pairs
                    ?pairs.Where(x=>x.Key is "clusterId" or "routeId" or "destinationId" or "policy").ToDictionary(x=>x.Key,x=>x.Value?.ToString())
                    :new Dictionary<string,string?>();
                _trace.Event("product-log",new {category=_category,eventId=id.Id,eventName=id.Name,level=level.ToString(),fields});
            }
        }
    }
    private sealed class Factory:IForwarderHttpClientFactory
    {
        private readonly LoopbackHost _host;
        internal Factory(LoopbackHost host)=>_host=host;
        public HttpMessageInvoker CreateClient(ForwarderHttpClientContext context)
        {
            if(context.OldClient is not null&&context.OldConfig==context.NewConfig)return context.OldClient;
            var handler=new Handler(_host,context.ClusterId);
            var invoker=new HttpMessageInvoker(handler);
            _host.Trace.Event("invoker-created",new {cluster=context.ClusterId,invoker=_host.Trace.Id(invoker),handler=_host.Trace.Id(handler)});
            return invoker;
        }
        private sealed class Handler:HttpMessageHandler
        {
            private readonly LoopbackHost _host;private readonly string _cluster;
            internal Handler(LoopbackHost host,string cluster){_host=host;_cluster=cluster;}
            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage message,CancellationToken token)
            {
                var name=message.RequestUri?.Host??"";
                if(name is not ("a1.test" or "a2.test" or "b1.test" or "b2.test" or "b1v2.test"))
                    throw new InvalidOperationException("Non-lab destination rejected");
                var id=message.Headers.GetValues("X-Lab-Request").Single();
                var req=_host._requests[id];
                string d=name=="b1v2.test"?"b1":name.Split('.')[0];
                string marker=message.Headers.TryGetValues("X-Lab-Route",out var markers)?markers.Single():"";
                var hit=new Hit(d,name,_cluster,_host.Trace.Id(this),marker,message.Version.ToString());
                req.Hit=hit;
                if(Interlocked.Increment(ref req.BackendCalls)!=1)throw new InvalidOperationException("Unexpected backend retry");
                _host.Trace.Event("backend",new {id,hit,time=_host.Clock.Now});
                req.Entered.TrySetResult(true);
                if(req.Hold)await req.Release.Task.WaitAsync(Gate,token);
                if(req.Outcome=="client-cancel")
                {
                    await Task.Delay(Timeout.InfiniteTimeSpan,token).WaitAsync(Gate);
                    throw new InvalidOperationException("Client cancellation was not observed");
                }
                if(req.Outcome=="transport")throw new HttpRequestException("Synthetic transport failure");
                if(req.Outcome=="timeout")throw new OperationCanceledException("Synthetic ConnectTimeout from scripted transport");
                return new HttpResponseMessage(req.Outcome=="http500"?HttpStatusCode.InternalServerError:HttpStatusCode.OK)
                    {Content=new StringContent(d),Version=HttpVersion.Version11};
            }
            protected override void Dispose(bool disposing)
            {
                if(disposing){_host.Disposals.Enqueue((_cluster,_host.Trace.Id(this)));_host.Trace.Event("handler-disposed",new {cluster=_cluster,handler=_host.Trace.Id(this)});}
                base.Dispose(disposing);
            }
        }
    }
    private sealed class ForwarderProbe:IHttpForwarder
    {
        private readonly LoopbackHost _host;private readonly IHttpForwarder _actual;
        internal ForwarderProbe(LoopbackHost host,IHttpForwarder actual){_host=host;_actual=actual;}
        public async ValueTask<ForwarderError> SendAsync(HttpContext context,string prefix,HttpMessageInvoker invoker,ForwarderRequestConfig options,HttpTransformer transformer)
        {
            var req=Get(context);var feature=context.GetReverseProxyFeature();
            var activity=System.Diagnostics.Activity.Current;
            if(activity?.Source.Name=="Yarp.ReverseProxy")activity.SetTag("lab.request",req.Id);
            req.Destination=feature.ProxiedDestination;req.RouteState=feature.Route.Cluster;req.Model=feature.Cluster;
            req.EffectiveState=feature.Cluster.Config.ClusterId=="A"?_host.A:_host.B;
            if(Interlocked.Increment(ref req.ForwarderCalls)!=1)throw new InvalidOperationException("Unexpected forwarder retry");
            _host.Trace.Event("forwarder-entry",new {id=req.Id,prefix,route=feature.Route.Config.RouteId,routeState=_host.Trace.Id(req.RouteState),
                model=_host.Trace.Id(feature.Cluster),invoker=_host.Trace.Id(invoker),transformer=_host.Trace.Id(transformer),
                timeout=options.ActivityTimeout?.TotalSeconds,selected=_host.Trace.Id(req.Destination)});
            if(req.Outcome is "throw" or "cancel-throw")
            {
                // Explicit test seam at middleware -> IHttpForwarder boundary; not a native transport exception.
                req.Entered.TrySetResult(true);
                if(req.Hold)await req.Release.Task.WaitAsync(Gate);
                if(req.Outcome=="cancel-throw")
                {
                    await Task.Delay(Timeout.InfiniteTimeSpan,context.RequestAborted).WaitAsync(Gate);
                    throw new InvalidOperationException("Expected canceled request");
                }
                throw new InvalidOperationException("Synthetic forwarder-boundary exception");
            }
            return await _actual.SendAsync(context,prefix,invoker,options,transformer);
        }
    }
    private sealed class SyntheticAuthentication:AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public SyntheticAuthentication(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger,UrlEncoder encoder)
            :base(options,logger,encoder){}
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var request=Get(Context);
            if(request.Identity=="anonymous")return Task.FromResult(AuthenticateResult.NoResult());
            var claims=new List<Claim>{new(ClaimTypes.Name,"synthetic")};
            if(request.Identity is "A" or "both")claims.Add(new("read","A"));
            if(request.Identity is "B" or "both")claims.Add(new("read","B"));
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name)),Scheme.Name)));
        }
    }
    private static LabRequest Get(HttpContext context)=>(LabRequest)context.Items[typeof(LabRequest)]!;
    private static void Decorate<T>(IServiceCollection services,Func<IServiceProvider,T,T> wrapper) where T:class
    {
        var descriptor=services.Single(x=>x.ServiceType==typeof(T));
        var type=descriptor.ImplementationType??throw new InvalidOperationException("Unexpected upstream registration "+typeof(T));
        services.Remove(descriptor);
        services.AddSingleton<T>(sp=>wrapper(sp,(T)ActivatorUtilities.CreateInstance(sp,type)));
    }
    private LoopbackHost(CrTrace trace,HostSettings settings)
    {
        Trace=trace;Settings=settings;Clock=new RecordedClock(trace);Telemetry=new CrTelemetry(trace);
        _keys=Path.Combine(Path.GetTempPath(),"cr-keys-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_keys);
        _provider=new InMemoryConfigProvider(Routes(true),Clusters(true,false,false),"r0");
        var builder=WebApplication.CreateBuilder(Array.Empty<string>());
        builder.WebHost.ConfigureKestrel(k=>k.Listen(IPAddress.Loopback,0,l=>l.Protocols=HttpProtocols.Http1));
        builder.Logging.ClearProviders();builder.Logging.SetMinimumLevel(LogLevel.Trace);builder.Logging.AddProvider(new LoggerProvider(trace));
        builder.Services.AddSingleton<IActiveHealthCheckMonitor>(new ManualActive());
        builder.Services.AddSingleton<TimeProvider>(Clock);
        builder.Services.AddSingleton<IProxyConfigProvider>(_provider);
        builder.Services.AddSingleton<IConfigChangeListener>(_applied);
        builder.Services.AddSingleton<IForwarderHttpClientFactory>(new Factory(this));
        builder.Services.AddReverseProxy();
        builder.Services.AddSingleton<IPassiveHealthCheckPolicy>(new PassiveSpy(this));
        builder.Services.Configure<TransportFailureRateHealthPolicyOptions>(o=>
        {o.DetectionWindowSize=TimeSpan.FromSeconds(3);o.MinimalTotalCountThreshold=4;o.DefaultFailureRateLimit=.2;});
        builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(_keys));
        builder.Services.AddAuthentication("Lab").AddScheme<AuthenticationSchemeOptions,SyntheticAuthentication>("Lab",_=>{});
        builder.Services.AddAuthorization(options=>
        {
            foreach(string side in new[]{"A","B"})
                options.AddPolicy("Read"+side,p=>p.RequireAuthenticatedUser().RequireAssertion(c=>
                {
                    if(c.Resource is HttpContext hc)
                    {
                        var req=Get(hc);req.Policies.Enqueue("Read"+side);
                        Trace.Event("authorization-policy",new {id=req.Id,policy="Read"+side,allowed=c.User.HasClaim("read",side)});
                    }
                    return c.User.HasClaim("read",side);
                }));
        });
        Decorate<IClusterDestinationsUpdater>(builder.Services,(_,actual)=>new AvailabilityRecorder(actual,trace));
        Decorate<IDestinationHealthUpdater>(builder.Services,(sp,actual)=>new HealthRecorder(this,actual,(AvailabilityRecorder)sp.GetRequiredService<IClusterDestinationsUpdater>()));
        Decorate<IHttpForwarder>(builder.Services,(_,actual)=>new ForwarderProbe(this,actual));
        _app=builder.Build();
        _lookup=_app.Services.GetRequiredService<IProxyStateLookup>();
        _recorder=(AvailabilityRecorder)_app.Services.GetRequiredService<IClusterDestinationsUpdater>();
        _app.Use(async(context,next)=>
        {
            var key=context.Request.Headers["X-Lab-Request"].ToString();
            if(!_requests.TryGetValue(key,out var req)){context.Response.StatusCode=400;return;}
            context.Items[typeof(LabRequest)]=req;
            try{await next(context);}
            catch(Exception ex){req.ExceptionType=ex.GetType().Name;throw;}
            finally
            {
                var f=context.Features.Get<IReverseProxyFeature>();
                req.Endpoint=context.GetEndpoint()?.DisplayName;
                req.EndpointPolicy=context.GetEndpoint()?.Metadata.GetMetadata<IAuthorizeData>()?.Policy;
                req.Route=f?.Route.Config.RouteId;req.Error=context.GetForwarderErrorFeature()?.Error.ToString();
                req.Destination??=f?.ProxiedDestination;req.ServerStatus=context.Response.StatusCode;
                req.ClientCanceled=context.RequestAborted.IsCancellationRequested;req.ResponseStarted=context.Response.HasStarted;
                Trace.Event("http-completed",new {id=req.Id,req.Endpoint,req.EndpointPolicy,req.Route,req.Error,
                    req.ExceptionType,req.ServerStatus,req.ClientCanceled,req.ResponseStarted,req.BackendCalls,req.ForwarderCalls,
                    policies=req.Policies.ToArray(),destination=Trace.Id(req.Destination),routeState=Trace.Id(req.RouteState),model=Trace.Id(req.Model)});
                req.Completed.TrySetResult(true);
            }
        });
        _app.UseRouting();_app.UseAuthentication();_app.UseAuthorization();
        if(Settings.DefaultPipeline)_app.MapReverseProxy();
        else _app.MapReverseProxy(pipeline=>
        {
            pipeline.Use(async(context,next)=>
            {
                var req=Get(context);var f=context.GetReverseProxyFeature();
                var activity=System.Diagnostics.Activity.Current;
                if(activity?.Source.Name=="Yarp.ReverseProxy")activity.SetTag("lab.request",req.Id);
                if(req.Mode is "C" or "R")
                {
                    if(Settings.Guard)
                    {
                        var auth=context.RequestServices.GetRequiredService<IAuthorizationService>();
                        var allowed=await auth.AuthorizeAsync(context.User,context,"ReadB");
                        Trace.Event("target-guard",new {id=req.Id,target="B",allowed=allowed.Succeeded});
                        if(!allowed.Succeeded){context.Response.StatusCode=403;return;}
                    }
                    if(req.Mode=="C")context.ReassignProxyRequest(B);
                    else context.ReassignProxyRequest(Route("rB"),B);
                    f=context.GetReverseProxyFeature();
                }
                f.AvailableDestinations=f.AvailableDestinations.OrderBy(d=>d.DestinationId,StringComparer.Ordinal).ToArray();
                Trace.Event("feature",new {id=req.Id,mode=req.Mode,endpoint=context.GetEndpoint()?.DisplayName,
                    route=f.Route.Config.RouteId,routeState=Trace.Id(f.Route.Cluster),model=Trace.Id(f.Cluster),cluster=f.Cluster.Config.ClusterId,
                    all=f.AllDestinations.Select(d=>new {d.DestinationId,state=Trace.Id(d)}).ToArray(),
                    candidates=f.AvailableDestinations.Select(d=>new {d.DestinationId,state=Trace.Id(d)}).ToArray()});
                if(req.Fixed&&f.AvailableDestinations.Count>1)f.AvailableDestinations=new[]{f.AvailableDestinations[0]};
                await next(context);
            });
            pipeline.UseSessionAffinity();pipeline.UseLoadBalancing();pipeline.UsePassiveHealthChecks();
        });
    }
    private RouteConfig[] Routes(bool includeB)=>new[]{"A","B"}.Where(x=>x=="A"||includeB).Select(x=>new RouteConfig
    {
        RouteId="r"+x,ClusterId=x,Match=new RouteMatch{Path="/"+x.ToLowerInvariant()+"/{**rest}"},
        AuthorizationPolicy=Settings.Auth?"Read"+x:null,
        Transforms=new IReadOnlyDictionary<string,string>[]{new Dictionary<string,string>{{"RequestHeader","X-Lab-Route"},{"Set",x}}}
    }).ToArray();
    private ClusterConfig[] Clusters(bool includeB,bool changed,bool retired)=>new[]{"A","B"}.Where(x=>x=="A"||includeB).Select(x=>
    {
        bool a=x=="A";string lower=x.ToLowerInvariant();
        var destinations=new Dictionary<string,DestinationConfig>();
        if(a||!Settings.EmptyB)
        {
            if(a||!retired)destinations[lower+"1"]=new DestinationConfig{Address="http://"+(a?"a1":changed?"b1v2":"b1")+".test/"};
            destinations[lower+"2"]=new DestinationConfig{Address="http://"+lower+"2.test/"};
        }
        return new ClusterConfig{ClusterId=x,Destinations=destinations,LoadBalancingPolicy="RoundRobin",
            HttpRequest=new ForwarderRequestConfig{ActivityTimeout=TimeSpan.FromSeconds(a?11:23),Version=HttpVersion.Version11,VersionPolicy=HttpVersionPolicy.RequestVersionExact},
            HttpClient=new HttpClientConfig{MaxConnectionsPerServer=!a&&changed?3:2},
            Metadata=new Dictionary<string,string>{[TransportFailureRateHealthPolicyOptions.FailureRateLimitMetadataName]=a?Settings.RateA:Settings.RateB},
            HealthCheck=new HealthCheckConfig{AvailableDestinationsPolicy="HealthyAndUnknown",Active=new ActiveHealthCheckConfig{Enabled=false},
                Passive=new PassiveHealthCheckConfig{Enabled=a?Settings.PassiveA:Settings.PassiveB,Policy=Settings.ActualHealth?"TransportFailureRate":"ResearchSpy",
                    ReactivationPeriod=TimeSpan.FromSeconds(a?5:20)}},
            SessionAffinity=new SessionAffinityConfig{Enabled=a?Settings.AffA:Settings.AffB,Policy=a?Settings.PolicyA:Settings.PolicyB,
                FailurePolicy=Settings.Failure,AffinityKeyName="Aff"+x,Cookie=new SessionAffinityCookieConfig{Path="/"+lower,HttpOnly=true,SameSite=SameSiteMode.Lax,SecurePolicy=CookieSecurePolicy.None}}};
    }).ToArray();
    internal static async Task<LoopbackHost> Start(CrTrace t,HostSettings settings)
    {
        var host=new LoopbackHost(t,settings);
        try
        {
            using var c=new CancellationTokenSource(Gate);await host._app.StartAsync(c.Token);
            await host._applied.Wait("r0");
            host._client=new HttpClient(new SocketsHttpHandler{UseProxy=false,UseCookies=false})
            {BaseAddress=new Uri(host._app.Urls.Single()),Timeout=Timeout.InfiniteTimeSpan,
                DefaultRequestVersion=HttpVersion.Version11,DefaultVersionPolicy=HttpVersionPolicy.RequestVersionExact};
            t.Check("loopback HTTP only",host.Address.Host=="127.0.0.1"&&host.Address.Scheme=="http",control:true);
            host.Snapshot("initial",host.A,host.B);return host;
        }
        catch{await host.DisposeAsync();throw;}
    }
    internal async Task Reload(bool includeB=true,bool changed=false,bool retired=false)
    {
        string revision="r"+(++_revision);Task applied=_applied.Wait(revision);
        _provider.Update(Routes(includeB),Clusters(includeB,changed,retired),revision);await applied;
        Trace.Event("configuration-applied",new {revision,hasB=HasB,state=HasB?Trace.Id(B):0,model=HasB?Trace.Id(B.Model):0});
    }
    internal async Task DrainHealth(){while(_pendingHealth.TryDequeue(out var task))await task.WaitAsync(Gate);}
    internal void At(double seconds){Clock.Advance(seconds);Clock.FireDue();Snapshot("virtual-time "+seconds,A,B);}
    internal LabRequest Begin(string mode,string outcome="success",string identity="both",bool fixedCandidate=false,bool hold=false,string? cookie=null)
    {
        if(CrTrace.ControlOnly&&mode=="C")throw new InvalidOperationException("Cluster-only perturbation disabled");
        int count=Interlocked.Increment(ref _sequence);
        int cap=int.Parse(Environment.GetEnvironmentVariable("CR_REQUEST_LIMIT")??"0",System.Globalization.CultureInfo.InvariantCulture);
        if(count>cap)throw new InvalidOperationException("Remaining lane request cap reached");
        if(Interlocked.Increment(ref _inflight)>4){Interlocked.Decrement(ref _inflight);throw new InvalidOperationException("Inflight cap reached");}
        var req=new LabRequest(count.ToString(System.Globalization.CultureInfo.InvariantCulture),mode,outcome,identity,fixedCandidate,hold,cookie);
        _requests[req.Id]=req;Trace.Event("request-start",new {id=req.Id,mode,outcome,identity,time=Clock.Now});
        req.Task=SendCore(req);return req;
    }
    internal Task<LabResponse> Send(string mode,string outcome="success",string identity="both",bool fixedCandidate=false,string? cookie=null)
        =>Begin(mode,outcome,identity,fixedCandidate,cookie:cookie).Task!;
    internal async Task Enter(LabRequest req)
    {
        await Task.WhenAny(req.Entered.Task,req.Task!).WaitAsync(Gate);
        if(!req.Entered.Task.IsCompletedSuccessfully)await req.Task!;
        Trace.Check("controlled entry reached",req.Entered.Task.IsCompletedSuccessfully,control:true);
    }
    internal async Task<LabResponse> Finish(LabRequest req,bool cancel=false)
    {
        if(cancel)req.Cancel.Cancel();req.Release.TrySetResult(true);return await req.Task!.WaitAsync(Gate);
    }
    private async Task<LabResponse> SendCore(LabRequest req)
    {
        try
        {
            using var message=new HttpRequestMessage(HttpMethod.Get,req.Mode=="NB"?"/b/x":"/a/x");
            message.Headers.Add("X-Lab-Request",req.Id);
            if(req.Cookie is not null)message.Headers.TryAddWithoutValidation("Cookie",req.Cookie);
            int? status=null;string body="";string[] cookies=Array.Empty<string>();
            try
            {
                using var response=await _client!.SendAsync(message,req.Cancel.Token).WaitAsync(Gate);
                status=(int)response.StatusCode;body=await response.Content.ReadAsStringAsync().WaitAsync(Gate);
                if(response.Headers.TryGetValues("Set-Cookie",out var values))cookies=values.ToArray();
            }
            catch(OperationCanceledException) when(req.Cancel.IsCancellationRequested){}
            await req.Completed.Task.WaitAsync(Gate);
            await DrainHealth();
            Trace.Check("at most one send and forwarder call",req.BackendCalls<=1&&req.ForwarderCalls<=1,control:true);
            Trace.Event("response",new {id=req.Id,status,body,selected=req.Hit?.Destination,
                cookies=cookies.Select(CookieEvidence).ToArray()});
            return new LabResponse(status,body,cookies,req);
        }
        finally{Interlocked.Decrement(ref _inflight);}
    }
    internal static object CookieEvidence(string value)
    {
        string pair=value.Split(';')[0];int eq=pair.IndexOf('=');
        return new {name=eq<0?pair:pair[..eq],valueSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(eq<0?"":pair[(eq+1)..]))).ToLowerInvariant(),
            attributes=value.Split(';').Skip(1).Select(x=>x.Trim()).ToArray()};
    }
    public async ValueTask DisposeAsync()
    {
        foreach(var req in _requests.Values){req.Release.TrySetResult(true);if(req.Task?.IsCompleted!=true)req.Cancel.Cancel();}
        _client?.Dispose();
        try{using var c=new CancellationTokenSource(Gate);await _app.StopAsync(c.Token);}
        finally{await _app.DisposeAsync();Telemetry.Dispose();foreach(var req in _requests.Values)req.Cancel.Dispose();Directory.Delete(_keys,true);}
    }
}
