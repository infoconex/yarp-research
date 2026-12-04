// Candidate functional controls and CR03/07. Scientific dispatcher remains disabled.
using Yarp.ReverseProxy.Model;
using Yarp.Research.ClusterReassignment;

internal static partial class FunctionalCases
{
    private static bool ControlMode(string mode)=>mode!="C";
    private static void Forwarded(CrTrace t,LabResponse response,string mode,bool control=true)
    {
        var q=response.Request;string expected=mode=="NA"?"A":"B";
        t.Check(mode+" successful status",response.Status==200,response.Status,control);
        t.Check(mode+" exactly one effective backend",q.BackendCalls==1&&q.Hit?.Cluster==expected&&q.Hit.Destination.StartsWith(expected.ToLowerInvariant(),StringComparison.Ordinal),control:control);
        t.Check(mode+" actual route transform",q.Hit?.Marker==(mode is "NB" or "R"?"B":"A"),q.Hit?.Marker,control);
        t.Check(mode+" exact HTTP/1.1",q.Hit?.Version=="1.1",q.Hit?.Version,control);
    }
    internal static async Task Control(CrTrace t)
    {
        await using(var host=await LoopbackHost.Start(t,new()))
        {
            foreach(string mode in CrTrace.Modes("NA","NB","R"))
            {
                var response=await host.Send(mode,fixedCandidate:true);
                Forwarded(t,response,mode);
                t.Check(mode+" zero counters",host.Zero(host.A,host.B),control:true);
                t.Check(mode+" retained matched endpoint",response.Request.Endpoint is not null&&response.Request.Route==(mode=="NA"?"rA":"rB"),control:true);
            }
            t.Check("three actual forwarder events",host.Telemetry.Invokes.Count==3,control:true);
            t.Check("three actual completed activities",host.Telemetry.Activities.Count==3,control:true);
        }
        await using(var host=await LoopbackHost.Start(t,new(EmptyB:true,DefaultPipeline:true)))
        {
            var result=await host.Send("NB");
            t.Check("default empty B baseline",result.Status==503&&result.Request.Error=="NoAvailableDestinations"&&result.Request.BackendCalls==0,control:true);
            t.Check("empty B zero counts",host.Zero(host.A,host.B),control:true);
        }
        // CR04 supplemental parameterless-pipeline baseline, same approved flag combinations.
        foreach(var flags in new[]{(A:true,B:true),(A:true,B:false),(A:false,B:true)})
        {
            await using var host=await LoopbackHost.Start(t,new(DefaultPipeline:true,PassiveA:flags.A,PassiveB:flags.B));
            var response=await host.Send("NB");Forwarded(t,response,"NB");
            var calls=host.PassiveCalls.ToArray();
            t.Check("default CR04 effective B flag",calls.Length==(flags.B?1:0),control:true);
            if(flags.B)t.Check("default CR04 actual B callback and cleanup",ReferenceEquals(calls[0].State,host.B)&&ReferenceEquals(calls[0].Destination,response.Request.Destination)&&calls[0].DestinationCount==0,control:true);
            t.Check("default CR04 zero counters",host.Zero(host.A,host.B),control:true);
        }
    }
    internal static async Task CR03(CrTrace t)
    {
        foreach(var row in new[]{(Mode:"NB",Default:true),(Mode:"NB",Default:false),(Mode:"R",Default:false),(Mode:"C",Default:false)}.Where(row=>!CrTrace.ControlOnly||row.Mode!="C"))
        {
            await using var host=await LoopbackHost.Start(t,new(EmptyB:true,DefaultPipeline:row.Default));
            var result=await host.Send(row.Mode);var q=result.Request;bool control=ControlMode(row.Mode);
            t.Check(row.Mode+" empty B 503",result.Status==503,result.Status,control);
            t.Check(row.Mode+" exact error",q.Error=="NoAvailableDestinations",q.Error,control);
            t.Check(row.Mode+" no forwarder sends or native invocation",q.BackendCalls==0&&q.ForwarderCalls==0&&host.Telemetry.Invokes.IsEmpty,control:control);
            t.Check(row.Mode+" zero counters",host.Zero(host.A,host.B),control:control);
            t.Check(row.Mode+" one activity",host.Telemetry.Activities.Count==1,control:true);
            t.Check(row.Mode+" effective cluster activity",host.Telemetry.Activities.Single().Cluster=="B",host.Telemetry.Activities.ToArray(),control);
        }
    }
    private static void Alternation(CrTrace t,string label,List<string> order,bool control)
    {
        var counts=order.GroupBy(x=>x).ToDictionary(x=>x.Key,x=>x.Count());
        t.Check(label+" alternate",order.Count==20&&order.Zip(order.Skip(1),(a,b)=>a!=b).All(x=>x),order,control);
        t.Check(label+" ten each",counts.Count==2&&counts.Values.All(x=>x==10),counts,control);
    }
    private static async Task<string> Pick(LoopbackHost host,CrTrace t,string mode)
    {
        var response=await host.Send(mode);Forwarded(t,response,mode);
        t.Check("RoundRobin cleanup",host.Zero(host.A,host.B),control:true);
        return response.Request.Hit!.Destination;
    }
    internal static async Task CR07(CrTrace t)
    {
        foreach(string mode in CrTrace.Modes("NA","NB"))
        {
            await using var host=await LoopbackHost.Start(t,new());var list=new List<string>();
            for(int i=0;i<20;i++)list.Add(await Pick(host,t,mode));
            Alternation(t,mode,list,true);
        }
        foreach(string mode in CrTrace.Modes("R","C"))
        {
            await using var host=await LoopbackHost.Start(t,new());var a=new List<string>();var b=new List<string>();
            for(int i=0;i<20;i++){a.Add(await Pick(host,t,"NA"));b.Add(await Pick(host,t,mode));}
            Alternation(t,"A paired "+mode,a,mode=="R");Alternation(t,mode+" paired A",b,mode=="R");
        }
        if(!CrTrace.ControlOnly)await using(var host=await LoopbackHost.Start(t,new()))
        {
            var list=new List<string>();for(int i=0;i<10;i++){list.Add(await Pick(host,t,"NB"));list.Add(await Pick(host,t,"C"));}
            Alternation(t,"NB/C shared B",list,false);
        }
    }
}
