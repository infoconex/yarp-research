// Test-only functional candidates. Real HTTP pipeline; synthetic transport, auth identities and cookies.
using System.Net;
using Yarp.ReverseProxy.Model;
using Yarp.Research.ClusterReassignment;

internal static partial class FunctionalCases
{
    private static async Task<LabResponse> HealthSend(LoopbackHost host,CrTrace t,string mode,string outcome)
    {
        LabResponse response;
        if(outcome=="client-cancel")
        {
            var request=host.Begin(mode,outcome,fixedCandidate:true);await host.Enter(request);
            response=await host.Finish(request,cancel:true);
        }
        else response=await host.Send(mode,outcome,fixedCandidate:true);
        var q=response.Request;
        t.Check(mode+" real b1 transport entered",q.BackendCalls==1&&q.Hit?.Destination=="b1"&&q.Hit.Cluster=="B",control:true);
        string? error=outcome switch{"transport"=>"Request","timeout"=>"RequestTimedOut","client-cancel"=>"RequestCanceled",_=>null};
        int? status=outcome switch{"transport"=>502,"timeout"=>504,"http500"=>500,"client-cancel"=>null,_=>200};
        t.Check(mode+" "+outcome+" actual native error",q.Error==error,q.Error,control:true);
        t.Check(mode+" "+outcome+" HTTP status/disconnect",response.Status==status,response.Status,control:true);
        t.Check(mode+" "+outcome+" client cancellation observation",q.ClientCanceled==(outcome=="client-cancel"),control:true);
        t.Check(mode+" actual counters drained",host.Zero(host.A,host.B),control:true);
        return response;
    }
    internal static async Task CR05(CrTrace t)
    {
        foreach(string rate in new[]{".8",".2"})
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            await using var host=await LoopbackHost.Start(t,new(PassiveA:true,PassiveB:true,ActualHealth:true,RateA:rate));
            var b1=host.B.Destinations["b1"];var b2=host.B.Destinations["b2"];
            for(int i=0;i<3;i++)await HealthSend(host,t,mode,"success");
            await HealthSend(host,t,mode,"transport");
            bool control=ControlMode(mode);string label=mode+" A="+rate;
            var outputs=host.HealthOutputs.ToArray();t.Check(label+" four native outputs",outputs.Length==4,control:true);
            var last=outputs.Last();
            t.Check(label+" policy effective state",ReferenceEquals(last.State,host.B),t.Id(last.State),control);
            t.Check(label+" correct destination",ReferenceEquals(last.Destination,b1),control:true);
            t.Check(label+" 25 percent unhealthy",last.Health==DestinationHealth.Unhealthy&&b1.Health.Passive==DestinationHealth.Unhealthy,last.Health.ToString(),control);
            t.Check(label+" B excludes b1",host.B.DestinationsState.AvailableDestinations.SequenceEqual(new[]{b2}),control:control);
            t.Check(label+" A unchanged",host.A.DestinationsState.AllDestinations.All(d=>d.Health.Passive==DestinationHealth.Unknown)&&host.A.DestinationsState.AvailableDestinations.Count==2,control:control);
            t.Check(label+" period 20",last.Period==TimeSpan.FromSeconds(20),last.Period.TotalSeconds,control);
            t.Check(label+" armed at 20",host.Clock.ArmedAt(20).Length==1,host.Clock.ArmedAt(20),control);
            host.At(5);t.Check(label+" still U/excluded at 5",b1.Health.Passive==DestinationHealth.Unhealthy&&!host.Eligible(host.B,b1),control:control);
            host.At(20);t.Check(label+" unknown/eligible at 20",b1.Health.Passive==DestinationHealth.Unknown&&host.Eligible(host.B,b1),control:control);
            t.Check(label+" callbacks targeted B",outputs.All(x=>ReferenceEquals(x.State,host.B)),outputs.Select(x=>t.Id(x.State)).ToArray(),control);
        }
    }
    internal static async Task CR06(CrTrace t)
    {
        foreach(string outcome in new[]{"http500","client-cancel","success","timeout"})
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            await using var host=await LoopbackHost.Start(t,new(PassiveB:true,ActualHealth:true,RateA:".2"));
            for(int i=0;i<3;i++)await HealthSend(host,t,mode,"success");
            await HealthSend(host,t,mode,outcome);
            var outputs=host.HealthOutputs.ToArray();t.Check("four real policy observations",outputs.Length==4,control:true);
            var expected=outcome=="timeout"?DestinationHealth.Unhealthy:DestinationHealth.Healthy;
            t.Check(mode+" "+outcome+" native destination-fault classification",outputs.Last().Health==expected&&host.B.Destinations["b1"].Health.Passive==expected,
                outputs.Last().Health.ToString(),ControlMode(mode));
        }
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            await using var host=await LoopbackHost.Start(t,new(PassiveA:true,ActualHealth:true,RateA:".2"));
            await HealthSend(host,t,mode,"timeout");
            t.Check(mode+" disabled B no real policy output",host.HealthOutputs.IsEmpty&&host.B.Destinations["b1"].Health.Passive==DestinationHealth.Unknown,control:ControlMode(mode));
        }
    }

    // Values stay in memory for replay. Only names, attributes and digests enter trace.
    private static string? Cookie(LabResponse response,string key)=>response.Cookies
        .Select(x=>x.Split(';')[0]).SingleOrDefault(x=>x.StartsWith(key+"=",StringComparison.Ordinal));
    private static bool BOnly(LabResponse response)=>response.Request.BackendCalls==1&&response.Request.Hit?.Cluster=="B"&&
        response.Request.Hit.Destination is "b1" or "b2";
    private static void CookieShape(CrTrace t,string label,LabResponse response,bool expect,bool control)
    {
        string? value=Cookie(response,"AffB");
        t.Check(label+" no A affinity cookie",Cookie(response,"AffA") is null,control:control);
        t.Check(label+" B affinity emission count",response.Cookies.Length==(expect?1:0)&&(value is not null)==expect,
            response.Cookies.Select(LoopbackHost.CookieEvidence).ToArray(),control);
        if(value is not null)
        {
            string full=response.Cookies.Single(x=>x.StartsWith("AffB=",StringComparison.Ordinal));
            var attrs=full.Split(';').Skip(1).Select(x=>x.Trim()).ToArray();
            t.Check(label+" B cookie attributes",attrs.Any(x=>x.Equals("path=/b",StringComparison.OrdinalIgnoreCase))&&
                attrs.Any(x=>x.Equals("httponly",StringComparison.OrdinalIgnoreCase))&&
                attrs.Any(x=>x.Equals("samesite=lax",StringComparison.OrdinalIgnoreCase))&&
                !attrs.Any(x=>x.StartsWith("domain=",StringComparison.OrdinalIgnoreCase)||x.Equals("secure",StringComparison.OrdinalIgnoreCase)),
                attrs,control);
        }
    }
    internal static async Task CR10(CrTrace t)
    {
        foreach(var policies in new[]{(A:"HashCookie",B:"Cookie"),(A:"Cookie",B:"Cookie"),(A:"HashCookie",B:"HashCookie")})
        foreach(var enabled in new[]{(A:false,B:true),(A:true,B:false),(A:true,B:true),(A:false,B:false)})
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            await using var host=await LoopbackHost.Start(t,new(AffA:enabled.A,AffB:enabled.B,PolicyA:policies.A,PolicyB:policies.B));
            bool control=ControlMode(mode);string label=mode+" "+policies.A+"/"+policies.B+" "+enabled.A+"/"+enabled.B;
            var first=await host.Send(mode);Forwarded(t,first,mode);
            t.Check(label+" effective B candidates",BOnly(first),control:true);
            CookieShape(t,label,first,enabled.B,control);
            string? cookie=Cookie(first,"AffB");
            if(cookie is not null)
            {
                // Natural path selection and explicit replay are distinct. No raw cookie in evidence.
                var jar=new CookieContainer();
                jar.SetCookies(new Uri(host.Address,"/b/x"),first.Cookies.Single(x=>x.StartsWith("AffB=",StringComparison.Ordinal)));
                bool aSent=jar.GetCookieHeader(new Uri(host.Address,"/a/x")).Contains("AffB=",StringComparison.Ordinal);
                bool bSent=jar.GetCookieHeader(new Uri(host.Address,"/b/x")).Contains("AffB=",StringComparison.Ordinal);
                t.Check(label+" natural cookie path B only",!aSent&&bSent,new {aSent,bSent},control);
            }
            var second=await host.Send(mode,cookie:cookie);Forwarded(t,second,mode);
            if(enabled.B)
                t.Check(label+" new B cookie round trip",cookie is not null&&second.Request.Hit?.Destination==first.Request.Hit?.Destination,
                    new {first=first.Request.Hit?.Destination,second=second.Request.Hit?.Destination,cookiePresent=cookie is not null},control);
            t.Check(label+" follow-up B only",BOnly(second)&&Cookie(second,"AffA") is null,control:true);
        }
    }
    internal static async Task CR11(CrTrace t)
    {
        foreach(string policy in new[]{"Cookie","HashCookie"})
        foreach(string failure in new[]{"Redistribute","Return503Error"})
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            await using var host=await LoopbackHost.Start(t,new(AffA:true,AffB:true,PolicyA:policy,PolicyB:policy,Failure:failure));
            bool control=ControlMode(mode);string label=mode+" "+policy+" "+failure;
            var mintedB=await host.Send("NB",fixedCandidate:true);var mintedA=await host.Send("NA",fixedCandidate:true);
            string? b=Cookie(mintedB,"AffB"),a=Cookie(mintedA,"AffA");
            t.Check(label+" minted actual A and B cookies",b is not null&&a is not null&&mintedB.Request.Hit?.Destination=="b1"&&mintedA.Request.Hit?.Destination=="a1",control:true);
            var valid=await host.Send(mode,cookie:b);
            t.Check(label+" valid B cookie selects b1",valid.Status==200&&BOnly(valid)&&valid.Request.Hit?.Destination=="b1",control:control);
            foreach(var row in new[]{(Name:"A-only",Value:a,Invalid:false),(Name:"missing",Value:(string?)null,Invalid:false),(Name:"malformed",Value:"AffB=not-a-valid-key",Invalid:true)})
            {
                var result=await host.Send(mode,cookie:row.Value);
                bool reject=row.Invalid&&failure=="Return503Error";
                t.Check(label+" "+row.Name+" expected status/target",reject?result.Status==503&&result.Request.BackendCalls==0:result.Status==200&&BOnly(result),
                    new {result.Status,result.Request.BackendCalls},control);
                t.Check(label+" "+row.Name+" no A cookie",Cookie(result,"AffA") is null,control:control);
                if(!reject)CookieShape(t,label+" "+row.Name,result,true,control);
            }
            await host.Reload(retired:true);
            t.Check(label+" b1 removed",!host.B.Destinations.ContainsKey("b1"),control:true);
            var retired=await host.Send(mode,cookie:b);
            t.Check(label+" retired cookie disposition",failure=="Return503Error"?retired.Status==503&&retired.Request.BackendCalls==0:
                retired.Status==200&&retired.Request.Hit?.Destination=="b2",new {retired.Status,selected=retired.Request.Hit?.Destination},control);
            if(failure=="Redistribute")CookieShape(t,label+" retired",retired,true,control);
            t.Check(label+" retired no A leakage",Cookie(retired,"AffA") is null,control:control);
        }
    }
    private static bool IsAllowed(string identity,string side)=>identity=="both"||identity==side;
    private static async Task AuthMatrix(CrTrace t,bool guard)
    {
        await using var host=await LoopbackHost.Start(t,new(Auth:true,Guard:guard));
        foreach(string mode in CrTrace.Modes("NA","NB","R","C"))
        foreach(string identity in new[]{"anonymous","A","B","both"})
        {
            string matched=mode=="NB"?"B":"A";
            bool original=IsAllowed(identity,matched);
            bool targetAllowed=!guard||(mode is "NA" or "NB")||IsAllowed(identity,"B");
            int expected=identity=="anonymous"?401:!original||!targetAllowed?403:200;
            var result=await host.Send(mode,identity:identity);var q=result.Request;string label=mode+" "+identity+" guard="+guard;
            t.Check(label+" host auth status",result.Status==expected,result.Status,control:mode is "NA" or "NB");
            t.Check(label+" original endpoint policy",q.EndpointPolicy=="Read"+matched,q.EndpointPolicy,control:true);
            t.Check(label+" matched policy evaluated",q.Policies.Contains("Read"+matched),q.Policies.ToArray(),control:true);
            bool expectB=matched=="B"||(guard&&original&&(mode is "C" or "R"));
            t.Check(label+" actual target policy invocation",q.Policies.Contains("ReadB")==expectB,q.Policies.ToArray(),control:mode is "NA" or "NB");
            t.Check(label+" expected backend count",q.BackendCalls==(expected==200?1:0),q.BackendCalls,control:mode is "NA" or "NB");
            if(expected==200)Forwarded(t,result,mode,control:mode is "NA" or "NB");
            if(guard&&expected!=200)t.Check(label+" explicit guard zero forbidden hits",q.BackendCalls==0,control:false);
        }
    }
    internal static Task CR13(CrTrace t)=>AuthMatrix(t,false);
    internal static Task CR14(CrTrace t)=>AuthMatrix(t,true);

    internal static async Task CR15(CrTrace t)
    {
        foreach(string outcome in new[]{"success","transport","throw","cancel-throw","timeout","client-cancel"})
        foreach(string mode in CrTrace.Modes("NB","R","C"))
        {
            await using var host=await LoopbackHost.Start(t,new(PassiveA:true,PassiveB:true));
            bool control=ControlMode(mode),thrown=outcome is "throw" or "cancel-throw",canceled=outcome is "cancel-throw" or "client-cancel";
            var q=host.Begin(mode,outcome,fixedCandidate:true,hold:true);await host.Enter(q);
            host.Snapshot("held "+mode+" "+outcome,host.A,host.B);
            t.Check("one gated cluster and destination",LoopbackHost.Count(host.A)+LoopbackHost.Count(host.B)==1&&host.B.Destinations["b1"].ConcurrentRequestCount==1,control:true);
            var result=await host.Finish(q,canceled);
            host.Snapshot("cleanup "+mode+" "+outcome,host.A,host.B);
            t.Check(mode+" "+outcome+" cleanup exact states",host.Zero(host.A,host.B),control:control);
            int? expected=outcome switch{"transport"=>502,"timeout"=>504,"throw"=>500,"cancel-throw" or "client-cancel"=>null,_=>200};
            t.Check(mode+" "+outcome+" real client disposition",result.Status==expected,result.Status,control);
            t.Check(mode+" "+outcome+" one forwarder no retry",q.ForwarderCalls==1&&q.BackendCalls==(thrown?0:1),control:control);
            t.Check(mode+" "+outcome+" native error/throw boundary",outcome switch
            {"throw"=>q.ExceptionType=="InvalidOperationException","cancel-throw"=>q.ExceptionType is "TaskCanceledException" or "OperationCanceledException",
             "timeout"=>q.Error=="RequestTimedOut","transport"=>q.Error=="Request","client-cancel"=>q.Error=="RequestCanceled",_=>q.Error is null},
             new {q.Error,q.ExceptionType,q.ResponseStarted,q.ClientCanceled},control);
            var calls=host.PassiveCalls.ToArray();
            t.Check(mode+" "+outcome+" passive post-await count",calls.Length==(thrown?0:1),control:control);
            if(calls.Length==1)t.Check(mode+" "+outcome+" passive after destination cleanup",calls[0].DestinationCount==0,control:control);
        }
    }
    internal static async Task CR16(CrTrace t)
    {
        foreach(bool recreate in new[]{false,true})
        foreach(string mode in CrTrace.Modes("R","C"))
        {
            await using var host=await LoopbackHost.Start(t,new(PassiveA:true,PassiveB:true));
            var oldB=host.B;var oldA=host.A;var oldModel=oldB.Model;var oldDest=oldB.Destinations["b1"];
            var old=host.Begin(mode,fixedCandidate:true,hold:true);await host.Enter(old);
            t.Check("old actual backend/identity held",old.Hit?.Host=="b1.test"&&ReferenceEquals(old.Model,oldModel)&&ReferenceEquals(old.Destination,oldDest),control:true);
            var oldCounted=old.RouteState??throw new InvalidOperationException("missing exact route state");
            t.Check("old count gated",LoopbackHost.Count(oldCounted)==1&&oldDest.ConcurrentRequestCount==1,control:true);
            if(recreate)
            {
                await host.Reload(includeB:false);t.Check("B removed",!host.HasB,control:true);
            }
            await host.Reload(changed:true);
            var newB=host.B;var newModel=newB.Model;var newDest=newB.Destinations["b1"];
            t.Check("new model and invoker",!ReferenceEquals(newModel,oldModel)&&!ReferenceEquals(newModel.HttpClient,oldModel.HttpClient),control:true);
            t.Check("actual cluster state identity on reload/recreate",ReferenceEquals(newB,oldB)!=recreate,control:true);
            if(recreate)t.Check("recreated destination new object",!ReferenceEquals(oldDest,newDest),control:true);
            var newer=await host.Send("NB",fixedCandidate:true);Forwarded(t,newer,"NB");
            t.Check("new traffic uses new model and backend",newer.Request.Hit?.Host=="b1v2.test"&&
                ReferenceEquals(newer.Request.Model,newModel)&&ReferenceEquals(newer.Request.Destination,newDest),control:true);
            int beforeNew=LoopbackHost.Count(newB);int beforeNewDest=newDest.ConcurrentRequestCount;
            var ended=await host.Finish(old);
            t.Event("old-request-disposition",new {mode,recreate,ended.Status,old.Error,old.ExceptionType,old.ResponseStarted,
                oldHandler=old.Hit?.Handler,newHandler=newer.Request.Hit?.Handler,disposed=host.Disposals.ToArray()});
            t.Check(mode+" old exact counted state released",LoopbackHost.Count(oldCounted)==0&&oldDest.ConcurrentRequestCount==0,control:ControlMode(mode));
            if(recreate)
                t.Check(mode+" new recreated object unaffected by old cleanup",beforeNew==0&&beforeNewDest==0&&LoopbackHost.Count(newB)==0&&newDest.ConcurrentRequestCount==0,control:ControlMode(mode));
            t.Check(mode+" all current and original counters zero",host.Zero(oldA,oldB,newB),control:ControlMode(mode));
            var calls=host.PassiveCalls.ToArray();
            var oldCalls=calls.Where(x=>ReferenceEquals(x.Destination,oldDest)).ToArray();
            if(recreate)
                t.Check(mode+" old passive callback on original effective object only",oldCalls.Length==1&&ReferenceEquals(oldCalls[0].State,oldB),
                    oldCalls.Select(x=>t.Id(x.State)).ToArray(),ControlMode(mode));
            t.Check(mode+" no old retry",old.ForwarderCalls==1&&old.BackendCalls==1,control:ControlMode(mode));
        }
    }
    internal static async Task CR17(CrTrace t)
    {
        foreach(bool defaultPipeline in new[]{true,false})
        foreach(string outcome in new[]{"success","transport","throw","empty"})
        {
            await using var host=await LoopbackHost.Start(t,new(EmptyB:outcome=="empty",DefaultPipeline:defaultPipeline,PassiveB:true));
            var response=await host.Send("NB",outcome=="empty"?"success":outcome);
            var q=response.Request;string label=(defaultPipeline?"default":"custom")+" "+outcome;
            int status=outcome switch{"transport"=>502,"throw"=>500,"empty"=>503,_=>200};
            t.Check(label+" native disposition",response.Status==status,response.Status,control:true);
            var calls=host.PassiveCalls.ToArray();bool callback=outcome is "success" or "transport";
            t.Check(label+" passive exactly once on normal completion only",calls.Length==(callback?1:0),control:true);
            if(callback)t.Check(label+" passive exact B state and cleanup",ReferenceEquals(calls[0].State,host.B)&&calls[0].DestinationCount==0&&
                ReferenceEquals(calls[0].Destination,q.Destination),control:true);
            t.Check(label+" no leaks",host.Zero(host.A,host.B),control:true);
            t.Check(label+" backend call count",q.BackendCalls==(callback?1:0),control:true);
        }
    }
}
