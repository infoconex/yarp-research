// Public-API functional host. Synthetic loopback only; no product source modifications.
using System.Collections.Concurrent;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Yarp.ReverseProxy;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Forwarder;
using Yarp.ReverseProxy.Health;
using Yarp.ReverseProxy.Model;
using Yarp.Research.PassiveHealth;

internal static class Program
{
    private static readonly TimeSpan Gate = TimeSpan.FromSeconds(5);
    private static readonly DestinationHealth U = DestinationHealth.Unhealthy;
    private static readonly DestinationHealth H = DestinationHealth.Healthy;
    private static readonly DestinationHealth N = DestinationHealth.Unknown;

    public static async Task<int> Main(string[] args)
    {
        var trace = new Trace();
        try
        {
            var assembly = typeof(IDestinationHealthUpdater).Assembly;
            trace.Event("identity", new { runtime = Environment.Version.ToString(), core = typeof(object).Assembly.Location,
                aspnet = typeof(WebApplication).Assembly.Location, product = assembly.Location,
                informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion,
                productSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assembly.Location))).ToLowerInvariant() });
            if (args.Length != 1) throw new InvalidOperationException("Exactly one case required");
            switch (args[0])
            {
                case "identity": return 0;
                case "PH07": await Removal(trace); break;
                case "PH12": await Strict(trace); break;
                case "PH13": await Panic(trace); break;
                case "PH14": await ActualPolicy(trace); break;
                case "PH15": await Active(trace); break;
                default: throw new InvalidOperationException("Unknown case");
            }
            trace.Event("scenario-completed", new { failures = trace.Failures.ToArray() });
            return trace.Failures.Count == 0 ? 0 : 1;
        }
        catch (Exception ex)
        {
            trace.Event("infrastructure-or-control-failure", new { exception = ex.ToString() });
            Console.Error.WriteLine(ex);
            return 2;
        }
    }

    private sealed class ManualActiveMonitor : IActiveHealthCheckMonitor
    {
        public bool InitialProbeCompleted => true;
        public Task CheckHealthAsync(IEnumerable<ClusterState> clusters) => Task.CompletedTask;
    }
    private sealed class NeutralPolicy : IPassiveHealthCheckPolicy
    {
        public string Name => "ResearchNeutral";
        public void RequestProxied(HttpContext context, ClusterState cluster, DestinationState destination) { }
    }
    private sealed class AppliedListener : IConfigChangeListener
    {
        private readonly ConcurrentDictionary<string, TaskCompletionSource<bool>> _events = new();
        public Task WaitFor(string revision) => _events.GetOrAdd(revision, _ => NewSignal()).Task.WaitAsync(Gate);
        public void ConfigurationLoaded(IReadOnlyList<IProxyConfig> configs) { }
        public void ConfigurationApplied(IReadOnlyList<IProxyConfig> configs)
        {
            foreach (var c in configs) _events.GetOrAdd(c.RevisionId, _ => NewSignal()).TrySetResult(true);
        }
        public void ConfigurationLoadingFailed(IProxyConfigProvider provider, Exception exception)
        { foreach (var t in _events.Values) t.TrySetException(exception); }
        public void ConfigurationApplyingFailed(IReadOnlyList<IProxyConfig> configs, Exception exception)
        { foreach (var c in configs) _events.GetOrAdd(c.RevisionId, _ => NewSignal()).TrySetException(exception); }
    }
    private static TaskCompletionSource<bool> NewSignal() => new(TaskCreationOptions.RunContinuationsAsynchronously);
    private sealed class Ids
    {
        private readonly Dictionary<object,int> _ids = new(ReferenceEqualityComparer.Instance);
        public int Get(object item)
        {
            lock (_ids)
            {
                if (!_ids.TryGetValue(item, out int n)) _ids.Add(item, n = _ids.Count + 1);
                return n;
            }
        }
    }
    private sealed class Recorder : IClusterDestinationsUpdater
    {
        private readonly IClusterDestinationsUpdater _actual;
        private readonly Trace _trace;
        private readonly Ids _ids;
        private readonly object _lock = new();
        private readonly Dictionary<ClusterState,int> _counts = new();
        private readonly Dictionary<ClusterState,TaskCompletionSource<bool>> _signals = new();
        public Recorder(IClusterDestinationsUpdater actual, Trace trace, Ids ids) { _actual=actual; _trace=trace; _ids=ids; }
        public int Version(ClusterState c) { lock (_lock) return _counts.GetValueOrDefault(c); }
        public Task After(ClusterState c, int old)
        {
            lock (_lock)
            {
                if (_counts.GetValueOrDefault(c) > old) return Task.CompletedTask;
                if (!_signals.TryGetValue(c, out var t)) _signals[c] = t = NewSignal();
                return t.Task.WaitAsync(Gate);
            }
        }
        private void Observe(ClusterState c, string kind)
        {
            lock (_lock)
            {
                _counts[c] = _counts.GetValueOrDefault(c) + 1;
                _trace.Event(kind, new { cluster = _ids.Get(c),
                    all = c.DestinationsState.AllDestinations.Select(d => new { d.DestinationId, id = _ids.Get(d) }).ToArray(),
                    available = c.DestinationsState.AvailableDestinations.Select(d => new { d.DestinationId, id = _ids.Get(d) }).ToArray() });
                if (_signals.Remove(c, out var t)) t.TrySetResult(true);
            }
        }
        public void UpdateAllDestinations(ClusterState c) { _actual.UpdateAllDestinations(c); Observe(c,"all-destinations"); }
        public void UpdateAvailableDestinations(ClusterState c) { _actual.UpdateAvailableDestinations(c); Observe(c,"availability"); }
    }
    private sealed class ProductLogger : ILoggerProvider
    {
        private readonly Trace _trace;
        public readonly ConcurrentQueue<string> Resets = new();
        public ProductLogger(Trace trace) => _trace=trace;
        public ILogger CreateLogger(string category) => new EntryLogger(this, category);
        public void Dispose() { }
        private sealed class EntryLogger : ILogger
        {
            private readonly ProductLogger _owner;
            private readonly string _category;
            public EntryLogger(ProductLogger owner,string category) { _owner=owner; _category=category; }
            public IDisposable? BeginScope<TState>(TState state) where TState:notnull => null;
            public bool IsEnabled(LogLevel level) => _category.StartsWith("Yarp.ReverseProxy.Health", StringComparison.Ordinal);
            public void Log<TState>(LogLevel level,EventId id,TState state,Exception? exception,Func<TState,Exception?,string> formatter)
            {
                if (!IsEnabled(level)) return;
                var message=formatter(state,exception);
                if (message.Contains("is reset to 'Unknown",StringComparison.Ordinal)) _owner.Resets.Enqueue(message);
                _owner._trace.Event("product-log",new { category=_category,id=id.Id,name=id.Name,message });
            }
        }
    }
    private sealed record Hit(string Destination,bool Failed);
    private sealed class FakeFactory : IForwarderHttpClientFactory
    {
        private readonly Host _host;
        public FakeFactory(Host host) => _host=host;
        public HttpMessageInvoker CreateClient(ForwarderHttpClientContext context)
            => new(new Handler(_host));
        private sealed class Handler : HttpMessageHandler
        {
            private readonly Host _host;
            public Handler(Host host) => _host=host;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
            {
                var name = request.RequestUri?.Host;
                if (name != "a.test" && name != "b.test" && name != "d.test") throw new InvalidOperationException("Unexpected fake URI");
                string id=name[..1]; bool failed=_host.Fail(id);
                _host.Hits.Enqueue(new Hit(id,failed));
                _host.Trace.Event("backend",new { destination=id,failed, time=_host.Clock.Now,invoker=_host.Identities.Get(this) });
                if (failed) throw new HttpRequestException("Synthetic transport failure");
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content=new StringContent(id) });
            }
        }
    }

    private sealed class Host : IAsyncDisposable
    {
        public readonly Trace Trace;
        public readonly RecordedClock Clock;
        public readonly Ids Identities = new();
        public readonly ConcurrentQueue<Hit> Hits = new();
        public readonly ProductLogger Logger;
        public Func<string,bool> Fail = _ => false;
        private readonly AppliedListener _applied = new();
        private readonly ConcurrentDictionary<string,TaskCompletionSource<bool>> _requests = new();
        private readonly ConcurrentDictionary<string,ForwarderError> _errors = new();
        private readonly bool _panic, _actual, _active;
        private readonly int _period;
        private readonly InMemoryConfigProvider _provider;
        private readonly WebApplication _app;
        private readonly Recorder _recorder;
        private readonly IDestinationHealthUpdater _health;
        private readonly IProxyStateLookup _lookup;
        private HttpClient? _client;
        private int _requestId;
        private int _inflight;
        private int _revision;
        private readonly string _keyDirectory;

        private Host(Trace trace,bool panic,bool actual,bool active,int period)
        {
            Trace=trace; Clock=new RecordedClock(trace); Logger=new ProductLogger(trace);
            _panic=panic; _actual=actual; _active=active; _period=period;
            _keyDirectory=Path.Combine(Path.GetTempPath(),"ph-keys-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_keyDirectory);
            _provider=new InMemoryConfigProvider(Routes(true),Clusters(true,true),"r0");
            var builder=WebApplication.CreateBuilder(Array.Empty<string>());
            builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback,0,l => l.Protocols=HttpProtocols.Http1));
            builder.Logging.ClearProviders(); builder.Logging.SetMinimumLevel(LogLevel.Trace); builder.Logging.AddProvider(Logger);
            // Register before AddReverseProxy: prevent autonomous active probe registration.
            builder.Services.AddSingleton<IActiveHealthCheckMonitor>(new ManualActiveMonitor());
            builder.Services.AddSingleton<TimeProvider>(Clock);
            builder.Services.AddSingleton<IProxyConfigProvider>(_provider);
            builder.Services.AddSingleton<IConfigChangeListener>(_applied);
            builder.Services.AddSingleton<IForwarderHttpClientFactory>(new FakeFactory(this));
            builder.Services.AddReverseProxy();
            builder.Services.AddSingleton<IPassiveHealthCheckPolicy>(new NeutralPolicy());
            builder.Services.Configure<TransportFailureRateHealthPolicyOptions>(o =>
            { o.DetectionWindowSize=TimeSpan.FromSeconds(3); o.MinimalTotalCountThreshold=5; o.DefaultFailureRateLimit=.3; });
            builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(_keyDirectory));
            var descriptor=builder.Services.Single(x=>x.ServiceType==typeof(IClusterDestinationsUpdater));
            var type=descriptor.ImplementationType ?? throw new InvalidOperationException("Unexpected upstream updater registration");
            builder.Services.Remove(descriptor);
            builder.Services.AddSingleton<IClusterDestinationsUpdater>(sp =>
                new Recorder((IClusterDestinationsUpdater)ActivatorUtilities.CreateInstance(sp,type),Trace,Identities));
            _app=builder.Build();
            _recorder=(Recorder)_app.Services.GetRequiredService<IClusterDestinationsUpdater>();
            _health=_app.Services.GetRequiredService<IDestinationHealthUpdater>();
            _lookup=_app.Services.GetRequiredService<IProxyStateLookup>();
            _app.Use(async (context,next) =>
            {
                string id=context.Request.Headers["X-Research-Request"].ToString();
                try { await next(context); }
                finally
                {
                    var feature=context.Features.Get<IReverseProxyFeature>();
                    var error=context.Features.Get<IForwarderErrorFeature>();
                    if (error!=null) _errors[id]=error.Error;
                    Trace.Event("http-completed",new { id,status=context.Response.StatusCode,
                        selected=feature?.ProxiedDestination?.DestinationId,error=error?.Error.ToString(),time=Clock.Now });
                    if (_requests.TryGetValue(id,out var signal)) signal.TrySetResult(true);
                }
            });
            _app.MapReverseProxy(pipeline =>
            {
                pipeline.Use(async (context,next) =>
                {
                    var f=context.GetReverseProxyFeature();
                    // Normalize only candidate order; never alter membership or replace the load-balancing policy.
                    f.AvailableDestinations=f.AvailableDestinations.OrderBy(d=>d.DestinationId,StringComparer.Ordinal).ToArray();
                    Trace.Event("candidates",new { available=f.AvailableDestinations.Select(d=>d.DestinationId).ToArray(),time=Clock.Now });
                    await next(context);
                });
                pipeline.UseSessionAffinity();
                pipeline.UseLoadBalancing();
                pipeline.UsePassiveHealthChecks();
            });
        }
        public static async Task<Host> Start(Trace t,bool panic=false,bool actual=false,bool active=false,int period=10)
        {
            var host=new Host(t,panic,actual,active,period);
            try
            {
                using var cancel=new CancellationTokenSource(Gate);
                await host._app.StartAsync(cancel.Token);
                await host._applied.WaitFor("r0");
                host._client=new HttpClient(new SocketsHttpHandler { UseProxy=false })
                { BaseAddress=new Uri(host._app.Urls.Single()), Timeout=Gate,
                    DefaultRequestVersion=HttpVersion.Version11, DefaultVersionPolicy=HttpVersionPolicy.RequestVersionExact };
                t.Event("host-start",new { loopback=host._client.BaseAddress!.Host, activeMonitor="manual", seed=3083 });
                t.Check("loopback HTTP",host._client.BaseAddress.Host=="127.0.0.1",control:true);
                return host;
            }
            catch { await host.DisposeAsync(); throw; }
        }
        private static RouteConfig[] Routes(bool exists) => exists
            ? new[] { new RouteConfig { RouteId="probe",ClusterId="C",Match=new RouteMatch { Path="/probe" } } }
            : Array.Empty<RouteConfig>();
        private ClusterConfig[] Clusters(bool exists,bool b)
        {
            if (!exists) return Array.Empty<ClusterConfig>();
            var destinations=new Dictionary<string,DestinationConfig> { ["a"]=new() { Address="http://a.test/" } };
            if (b) destinations["b"]=new() { Address="http://b.test/" };
            return new[] { new ClusterConfig { ClusterId="C",Destinations=destinations,LoadBalancingPolicy="RoundRobin",
                HealthCheck=new HealthCheckConfig { AvailableDestinationsPolicy=_panic?"HealthyOrPanic":"HealthyAndUnknown",
                    Passive=new PassiveHealthCheckConfig { Enabled=true,Policy=_actual?"TransportFailureRate":"ResearchNeutral",ReactivationPeriod=TimeSpan.FromSeconds(_period) },
                    Active=new ActiveHealthCheckConfig { Enabled=_active,Policy="ConsecutiveFailures",Interval=TimeSpan.FromSeconds(60),
                        Timeout=TimeSpan.FromSeconds(5),Path="/probe" } } } };
        }
        public ClusterState C => _lookup.TryGetCluster("C",out var c)?c:throw new InvalidOperationException("Cluster C not applied");
        public DestinationState B => C.Destinations["b"];
        public DestinationState A => C.Destinations["a"];
        public async Task Reload(bool cluster,bool b)
        {
            string revision="r"+(++_revision);
            Task applied=_applied.WaitFor(revision);
            _provider.Update(Routes(cluster),Clusters(cluster,b),revision);
            await applied;
            Trace.Event("configuration-applied",new { revision,clusterPresent=_lookup.TryGetCluster("C",out var c),
                clusterId=c==null?(int?)null:Identities.Get(c),available=c?.DestinationsState.AvailableDestinations.Select(x=>Identities.Get(x)).ToArray() });
        }
        public bool HasCluster => _lookup.TryGetCluster("C",out _);
        public async Task Set(DestinationState d,DestinationHealth value)
        {
            var c=C; int n=_recorder.Version(c); bool changed=d.Health.Passive!=value;
            _health.SetPassive(c,d,value,TimeSpan.FromSeconds(_period));
            if (changed) await _recorder.After(c,n);
            Trace.Check("passive transition committed "+d.DestinationId+" "+value,d.Health.Passive==value,control:true);
            Observe("passive-transition");
        }
        public void SetActive(DestinationState d,DestinationHealth value)
        {
            _health.SetActive(C,new[] {new NewActiveDestinationHealth(d,value)});
            Trace.Check("active transition committed "+d.DestinationId,d.Health.Active==value,control:true);
            Observe("active-transition");
        }
        public void At(double time,bool fire=false)
        {
            Clock.Advance(time);
            if (fire) Clock.FireDue();
            if (HasCluster) Observe("clock");
        }
        public void Observe(string label)
        {
            var c=C;
            Trace.Event(label,new {time=Clock.Now,cluster=Identities.Get(c),
                state=c.DestinationsState.AllDestinations.Select(d=>new {id=Identities.Get(d),d.DestinationId,active=d.Health.Active.ToString(),passive=d.Health.Passive.ToString()}).ToArray(),
                available=c.DestinationsState.AvailableDestinations.Select(d=>d.DestinationId).ToArray()});
        }
        public bool Eligible(DestinationState d) => C.DestinationsState.AvailableDestinations.Contains(d);
        public int BResets => Logger.Resets.Count(m=>m.Contains("destination "+(char)96+"b"+(char)96,StringComparison.Ordinal));
        public async Task<(int Status,string Body,Hit? Hit,ForwarderError? Error)> Send()
        {
            if (Interlocked.Increment(ref _inflight)!=1) throw new InvalidOperationException("Serial request contract broken");
            string id=(++_requestId).ToString(System.Globalization.CultureInfo.InvariantCulture);
            int cap=int.Parse(Environment.GetEnvironmentVariable("PH_REQUEST_LIMIT")??"0",System.Globalization.CultureInfo.InvariantCulture);
            if (_requestId>cap) throw new InvalidOperationException("Remaining lane request cap reached");
            Trace.Event("request-start",new {id,time=Clock.Now});
            var signal=NewSignal(); _requests[id]=signal;
            var c=C; int ver=_recorder.Version(c); int hits=Hits.Count;
            var before=c.DestinationsState.AllDestinations.ToDictionary(x=>x,x=>x.Health.Passive);
            try
            {
                using var req=new HttpRequestMessage(HttpMethod.Get,"/probe");
                req.Headers.Add("X-Research-Request",id);
                using var response=await _client!.SendAsync(req).WaitAsync(Gate);
                string body=await response.Content.ReadAsStringAsync().WaitAsync(Gate);
                await signal.Task.WaitAsync(Gate);
                if (before.Any(x=>x.Key.Health.Passive!=x.Value)) await _recorder.After(c,ver);
                var newHits=Hits.Skip(hits).ToArray();
                Trace.Check("at most one synthetic backend per request",newHits.Length<=1,control:true);
                var hit=newHits.SingleOrDefault();
                Trace.Event("request",new {id,time=Clock.Now,status=(int)response.StatusCode,body,selected=hit?.Destination,failed=hit?.Failed});
                Observe("post-request");
                return ((int)response.StatusCode,body,hit,_errors.TryRemove(id,out var error)?error:null);
            }
            finally { _requests.TryRemove(id,out _); Interlocked.Decrement(ref _inflight); }
        }
        public async Task Traffic(string label,int a,int b,bool control=false)
        {
            int start=Hits.Count; bool ok=true;
            for(int i=0;i<a+b;i++) {var result=await Send();ok &= result.Status==200;}
            var batch=Hits.Skip(start).ToArray();
            Trace.Check(label,ok&&batch.Count(x=>x.Destination=="a")==a&&batch.Count(x=>x.Destination=="b")==b,
                new {expectedA=a,expectedB=b,actualA=batch.Count(x=>x.Destination=="a"),actualB=batch.Count(x=>x.Destination=="b")},control);
        }
        public async ValueTask DisposeAsync()
        {
            _client?.Dispose();
            using var cancel=new CancellationTokenSource(Gate);
            await _app.StopAsync(cancel.Token);
            await _app.DisposeAsync();
            Directory.Delete(_keyDirectory,true);
        }
    }

    private static async Task Strict(Trace t)
    {
        await using var h=await Host.Start(t);
        await h.Set(h.A,H); await h.Set(h.B,U);
        t.Check("first deadline",h.Clock.ArmedAt(10).Length==1,control:true);
        t.Check("b initially excluded",!h.Eligible(h.B),control:true);
        await h.Traffic("10 before first due",10,0);
        h.At(4); await h.Set(h.B,H); h.At(6); await h.Set(h.B,U);
        t.Check("replacement due at16",h.Clock.ArmedAt(16).Length==1);
        h.At(10,true); t.Check("b excluded at old deadline",!h.Eligible(h.B)&&h.B.Health.Passive==U);
        await h.Traffic("10 after old due",10,0);
        h.At(15.999); t.Check("b excluded immediately before latest due",!h.Eligible(h.B));
        h.At(16,true); t.Check("both eligible after latest due",h.Eligible(h.A)&&h.Eligible(h.B)&&h.B.Health.Passive==N);
        await h.Traffic("round robin after reset",5,5);
        h.At(17); await h.Set(h.A,U); await h.Set(h.B,U);
        int prior=h.Hits.Count; var result=await h.Send();
        t.Check("strict all U returns 503 without backend",result.Status==503&&h.Hits.Count==prior);
    }
    private static async Task Panic(Trace t)
    {
        await using var h=await Host.Start(t,panic:true);
        await h.Set(h.A,H); await h.Set(h.B,U);
        t.Check("panic not active with one available",h.Eligible(h.A)&&!h.Eligible(h.B),control:true);
        await h.Traffic("one available excludes b",10,0);
        await h.Set(h.A,U);
        t.Check("panic both U and both eligible",h.A.Health.Passive==U&&h.B.Health.Passive==U&&h.Eligible(h.A)&&h.Eligible(h.B));
        await h.Traffic("panic round robin",5,5);
    }
    private static async Task Active(Trace t)
    {
        await using var h=await Host.Start(t,active:true);
        h.SetActive(h.A,H); h.SetActive(h.B,U);
        await h.Set(h.A,H); await h.Set(h.B,U);
        t.Check("active/passive U excluded",!h.Eligible(h.B),control:true);
        h.At(10,true);
        t.Check("passive reset but active U still excluded",h.B.Health.Passive==N&&h.B.Health.Active==U&&!h.Eligible(h.B));
        await h.Traffic("still excluded",10,0);
        h.SetActive(h.B,H);
        t.Check("active recovery eligible",h.B.Health.Passive==N&&h.Eligible(h.B));
        await h.Traffic("active recovered round robin",5,5);
    }
    private static async Task Removal(Trace t)
    {
        foreach(bool entire in new[] {false,true})
        {
            await using var h=await Host.Start(t);
            await h.Set(h.A,H); var oldC=h.C; var oldB=h.B; await h.Set(oldB,U);
            t.Check("retired deadline exists",h.Clock.ArmedAt(10).Length==1,control:true);
            h.At(4); await h.Reload(!entire,false);
            t.Check("old state removed",entire?!h.HasCluster:!h.C.Destinations.ContainsKey("b"),control:true);
            h.At(5); await h.Reload(true,true);
            var currentC=h.C; var currentB=h.B;
            t.Check("new destination identity",!ReferenceEquals(currentB,oldB),control:true);
            t.Check("cluster identity as requested",ReferenceEquals(currentC,oldC)!=entire,control:true);
            h.At(6); await h.Set(currentB,U);
            t.Check("new deadline16",h.Clock.ArmedAt(16).Length==1,control:true);
            h.At(10,true);
            t.Event("retired-characterization",new {entire,oldCluster=h.Identities.Get(oldC),oldDestination=h.Identities.Get(oldB),
                oldPassive=oldB.Health.Passive.ToString(),newCluster=h.Identities.Get(currentC),newDestination=h.Identities.Get(currentB)});
            t.Check("no live contamination",currentB.Health.Passive==U&&!h.Eligible(currentB)&&
                !h.C.DestinationsState.AllDestinations.Contains(oldB)&&!h.C.DestinationsState.AvailableDestinations.Contains(oldB));
            h.At(16,true); t.Check("live replacement reactivated",currentB.Health.Passive==N&&h.Eligible(currentB));
        }
    }
    private static async Task ActualPolicy(Trace t)
    {
        await using var h=await Host.Start(t,panic:true,actual:true,period:3);
        await h.Traffic("five successful outcomes per destination",5,5,true);
        t.Check("history initialized healthy",h.A.Health.Passive==H&&h.B.Health.Passive==H,control:true);
        double? firstB=null, latestB=null; int a=0,b=0;
        h.Fail=_=>true;
        for(int i=0;i<40 && (a<5||b<5||h.A.Health.Passive!=U||h.B.Health.Passive!=U);i++)
        {
            if(i%5==0) h.At(h.Clock.Now+.1);
            var result=await h.Send();
            t.Check("scripted transport failure mapped",result.Status==502&&result.Hit?.Failed==true&&result.Error==ForwarderError.Request,control:true);
            if(result.Hit!.Destination=="a") a++; else b++;
            if(firstB==null&&h.B.Health.Passive==U) {firstB=h.Clock.Now;t.Event("first-b-unhealthy",new {time=firstB});}
            if(a>20||b>20) break;
        }
        t.Check("both U with required outcome counts",firstB.HasValue&&a>=5&&b>=5&&a<=20&&b<=20&&h.A.Health.Passive==U&&h.B.Health.Passive==U,new {a,b,firstB},true);
        double oldDue=firstB!.Value+3;
        t.Check("old b due not yet reached",h.Clock.Now<oldDue,control:true);
        h.Fail=id=>id!="b"; int recover=0;
        for(int i=0;i<40&&recover<20&&h.B.Health.Passive!=H;i++)
        {
            if(i%5==0) h.At(h.Clock.Now+.1);
            if(h.Clock.Now>=oldDue) break;
            var result=await h.Send();
            if(result.Hit?.Destination=="b") { recover++; t.Check("b recovery outcome",result.Status==200&&!result.Hit.Failed,control:true); }
        }
        t.Check("b healthy again within bound",h.B.Health.Passive==H&&recover<=20,new {recover,time=h.Clock.Now},true);
        h.Fail=_=>true; int refail=0;
        for(int i=0;i<40&&refail<20&&h.B.Health.Passive!=U;i++)
        {
            if(i%5==0) h.At(h.Clock.Now+.1);
            if(h.Clock.Now>=oldDue) break;
            var result=await h.Send();
            if(result.Hit?.Destination=="b") {refail++;t.Check("b second failure outcome",result.Status==502&&result.Hit.Failed&&result.Error==ForwarderError.Request,control:true);}
        }
        if(h.B.Health.Passive==U) latestB=h.Clock.Now;
        t.Check("b latest U before old due",latestB.HasValue&&latestB.Value<oldDue&&refail<=20,new {latestB,oldDue,refail},true);
        double latestDue=latestB!.Value+3;
        t.Event("deadlines",new {firstB,latestB,oldDue,latestDue});
        h.At(oldDue,true); t.Check("b not reset at old due",h.B.Health.Passive==U);
        h.At(latestDue-.001,true); t.Check("b remains U before latest due",h.B.Health.Passive==U);
        h.At(latestDue,true); t.Check("b reset at latest due",h.B.Health.Passive==N);
        t.Check("one b reset",h.BResets==1,h.BResets);
    }
}
