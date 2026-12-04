// CR12 candidate: native middleware and native provider-created response transform with spies.
#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Model;
using Yarp.ReverseProxy.SessionAffinity;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;
using Yarp.Research.ClusterReassignment;

namespace Yarp.ReverseProxy.Forwarder.Tests;

public sealed partial class CommunityClusterReassignmentCases
{
    private sealed class AffinitySpy : ISessionAffinityPolicy
    {
        internal sealed record Lookup(ClusterState State,SessionAffinityConfig Config,DestinationState[] Destinations);
        internal sealed record Response(ClusterState State,SessionAffinityConfig Config,DestinationState Destination,bool Canceled);
        internal readonly List<Lookup> Lookups=new();
        internal readonly List<Response> Responses=new();
        private readonly CrTrace _trace;
        private readonly AffinityStatus _result;
        public string Name {get;}
        internal AffinitySpy(CrTrace trace,string name,AffinityStatus result){_trace=trace;Name=name;_result=result;}
        public AffinityResult FindAffinitizedDestinations(HttpContext context,ClusterState cluster,SessionAffinityConfig config,IReadOnlyList<DestinationState> destinations)
        {
            Lookups.Add(new Lookup(cluster,config,destinations.ToArray()));
            _trace.Event("affinity-lookup",new { policy=Name,cluster=cluster.ClusterId,state=_trace.Id(cluster),config=_trace.Id(config),
                key=config.AffinityKeyName,candidates=destinations.Select(d=>_trace.Id(d)).ToArray(),result=_result.ToString() });
            return new AffinityResult(_result==AffinityStatus.OK?new[]{destinations[0]}:null,_result);
        }
        public void AffinitizeResponse(HttpContext context,ClusterState cluster,SessionAffinityConfig config,DestinationState destination)
        {
            Responses.Add(new Response(cluster,config,destination,context.RequestAborted.IsCancellationRequested));
            _trace.Event("affinity-response",new { policy=Name,cluster=cluster.ClusterId,state=_trace.Id(cluster),config=_trace.Id(config),
                key=config.AffinityKeyName,destination=_trace.Id(destination),canceled=context.RequestAborted.IsCancellationRequested });
        }
    }
    private sealed class AffinityFailureSpy : IAffinityFailurePolicy
    {
        private readonly CrTrace _trace;
        internal readonly List<ClusterState> States=new();
        public string Name {get;}
        internal AffinityFailureSpy(CrTrace trace,string name){_trace=trace;Name=name;}
        public Task<bool> Handle(HttpContext context,ClusterState cluster,AffinityStatus status)
        {
            States.Add(cluster);_trace.Event("affinity-failure",new { policy=Name,state=_trace.Id(cluster),cluster=cluster.ClusterId,status=status.ToString() });
            return Task.FromResult(true);
        }
    }
    private static void ConfigureAffinity(ClusterState c,bool enabled,string name,string key)
    {
        c.Model=new ClusterModel(c.Model.Config with {SessionAffinity=new SessionAffinityConfig
            {Enabled=enabled,Policy=name,FailurePolicy=name+"Failure",AffinityKeyName=key,
             Cookie=new SessionAffinityCookieConfig{Path="/"+key[^1..].ToLowerInvariant(),HttpOnly=true,SameSite=SameSiteMode.Lax,SecurePolicy=CookieSecurePolicy.None}}},
            c.Model.HttpClient);
    }
    [Fact] public async Task CR12()
    {
        var t=new CrTrace();
        foreach(string variant in new[]{"missing","invalid","disabled","canceled"})
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            using var f=new Fixture(t);
            bool enabled=variant!="disabled",control=mode!="C",canceled=variant=="canceled";
            var status=variant=="invalid"?AffinityStatus.AffinityKeyExtractionFailed:AffinityStatus.AffinityKeyNotSet;
            var a=new AffinitySpy(t,"AffA",status);var b=new AffinitySpy(t,"AffB",status);
            var fa=new AffinityFailureSpy(t,"AffAFailure");var fb=new AffinityFailureSpy(t,"AffBFailure");
            ConfigureAffinity(f.A,true,"AffA","AffA");ConfigureAffinity(f.B,enabled,"AffB","AffB");
            var provider=new AffinitizeTransformProvider(new ISessionAffinityPolicy[]{a,b});
            var ta=new TransformBuilderContext{Cluster=f.A.Model.Config,Route=f.RA.Config};
            var tb=new TransformBuilderContext{Cluster=f.B.Model.Config,Route=f.RB.Config};
            provider.Apply(ta);provider.Apply(tb);
            t.Check("native provider response transform count",ta.ResponseTransforms.Count==1&&tb.ResponseTransforms.Count==(enabled?1:0),control:true);
            int number=CrTrace.ReserveRequest(mode);
            var context=new DefaultHttpContext { TraceIdentifier="req-"+number };
            t.Event("request-start",new {id=context.TraceIdentifier,mode,variant,kind="synthetic-affinity-context"});
            context.SetEndpoint(mode=="NB"?f.EB:f.EA);
            var original=mode=="NB"?f.B:f.A;var route=mode=="NB"?f.RB:f.RA;
            context.Features.Set<IReverseProxyFeature>(new ReverseProxyFeature{Route=route,Cluster=original.Model,
                AllDestinations=original.DestinationsState.AllDestinations,AvailableDestinations=original.DestinationsState.AvailableDestinations});
            if(mode=="C")context.ReassignProxyRequest(f.B);
            if(mode=="R")context.ReassignProxyRequest(f.RB,f.B);
            using var cancellation=new CancellationTokenSource();
            if(canceled)cancellation.Cancel();
            context.RequestAborted=cancellation.Token;
            int continuations=0;Exception? thrown=null;
            var middleware=new SessionAffinityMiddleware(async ctx=>
            {
                continuations++;
                ctx.GetReverseProxyFeature().ProxiedDestination=f.B1;
                // Use the transform constructed by the native provider for the retained/replaced route.
                foreach(var transform in mode=="C"?ta.ResponseTransforms:tb.ResponseTransforms)
                    await transform.ApplyAsync(new ResponseTransformContext{HttpContext=ctx,CancellationToken=ctx.RequestAborted});
            },new ISessionAffinityPolicy[]{a,b},new IAffinityFailurePolicy[]{fa,fb},NullLogger<SessionAffinityMiddleware>.Instance);
            try{await middleware.Invoke(context).WaitAsync(Gate);}catch(Exception ex){thrown=ex;}
            t.Event("request-end",new {id=context.TraceIdentifier,exception=thrown?.GetType().Name,continuations});
            string label=mode+" "+variant;
            if(canceled)
            {
                t.Check(label+" canceled before lookup/response",thrown is OperationCanceledException&&continuations==0&&
                    a.Lookups.Count+b.Lookups.Count+a.Responses.Count+b.Responses.Count==0,thrown?.GetType().Name,control);
                continue;
            }
            t.Check(label+" middleware continued",thrown is null&&continuations==1,thrown?.ToString(),control:true);
            t.Check(label+" effective B policy selected",b.Lookups.Count==(enabled?1:0)&&a.Lookups.Count==0,control:control);
            if(enabled&&b.Lookups.Count==1)
            {
                var call=b.Lookups.Single();
                t.Check(label+" lookup exact B state",ReferenceEquals(call.State,f.B),t.Id(call.State),control);
                t.Check(label+" lookup B config and candidates",ReferenceEquals(call.Config,f.B.Model.Config.SessionAffinity)&&call.Destinations.SequenceEqual(new[]{f.B1,f.B2}),control:control);
            }
            t.Check(label+" failure callback count",fb.States.Count==(variant=="invalid"?1:0)&&fa.States.Count==0,control:control);
            if(fb.States.Count==1)t.Check(label+" failure exact B state",ReferenceEquals(fb.States.Single(),f.B),t.Id(fb.States.Single()),control);
            t.Check(label+" response effective policy",b.Responses.Count==(enabled?1:0)&&a.Responses.Count==0,
                new { A=a.Responses.Count,B=b.Responses.Count,contract="desired effective affinity; characterize retained route separately" },control);
            var calls=a.Responses.Concat(b.Responses).ToArray();
            t.Check(label+" response count",calls.Length==(enabled?1:0),control:control);
            if(calls.Length==1)
            {
                var call=calls[0];
                t.Check(label+" response exact B state",ReferenceEquals(call.State,f.B),t.Id(call.State),control);
                t.Check(label+" response B config/destination",ReferenceEquals(call.Config,f.B.Model.Config.SessionAffinity)&&ReferenceEquals(call.Destination,f.B1),control:control);
            }
        }
        Finish(t);
    }
}
