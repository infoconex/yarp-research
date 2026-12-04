// CR05–06 candidate: use actual pinned policy and updater. Explicitly await internal updater task.
#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Xunit;
using Yarp.ReverseProxy.Forwarder;
using Yarp.ReverseProxy.Health;
using Yarp.ReverseProxy.Model;
using Yarp.Research.ClusterReassignment;

namespace Yarp.ReverseProxy.Forwarder.Tests;

public sealed partial class CommunityClusterReassignmentCases
{
    private sealed class HealthRecorder : IClusterDestinationsUpdater
    {
        private readonly CrTrace _trace;
        private readonly ClusterDestinationsUpdater _actual=new(new IAvailableDestinationsPolicy[]
        {new HealthyAndUnknownDestinationsPolicy(),new HealthyOrPanicDestinationsPolicy()});
        internal readonly List<ClusterState> Updates=new();
        internal HealthRecorder(CrTrace trace)=>_trace=trace;
        public void UpdateAllDestinations(ClusterState cluster)=>_actual.UpdateAllDestinations(cluster);
        public void UpdateAvailableDestinations(ClusterState cluster)
        {
            _actual.UpdateAvailableDestinations(cluster);
            lock(Updates)Updates.Add(cluster);
            _trace.Event("availability",new { cluster=cluster.ClusterId,state=_trace.Id(cluster),
                all=cluster.DestinationsState.AllDestinations.Select(d=>new {d.DestinationId,state=_trace.Id(d)}).ToArray(),
                available=cluster.DestinationsState.AvailableDestinations.Select(d=>new {d.DestinationId,state=_trace.Id(d)}).ToArray() });
        }
    }
    private sealed class HealthProbe : IDestinationHealthUpdater,IPassiveHealthCheckPolicy,IDisposable
    {
        internal sealed record Update(ClusterState Cluster,DestinationState Destination,DestinationHealth Health,TimeSpan Period);
        private readonly CrTrace _trace;
        internal readonly RecordedClock Clock;
        internal readonly HealthRecorder Recorder;
        internal readonly List<Update> Calls=new();
        private readonly List<Task> _pending=new();
        private readonly DestinationHealthUpdater _actual;
        private readonly TransportFailureRateHealthPolicy _policy;
        internal HealthProbe(CrTrace trace)
        {
            _trace=trace;Clock=new RecordedClock(trace);Recorder=new HealthRecorder(trace);
            _actual=new DestinationHealthUpdater(Clock,Recorder,new CrLogger<DestinationHealthUpdater>(trace));
            _policy=new TransportFailureRateHealthPolicy(Options.Create(new TransportFailureRateHealthPolicyOptions
            {DetectionWindowSize=TimeSpan.FromSeconds(3),MinimalTotalCountThreshold=4,DefaultFailureRateLimit=.2}),Clock,this);
        }
        public string Name=>_policy.Name;
        public void RequestProxied(HttpContext context,ClusterState cluster,DestinationState destination)
        {
            _trace.Event("actual-passive-policy",new { cluster=cluster.ClusterId,state=_trace.Id(cluster),
                destination=destination.DestinationId,destinationState=_trace.Id(destination),
                error=context.GetForwarderErrorFeature()?.Error.ToString(),status=context.Response.StatusCode,
                canceled=context.RequestAborted.IsCancellationRequested,virtualTime=Clock.Now });
            _policy.RequestProxied(context,cluster,destination);
        }
        public void SetPassive(ClusterState cluster,DestinationState destination,DestinationHealth newHealth,TimeSpan period)
        {
            Calls.Add(new Update(cluster,destination,newHealth,period));
            _trace.Event("actual-policy-output",new { cluster=cluster.ClusterId,state=_trace.Id(cluster),
                destination=destination.DestinationId,destinationState=_trace.Id(destination),
                health=newHealth.ToString(),period=period.TotalSeconds,virtualTime=Clock.Now });
            _pending.Add(_actual.SetPassiveAsync(cluster,destination,newHealth,period));
        }
        public void SetActive(ClusterState cluster,IEnumerable<NewActiveDestinationHealth> states)=>_actual.SetActive(cluster,states);
        internal async Task Drain(){await Task.WhenAll(_pending).WaitAsync(Gate);_pending.Clear();}
        public void Dispose()=>_actual.Dispose();
    }
    private static async Task HealthRequest(Fixture f,HealthProbe health,string mode,string outcome,bool expectCallback)
    {
        int before=health.Calls.Count;
        var req=f.Start(mode,outcome:outcome);await f.Enter(req);await f.End(req);await health.Drain();
        f.Trace.Check("exactly one controlled b1 send",req.Sends==1&&ReferenceEquals(req.Context.GetReverseProxyFeature().ProxiedDestination,f.B1),control:true);
        f.Trace.Check("controlled error and cancellation",req.Context.GetForwarderErrorFeature()?.Error==
            (outcome=="timeout"?ForwarderError.RequestTimedOut:outcome is "request-error" or "client-cancel"?ForwarderError.Request:(ForwarderError?)null)&&
            req.Context.RequestAborted.IsCancellationRequested==(outcome=="client-cancel")&&
            (outcome!="http500"||req.Context.Response.StatusCode==500),control:true);
        f.Trace.Check(mode+" effective callback count",health.Calls.Count==before+(expectCallback?1:0),control:mode!="C");
        f.Trace.Check("request counters zero after drain",f.Counts().Zero,control:mode!="C");
    }
    [Fact] public async Task CR05()
    {
        var t=new CrTrace();
        foreach(string rateA in new[]{".8",".2"})
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            using var probe=new HealthProbe(t);
            using var f=new Fixture(t,passiveA:true,passiveB:true,realPolicies:new[]{probe},rateA:rateA);
            bool control=mode!="C";string label=mode+" A="+rateA;
            for(int i=0;i<3;i++)await HealthRequest(f,probe,mode,"success",true);
            await HealthRequest(f,probe,mode,"request-error",true);
            t.Check(label+" all four policy outputs",probe.Calls.Count==4,control:true);
            var last=probe.Calls.Last();
            t.Check(label+" actual policy destination",ReferenceEquals(last.Destination,f.B1),control:true);
            t.Check(label+" policy state B",ReferenceEquals(last.Cluster,f.B),t.Id(last.Cluster),control);
            t.Check(label+" 25 percent marks b1 unhealthy",last.Health==DestinationHealth.Unhealthy&&f.B1.Health.Passive==DestinationHealth.Unhealthy,last.Health.ToString(),control);
            t.Check(label+" B available excludes b1",f.B.DestinationsState.AvailableDestinations.SequenceEqual(new[]{f.B2}),
                f.B.DestinationsState.AvailableDestinations.Select(d=>d.DestinationId).ToArray(),control);
            t.Check(label+" A unchanged",f.A1.Health.Passive==DestinationHealth.Unknown&&f.A2.Health.Passive==DestinationHealth.Unknown&&
                f.A.DestinationsState.AvailableDestinations.SequenceEqual(new[]{f.A1,f.A2}),control:control);
            t.Check(label+" policy period 20",last.Period==TimeSpan.FromSeconds(20),last.Period.TotalSeconds,control);
            t.Check(label+" reactivation armed at 20",probe.Clock.ArmedAt(20).Length==1,probe.Clock.ArmedAt(20),control);
            probe.Clock.Advance(5);probe.Clock.FireDue();
            t.Check(label+" still unhealthy and excluded at five",f.B1.Health.Passive==DestinationHealth.Unhealthy&&
                !f.B.DestinationsState.AvailableDestinations.Contains(f.B1),control:control);
            probe.Clock.Advance(20);probe.Clock.FireDue();
            t.Check(label+" reset at twenty",f.B1.Health.Passive==DestinationHealth.Unknown&&
                f.B.DestinationsState.AvailableDestinations.Contains(f.B1),control:control);
            t.Check(label+" updater targeted effective B only",probe.Recorder.Updates.Count>0&&probe.Recorder.Updates.All(c=>ReferenceEquals(c,f.B)),
                probe.Recorder.Updates.Select(c=>t.Id(c)).ToArray(),control);
        }
        Finish(t);
    }
    [Fact] public async Task CR06()
    {
        var t=new CrTrace();
        foreach(string outcome in new[]{"http500","client-cancel","success","timeout"})
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            using var probe=new HealthProbe(t);
            using var f=new Fixture(t,passiveA:false,passiveB:true,realPolicies:new[]{probe},rateA:".2");
            for(int i=0;i<3;i++)await HealthRequest(f,probe,mode,"success",true);
            await HealthRequest(f,probe,mode,outcome,true);
            t.Check(mode+" "+outcome+" four outputs",probe.Calls.Count==4,control:true);
            var expected=outcome=="timeout"?DestinationHealth.Unhealthy:DestinationHealth.Healthy;
            t.Check(mode+" "+outcome+" destination-fault classification",probe.Calls.Last().Health==expected&&f.B1.Health.Passive==expected,
                new { policy=probe.Calls.Last().Health.ToString(),state=f.B1.Health.Passive.ToString() },mode!="C");
        }
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            using var probe=new HealthProbe(t);
            using var f=new Fixture(t,passiveA:true,passiveB:false,realPolicies:new[]{probe},rateA:".2");
            await HealthRequest(f,probe,mode,"timeout",false);
            t.Check(mode+" disabled B no health output",probe.Calls.Count==0&&f.B1.Health.Passive==DestinationHealth.Unknown,control:mode!="C");
        }
        Finish(t);
    }
}
