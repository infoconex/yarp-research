// Test-only friend-assembly candidate for approved CR01–03, CR04, CR07–09 and CR15 unit cases.
// Runtime qualification and scientific execution are separately gated by package.py.
#nullable enable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Forwarder;
using Yarp.ReverseProxy.Health;
using Yarp.ReverseProxy.LoadBalancing;
using Yarp.ReverseProxy.Model;
using Yarp.ReverseProxy.Utilities;
using Yarp.Research.ClusterReassignment;

namespace Yarp.ReverseProxy.Forwarder.Tests;

public sealed partial class CommunityClusterReassignmentCases
{
    private static readonly TimeSpan Gate = TimeSpan.FromSeconds(5);
    private static TaskCompletionSource<bool> Signal() => new(TaskCreationOptions.RunContinuationsAsynchronously);
    private sealed class RandomFactory : IRandomFactory
    {
        private readonly Random _random = new(1750);
        public Random CreateRandomInstance() => _random;
    }
    private sealed class Marker : HttpTransformer
    {
        private readonly string _label;
        internal Marker(string label) => _label = label;
        public override async ValueTask TransformRequestAsync(HttpContext context, HttpRequestMessage request, string prefix, CancellationToken token)
        {
            await base.TransformRequestAsync(context, request, prefix, token);
            request.Headers.TryAddWithoutValidation("X-Lab-Route", _label);
        }
    }
    private sealed class NoNetworkHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            throw new InvalidOperationException("Unit fake invoker must never access transport.");
    }
    private sealed record CountSnapshot(int A,int B,int A1,int A2,int B1,int B2)
    {
        internal bool Zero => A == 0 && B == 0 && A1 == 0 && A2 == 0 && B1 == 0 && B2 == 0;
        internal bool Nonnegative => A >= 0 && B >= 0 && A1 >= 0 && A2 >= 0 && B1 >= 0 && B2 >= 0;
    }
    private sealed record Send(string Prefix, HttpMessageInvoker Invoker, ForwarderRequestConfig Config, HttpTransformer Transform, string Marker);
    private sealed class Request
    {
        internal readonly TaskCompletionSource<bool> Entered = Signal();
        internal readonly TaskCompletionSource<bool> Release = Signal();
        internal readonly CancellationTokenSource Cancel = new();
        internal readonly DefaultHttpContext Context;
        internal readonly string Mode;
        internal readonly bool Single;
        internal readonly string Outcome;
        internal Send? Sent;
        internal Task? Task;
        internal int Sends;
        internal Request(DefaultHttpContext context,string mode,bool single,string outcome)
        { Context=context; Mode=mode; Single=single; Outcome=outcome; }
    }
    private sealed class FakeForwarder : IHttpForwarder
    {
        private readonly Fixture _f;
        internal FakeForwarder(Fixture f) => _f=f;
        public async ValueTask<ForwarderError> SendAsync(HttpContext context,string prefix,HttpMessageInvoker client,
            ForwarderRequestConfig config,HttpTransformer transformer)
        {
            var request = _f.Requests[context];
            using var message = new HttpRequestMessage(HttpMethod.Get, prefix);
            await transformer.TransformRequestAsync(context,message,prefix,CancellationToken.None);
            var marker = message.Headers.TryGetValues("X-Lab-Route",out var markers) ? markers.Single() : "";
            request.Sent = new Send(prefix,client,config,transformer,marker);
            Interlocked.Increment(ref request.Sends);
            _f.Trace.Event("send-entered",new { id=context.TraceIdentifier,prefix,invoker=_f.Trace.Id(client),
                timeout=config.ActivityTimeout?.TotalSeconds, version=config.Version?.ToString(), versionPolicy=config.VersionPolicy?.ToString(),
                transform=_f.Trace.Id(transformer),marker });
            request.Entered.TrySetResult(true);
            await request.Release.Task.WaitAsync(Gate);
            switch(request.Outcome)
            {
                case "http500": context.Response.StatusCode=500; return ForwarderError.None;
                case "throw": throw new InvalidOperationException("synthetic thrown failure");
                case "cancel-throw": context.RequestAborted.ThrowIfCancellationRequested(); throw new InvalidOperationException("Cancellation gate not armed");
                case "request-error":
                case "timeout":
                case "client-cancel":
                    var error=request.Outcome=="timeout"?ForwarderError.RequestTimedOut:ForwarderError.Request;
                    context.Features.Set<IForwarderErrorFeature>(new ForwarderErrorFeature(error,null));
                    context.Response.StatusCode=request.Outcome=="timeout"?504:502;
                    return error;
                default: context.Response.StatusCode=200; return ForwarderError.None;
            }
        }
    }
    private sealed class SpyPassive : IPassiveHealthCheckPolicy
    {
        internal sealed record Call(ClusterState Cluster,DestinationState Destination,CountSnapshot Counts,string? Error,bool Canceled);
        private readonly Fixture _f;
        public string Name { get; }
        internal readonly List<Call> Calls=new();
        internal SpyPassive(Fixture f,string name){_f=f;Name=name;}
        public void RequestProxied(HttpContext context,ClusterState cluster,DestinationState destination)
        {
            var call=new Call(cluster,destination,_f.Counts(),context.GetForwarderErrorFeature()?.Error.ToString(),context.RequestAborted.IsCancellationRequested);
            Calls.Add(call);
            _f.Trace.Event("passive-policy",new { policy=Name,cluster=cluster.ClusterId,state=_f.Trace.Id(cluster),
                destination=destination.DestinationId,destinationState=_f.Trace.Id(destination),call.Counts,call.Error,call.Canceled });
        }
    }
    private sealed class SpyBalance : ILoadBalancingPolicy
    {
        public string Name { get; }
        internal readonly List<(ClusterState State,DestinationState[] Candidates)> Calls=new();
        internal SpyBalance(string name)=>Name=name;
        public DestinationState? PickDestination(HttpContext context,ClusterState cluster,IReadOnlyList<DestinationState> candidates)
        { Calls.Add((cluster,candidates.ToArray())); return candidates[0]; }
    }
    private sealed class Fixture : IDisposable
    {
        internal readonly CrTrace Trace;
        internal readonly CrTelemetry Telemetry;
        internal readonly CrLogger<ForwarderMiddleware> Logger;
        internal readonly ClusterState A,B;
        internal readonly DestinationState A1,A2,B1,B2;
        internal readonly RouteModel RA,RB;
        internal readonly Endpoint EA,EB;
        internal readonly HttpMessageInvoker InvA=new(new NoNetworkHandler()),InvB=new(new NoNetworkHandler());
        internal readonly ConcurrentDictionary<HttpContext,Request> Requests=new();
        internal readonly SpyPassive PassiveA,PassiveB;
        internal readonly SpyBalance BalanceA=new("ResearchA"),BalanceB=new("ResearchB");
        private readonly ServiceProvider _services;
        private readonly ProxyPipelineInitializerMiddleware _initialize;
        private readonly List<Request> _owned=new();
        internal Fixture(CrTrace trace,bool emptyB=false,bool passiveA=false,bool passiveB=false,string policyA="RoundRobin",string policyB="RoundRobin",
            IEnumerable<IPassiveHealthCheckPolicy>? realPolicies=null,string rateA=".8",string rateB=".2")
        {
            Trace=trace; Telemetry=new CrTelemetry(trace); Logger=new CrLogger<ForwarderMiddleware>(trace);
            A1=Dest("a1"); A2=Dest("a2"); B1=Dest("b1"); B2=Dest("b2");
            A=Cluster("A",InvA,new[]{A1,A2},11,policyA,passiveA,realPolicies is null?"SpyA":"TransportFailureRate",rateA,5);
            B=Cluster("B",InvB,emptyB?Array.Empty<DestinationState>():new[]{B1,B2},23,policyB,passiveB,realPolicies is null?"SpyB":"TransportFailureRate",rateB,20);
            RA=new RouteModel(new RouteConfig { RouteId="rA",ClusterId="A",Match=new RouteMatch { Path="/a/{**rest}" } },A,new Marker("A"));
            RB=new RouteModel(new RouteConfig { RouteId="rB",ClusterId="B",Match=new RouteMatch { Path="/b/{**rest}" } },B,new Marker("B"));
            EA=new Endpoint(_=>Task.CompletedTask,new EndpointMetadataCollection(RA),"rA");
            EB=new Endpoint(_=>Task.CompletedTask,new EndpointMetadataCollection(RB),"rB");
            _services=new ServiceCollection().AddOptions().BuildServiceProvider();
            PassiveA=new SpyPassive(this,"SpyA"); PassiveB=new SpyPassive(this,"SpyB");
            var forwarder=new ForwarderMiddleware(_=>Task.CompletedTask,Logger,new FakeForwarder(this),new RandomFactory());
            var passive=new PassiveHealthCheckMiddleware(forwarder.Invoke,realPolicies??new IPassiveHealthCheckPolicy[]{PassiveA,PassiveB});
            var balance=new LoadBalancingMiddleware(passive.Invoke,NullLogger<LoadBalancingMiddleware>.Instance,
                new ILoadBalancingPolicy[]{new RoundRobinLoadBalancingPolicy(),new LeastRequestsLoadBalancingPolicy(),
                    new PowerOfTwoChoicesLoadBalancingPolicy(new RandomFactory()),BalanceA,BalanceB});
            _initialize=new ProxyPipelineInitializerMiddleware(async context =>
            {
                var req=Requests[context];
                context.GetYarpActivity()?.SetTag("lab.request",context.TraceIdentifier);
                if(req.Mode=="C") context.ReassignProxyRequest(B);
                if(req.Mode=="R") context.ReassignProxyRequest(RB,B);
                var f=context.GetReverseProxyFeature();
                Trace.Event("feature",new { id=context.TraceIdentifier,mode=req.Mode,endpoint=context.GetEndpoint()?.DisplayName,
                    feature=Trace.Id(f),route=f.Route.Config.RouteId,routeModel=Trace.Id(f.Route),routeState=Trace.Id(f.Route.Cluster),
                    effectiveModel=Trace.Id(f.Cluster),cluster=f.Cluster.Config.ClusterId,invoker=Trace.Id(f.Cluster.HttpClient),
                    candidates=f.AvailableDestinations.Select(d=>new { d.DestinationId,state=Trace.Id(d) }).ToArray() });
                if(req.Single && f.AvailableDestinations.Count>1) f.AvailableDestinations=new[]{f.AvailableDestinations[0]};
                await balance.Invoke(context);
            },NullLogger<ProxyPipelineInitializerMiddleware>.Instance,_services.GetRequiredService<IOptionsMonitor<RequestTimeoutOptions>>());
            trace.Event("fixture",new { A=trace.Id(A),B=trace.Id(B),A1=trace.Id(A1),A2=trace.Id(A2),B1=trace.Id(B1),B2=trace.Id(B2),
                invA=trace.Id(InvA),invB=trace.Id(InvB),rA=trace.Id(RA),rB=trace.Id(RB),modelA=trace.Id(A.Model),modelB=trace.Id(B.Model),seed=1750 });
        }
        private static DestinationState Dest(string id)=>new(id,new DestinationModel(new DestinationConfig { Address="http://"+id+".test/" }));
        private static ClusterState Cluster(string id,HttpMessageInvoker invoker,DestinationState[] destinations,int timeout,string policy,bool passive,string passivePolicy,string rate,int period)
        {
            var c=new ClusterState(id,new ClusterModel(new ClusterConfig
            {
                ClusterId=id,LoadBalancingPolicy=policy,HttpRequest=new ForwarderRequestConfig
                { ActivityTimeout=TimeSpan.FromSeconds(timeout),Version=HttpVersion.Version11,VersionPolicy=HttpVersionPolicy.RequestVersionExact },
                Metadata=new Dictionary<string,string> { [TransportFailureRateHealthPolicyOptions.FailureRateLimitMetadataName]=rate },
                HealthCheck=new HealthCheckConfig { AvailableDestinationsPolicy="HealthyAndUnknown",
                    Active=new ActiveHealthCheckConfig { Enabled=false },
                    Passive=new PassiveHealthCheckConfig { Enabled=passive,Policy=passivePolicy,ReactivationPeriod=TimeSpan.FromSeconds(period) } }
            },invoker));
            foreach(var d in destinations)c.Destinations.TryAdd(d.DestinationId,d);
            c.DestinationsState=new ClusterDestinationsState(destinations,destinations);
            return c;
        }
        internal CountSnapshot Counts()=>new(A.ConcurrencyCounter.Value,B.ConcurrencyCounter.Value,
            A1.ConcurrentRequestCount,A2.ConcurrentRequestCount,B1.ConcurrentRequestCount,B2.ConcurrentRequestCount);
        internal CountSnapshot Snapshot(string point)
        { var c=Counts();Trace.Event("counters",new { point,counts=c });return c; }
        internal Request Start(string mode,bool single=true,string outcome="success",bool autoRelease=false)
        {
            int number=CrTrace.ReserveRequest(mode);
            var context=new DefaultHttpContext { RequestServices=_services,TraceIdentifier="req-"+number };
            context.Request.Method="GET"; context.Request.Scheme="http";context.Request.Protocol="HTTP/1.1";
            context.Request.Host=new HostString("localhost");context.Request.Path=mode=="NB"?"/b/x":"/a/x";
            context.SetEndpoint(mode=="NB"?EB:EA);
            var req=new Request(context,mode,single,outcome); context.RequestAborted=req.Cancel.Token;
            if(autoRelease)req.Release.TrySetResult(true);
            if(outcome=="client-cancel")req.Cancel.Cancel();
            _owned.Add(req);Requests[context]=req;
            Trace.Event("request-start",new { id=context.TraceIdentifier,mode,outcome });
            req.Task=Run(req);
            return req;
        }
        private async Task Run(Request req)
        {
            try { await _initialize.Invoke(req.Context); }
            finally { Trace.Event("request-end",new { id=req.Context.TraceIdentifier,status=req.Context.Response.StatusCode,
                destination=req.Context.Features.Get<IReverseProxyFeature>()?.ProxiedDestination?.DestinationId,
                error=req.Context.GetForwarderErrorFeature()?.Error.ToString(),sends=req.Sends }); }
        }
        internal async Task Enter(Request req)
        {
            Task winner=await Task.WhenAny(req.Entered.Task,req.Task!).WaitAsync(Gate);
            if(winner==req.Task && !req.Entered.Task.IsCompleted)await req.Task!;
            Trace.Check("forwarder entered",req.Entered.Task.IsCompletedSuccessfully&&req.Sends==1,control:true);
        }
        internal async Task End(Request req){req.Release.TrySetResult(true);await req.Task!.WaitAsync(Gate);}
        public void Dispose()
        {
            foreach(var req in _owned){req.Release.TrySetResult(true);req.Cancel.Dispose();}
            Telemetry.Dispose();InvA.Dispose();InvB.Dispose();_services.Dispose();
        }
    }
    private static void Finish(CrTrace t){t.Complete();Assert.Empty(t.Failures);}
    private static async Task Accounting(CrTrace t,string mode)
    {
        using var f=new Fixture(t);
        bool a=mode=="NA",control=mode!="C";
        string cluster=a?"A":"B",route=mode is "NB" or "R"?"rB":"rA",marker=route=="rA"?"A":"B";
        t.Check(mode+" before zero",f.Snapshot("before").Zero,control:true);
        var req=f.Start(mode);await f.Enter(req);
        var during=f.Snapshot("during");var sent=req.Sent!;
        t.Check(mode+" effective cluster counter",during.A==(a?1:0)&&during.B==(a?0:1),during,control);
        t.Check(mode+" only selected destination counted",during.A1==(a?1:0)&&during.B1==(a?0:1)&&during.A2==0&&during.B2==0,during,control);
        t.Check(mode+" actual invoker",ReferenceEquals(sent.Invoker,a?f.InvA:f.InvB),t.Id(sent.Invoker),control:true);
        t.Check(mode+" actual target",sent.Prefix=="http://"+(a?"a1":"b1")+".test/",sent.Prefix,control:true);
        t.Check(mode+" options",sent.Config.ActivityTimeout==TimeSpan.FromSeconds(a?11:23)&&sent.Config.Version==HttpVersion.Version11&&sent.Config.VersionPolicy==HttpVersionPolicy.RequestVersionExact,control:true);
        t.Check(mode+" route marker",sent.Marker==marker&&ReferenceEquals(sent.Transform,route=="rA"?f.RA.Transformer:f.RB.Transformer),sent.Marker,control:true);
        t.Check(mode+" matched endpoint",ReferenceEquals(req.Context.GetEndpoint(),mode=="NB"?f.EB:f.EA),control:true);
        var feature=req.Context.GetReverseProxyFeature();
        t.Check(mode+" route model",ReferenceEquals(feature.Route,route=="rA"?f.RA:f.RB)&&ReferenceEquals(feature.Cluster,a?f.A.Model:f.B.Model),control:true);
        t.Check(mode+" proxied destination",ReferenceEquals(feature.ProxiedDestination,a?f.A1:f.B1),control:true);
        await f.End(req);
        t.Check(mode+" cleanup zero",f.Snapshot("after").Zero,control:control);
        t.Check(mode+" one forwarder event",f.Telemetry.Invokes.Count==1,control:true);
        var ev=f.Telemetry.Invokes.Single();
        t.Check(mode+" event cluster",ev.Cluster==cluster,ev,control);
        t.Check(mode+" event route/destination",ev.Route==route&&ev.Destination==(a?"a1":"b1"),ev,control);
        t.Check(mode+" one completed activity",f.Telemetry.Activities.Count==1,control:true);
        var act=f.Telemetry.Activities.Single();
        t.Check(mode+" activity cluster",act.Cluster==cluster,act,control);
        t.Check(mode+" activity route/destination",act.Route==route&&act.Destination==(a?"a1":"b1")&&act.Correlation==req.Context.TraceIdentifier,act,control);
    }
    [Fact] public async Task CR01()
    {
        var t=new CrTrace();
        foreach(string mode in CrTrace.Modes("NA","NB","R","C"))await Accounting(t,mode);
        Finish(t);
    }
    private static async Task Pair(CrTrace t,string second)
    {
        using var f=new Fixture(t);
        bool control=second=="NB";
        t.Check(second+" pair before zero",f.Snapshot("before").Zero,control:true);
        var first=f.Start("NA");await f.Enter(first);
        t.Check(second+" first gated",f.Snapshot("A held")==new CountSnapshot(1,0,1,0,0,0),control:true);
        var other=f.Start(second);await f.Enter(other);
        var both=f.Snapshot("both held");
        t.Check(second+" independent cluster counts",both.A==1&&both.B==1,both,control);
        t.Check(second+" independent destination counts",both.A1==1&&both.B1==1&&both.A2==0&&both.B2==0,both,control);
        t.Check(second+" both effective invokers",ReferenceEquals(first.Sent!.Invoker,f.InvA)&&ReferenceEquals(other.Sent!.Invoker,f.InvB),control:true);
        await f.End(other);
        t.Check(second+" released B leaves A held",f.Snapshot("B released")==new CountSnapshot(1,0,1,0,0,0),control:control);
        await f.End(first);
        t.Check(second+" after both zero",f.Snapshot("all released").Zero,control:control);
        t.Check(second+" no negative snapshots",both.Nonnegative&&f.Counts().Nonnegative,control:control);
    }
    [Fact] public async Task CR02(){var t=new CrTrace();await Pair(t,"NB");if(!CrTrace.ControlOnly)await Pair(t,"C");Finish(t);}
    [Fact] public async Task CR03()
    {
        var t=new CrTrace();
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            using var f=new Fixture(t,emptyB:true);
            t.Check(mode+" empty baseline",f.Snapshot("before").Zero,control:true);
            var req=f.Start(mode);await f.End(req);
            bool control=mode!="C";
            t.Check(mode+" empty status",req.Context.Response.StatusCode==503,req.Context.Response.StatusCode,control);
            t.Check(mode+" no available destinations error",req.Context.GetForwarderErrorFeature()?.Error==ForwarderError.NoAvailableDestinations,control:control);
            t.Check(mode+" no send or forwarder event",req.Sends==0&&f.Telemetry.Invokes.IsEmpty,control:control);
            t.Check(mode+" counters remain zero",f.Snapshot("after").Zero,control:control);
            t.Check(mode+" no selected destination",req.Context.GetReverseProxyFeature().ProxiedDestination is null,control:control);
            t.Check(mode+" warning cluster recorded",f.Logger.Clusters.Count==1,control:true);
            t.Check(mode+" warning effective cluster",f.Logger.Clusters.Single()=="B",f.Logger.Clusters.ToArray(),control);
            t.Check(mode+" activity present",f.Telemetry.Activities.Count==1,control:true);
            t.Check(mode+" activity effective cluster",f.Telemetry.Activities.Single().Cluster=="B",f.Telemetry.Activities.ToArray(),control);
        }
        Finish(t);
    }
    [Fact] public async Task CR04()
    {
        var t=new CrTrace();
        foreach(var enabled in new[]{(A:true,B:true),(A:true,B:false),(A:false,B:true)})
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            using var f=new Fixture(t,passiveA:enabled.A,passiveB:enabled.B);
            var req=f.Start(mode);await f.Enter(req);await f.End(req);
            bool control=mode!="C";string label=mode+" A="+enabled.A+" B="+enabled.B;
            t.Check(label+" effective policy selected once",f.PassiveB.Calls.Count==(enabled.B?1:0)&&f.PassiveA.Calls.Count==0,control:control);
            if(enabled.B&&f.PassiveB.Calls.Count==1)
            {
                var call=f.PassiveB.Calls.Single();
                t.Check(label+" effective state",ReferenceEquals(call.Cluster,f.B),t.Id(call.Cluster),control);
                t.Check(label+" actual destination and after cleanup",ReferenceEquals(call.Destination,f.B1)&&call.Counts.Zero,control:control);
            }
            t.Check(label+" no counter leak",f.Counts().Zero,control:control);
        }
        Finish(t);
    }
    private static async Task<string> Select(Fixture f,string mode)
    {
        var req=f.Start(mode,single:false,autoRelease:true);await f.End(req);
        var feature=req.Context.GetReverseProxyFeature();var dest=feature.ProxiedDestination;
        f.Trace.Check(mode+" candidate membership",dest is not null&&(mode=="NA"?(ReferenceEquals(dest,f.A1)||ReferenceEquals(dest,f.A2)):
            (ReferenceEquals(dest,f.B1)||ReferenceEquals(dest,f.B2))),control:true);
        f.Trace.Check(mode+" completed one send",req.Sends==1&&f.Counts().Zero,control:true);
        return dest!.DestinationId;
    }
    private static void Alternation(CrTrace t,string label,List<string> items,bool control)
    {
        var counts=items.GroupBy(x=>x).ToDictionary(x=>x.Key,x=>x.Count());
        bool alternating=items.Count==20&&items.Zip(items.Skip(1),(a,b)=>a!=b).All(x=>x);
        t.Check(label+" alternating",alternating,items,control);
        t.Check(label+" ten each",counts.Count==2&&counts.Values.All(x=>x==10),counts,control);
    }
    [Fact] public async Task CR07()
    {
        var t=new CrTrace();
        foreach(string mode in CrTrace.Modes("NA","NB"))
        {
            using var f=new Fixture(t);var list=new List<string>();
            for(int i=0;i<20;i++)list.Add(await Select(f,mode));
            Alternation(t,mode,list,true);
        }
        foreach(string second in CrTrace.Modes("R","C"))
        {
            using var f=new Fixture(t);var a=new List<string>();var b=new List<string>();
            for(int i=0;i<20;i++){a.Add(await Select(f,"NA"));b.Add(await Select(f,second));}
            Alternation(t,"NA paired "+second,a,second=="R");Alternation(t,second+" paired NA",b,second=="R");
        }
        if(!CrTrace.ControlOnly)using(var f=new Fixture(t))
        {
            var b=new List<string>();
            for(int i=0;i<10;i++){b.Add(await Select(f,"NB"));b.Add(await Select(f,"C"));}
            Alternation(t,"NB/C shared B",b,false);
        }
        Finish(t);
    }
    [Fact] public async Task CR08()
    {
        var t=new CrTrace();
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            using var f=new Fixture(t,policyA:"ResearchA",policyB:"ResearchB");
            await Select(f,mode);bool control=mode!="C";
            t.Check(mode+" selected B policy",f.BalanceB.Calls.Count==1&&f.BalanceA.Calls.Count==0,control:control);
            if(f.BalanceB.Calls.Count==1)
            {
                var call=f.BalanceB.Calls.Single();
                t.Check(mode+" policy state B",ReferenceEquals(call.State,f.B),t.Id(call.State),control);
                t.Check(mode+" fixed B candidates",call.Candidates.SequenceEqual(new[]{f.B1,f.B2}),call.Candidates.Select(d=>t.Id(d)).ToArray(),control);
            }
            var req=f.Start(mode);await f.Enter(req);await f.End(req);
            t.Check(mode+" single candidate bypass",f.BalanceB.Calls.Count==1&&f.BalanceA.Calls.Count==0,control:control);
        }
        Finish(t);
    }
    [Fact] public async Task CR09()
    {
        var t=new CrTrace();
        foreach(string policy in new[]{"LeastRequests","PowerOfTwoChoices"})
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            using var f=new Fixture(t,policyA:policy,policyB:policy);
            var held=f.Start("NB");await f.Enter(held);
            t.Check(policy+" held b1",f.B1.ConcurrentRequestCount==1&&f.B2.ConcurrentRequestCount==0,control:true);
            var req=f.Start(mode,single:false);await f.Enter(req);
            t.Check(policy+" "+mode+" selects less loaded b2",ReferenceEquals(req.Context.GetReverseProxyFeature().ProxiedDestination,f.B2),control:mode!="C");
            await f.End(req);await f.End(held);
            t.Check(policy+" "+mode+" cleanup",f.Counts().Zero,control:mode!="C");
        }
        Finish(t);
    }
    [Fact] public async Task CR15()
    {
        var t=new CrTrace();
        foreach(string outcome in new[]{"success","request-error","throw","cancel-throw","timeout","client-cancel"})
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            using var f=new Fixture(t,passiveA:true,passiveB:true);
            var req=f.Start(mode,outcome:outcome);await f.Enter(req);
            var before=f.Snapshot("gated "+mode+" "+outcome);
            if(outcome=="cancel-throw")req.Cancel.Cancel();
            Exception? caught=null;
            try {await f.End(req);}catch(Exception ex){caught=ex;}
            bool throws=outcome is "throw" or "cancel-throw",control=mode!="C";
            t.Check(mode+" "+outcome+" exact exception boundary",outcome=="throw"?caught is InvalidOperationException&&caught.Message=="synthetic thrown failure":
                outcome=="cancel-throw"?caught is OperationCanceledException:caught is null,caught?.GetType().FullName,control);
            t.Check(mode+" "+outcome+" one counted cluster and destination",before.A+before.B==1&&before.B1==1&&before.B2==0,before,control);
            t.Check(mode+" "+outcome+" cleanup zero",f.Snapshot("after").Zero,control:control);
            t.Check(mode+" "+outcome+" one send no retry",req.Sends==1,control:control);
            t.Check(mode+" "+outcome+" passive post-await",f.PassiveB.Calls.Count==(throws?0:1)&&f.PassiveA.Calls.Count==0,control:control);
            if(!throws&&f.PassiveB.Calls.Count==1)t.Check(mode+" "+outcome+" callback after cleanup",f.PassiveB.Calls.Single().Counts.Zero,control:control);
            var expected=outcome=="timeout"?ForwarderError.RequestTimedOut:outcome is "request-error" or "client-cancel"?ForwarderError.Request:(ForwarderError?)null;
            t.Check(mode+" "+outcome+" error feature",req.Context.GetForwarderErrorFeature()?.Error==expected,control:control);
        }
        Finish(t);
    }
}
