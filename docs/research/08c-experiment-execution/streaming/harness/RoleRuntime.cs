using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;

namespace StreamingLab;

public sealed record RoleContext(string Run,string Role,TrialDescriptor Trial,
    ExpectedRuntime Identity,string ControlDirectory,string EvidenceDirectory,
    RoleLimit Limits,X509Certificate2? Leaf,X509Certificate2? Root,long JournalLimit);

// Candidate per-trial lifecycle methods. No executable Main, no authority
// inference, no Docker operations. Host orchestration must establish fresh
// process/container state and stop every owned role, independently of this code.
public static class RoleRuntime
{
    private static RoleSignal Signal(RoleContext c,Journal j,string action,string? correlation=null)
        =>new(c.Run,c.Trial.Trial,c.Role,j.Boot,action,correlation);

    private static void Check(RoleContext c)
    {
        if(!c.Trial.Roles.Contains(c.Role,StringComparer.Ordinal)||
            c.Trial.Lane!=c.Identity.Lane||c.Role is not ("proxy" or "sink-a" or "sink-b" or "generator"))
            throw new InvalidDataException("Role/lane mismatch");
        if(c.JournalLimit<1||c.JournalLimit>2147483648L)
            throw new InvalidDataException("Invalid evidence allocation");
        RoleMetrics.Verify(c.Limits);
        // The controller must provide a new directory for every boot.
        Directory.CreateDirectory(c.EvidenceDirectory);
        if(Directory.EnumerateFileSystemEntries(c.EvidenceDirectory).Any())
            throw new InvalidDataException("Role evidence directory not fresh");
    }

    private static FaultHooks Hooks(RoleContext c,Journal j)
        =>new(new FaultGate(c.Run,c.ControlDirectory,j),RequestPlans.PlannedGates(c.Trial,c.Role),j);

    private static async Task<List<PreparedRequest[]>> PrepareRequests(RoleContext c,
        FixtureCatalog fixtures,Journal j,FaultHooks hooks,CancellationToken token)
    {
        var batches=new List<PreparedRequest[]>();
        foreach(var batch in c.Trial.Batches)
        {
            var prepared=new List<PreparedRequest>();
            foreach(var request in batch)
            {
                token.ThrowIfCancellationRequested();
                var a=await RequestPlans.BuildAsync(c.Trial,request,fixtures,j,hooks,token);
                prepared.Add(a);
            }
            batches.Add(prepared.ToArray());
        }
        return batches;
    }

    private static Task Metrics(RoleContext c,RoleCounters counters,CancellationToken token)
        =>RoleMetrics.SampleAsync(Path.Combine(c.EvidenceDirectory,"metrics.csv"),c.Limits,
            ()=>counters.Active,()=>counters.MaxLagTicks,()=>counters.QueuePeak,token);

    public static async Task ServerAsync(RoleContext c,FixtureCatalog fixtures,CancellationToken outer)
    {
        Check(c);
        if(c.Role=="generator")throw new InvalidDataException("Server role expected");
        using var guard=new NoSpoolGuard(c.EvidenceDirectory,c.Role);
        using var journal=new Journal(Path.Combine(c.EvidenceDirectory,"events.jsonl"),c.Role,c.JournalLimit);
        RuntimeIdentity.Verify(c.Identity,journal);
        using var telemetry=new HttpTelemetryTrace(journal);
        var counters=new RoleCounters();
        var hooks=Hooks(c,journal);
        using var lifetime=CancellationTokenSource.CreateLinkedTokenSource(outer);
        var token=lifetime.Token;
        using var shutdown=new CancellationTokenSource();
        WebApplication app;
        if(c.Role=="proxy")
            app=ProxyHost.Create(RequestPlans.Proxy(c.Trial,hooks,shutdown.Token),journal,c.Leaf,c.Root,counters);
        else
        {
            var requests=await PrepareRequests(c,fixtures,journal,hooks,token);
            var oracles=requests.SelectMany(x=>x).ToDictionary(x=>x.Request.Correlation,x=>x.Oracle,StringComparer.Ordinal);
            app=SinkHost.Create(c.Role=="sink-a"?"A":"B",TransportProfile.Parse(c.Trial.Transport),
                c.Leaf,oracles,journal,hooks,counters);
        }
        var metrics=Metrics(c,counters,token);
        bool completed=false;
        try
        {
            await app.StartAsync(token);
            journal.Event("role-ready",detail:c.Trial.Trial);
            await RoleSignals.WaitAsync(c.ControlDirectory,Signal(c,journal,"clock"),token);
            journal.Event("clock-echo",detail:c.Trial.Trial);
            var stop=RoleSignals.WaitAsync(c.ControlDirectory,Signal(c,journal,"stop"),token);
            if(await Task.WhenAny(stop,metrics)==metrics)
            {
                await metrics; // propagate any sampling/resource error
                throw new InvalidOperationException("Metrics ended unexpectedly");
            }
            await stop;
            journal.Event("role-stop-requested",bytes:counters.Active);
            if(c.Role=="proxy")
            {
                shutdown.Cancel();
                journal.Event("role-shutdown-cancel",bytes:counters.Active);
            }
            using var drain=new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await app.StopAsync(drain.Token);
            if(counters.Active!=0)throw new InvalidOperationException("Active request leak");
            completed=true;
        }
        finally
        {
            lifetime.Cancel();
            try{await metrics;}
            catch(OperationCanceledException) when(lifetime.IsCancellationRequested){}
            finally{await app.DisposeAsync();}
        }
        if(completed)
        {
            telemetry.Dispose();
            telemetry.Verify();
            guard.Verify(journal);
            journal.Event("role-stopped",bytes:counters.Peak);
            journal.Event("journal-sealed");
        }
    }

    public static async Task GeneratorAsync(RoleContext c,FixtureCatalog fixtures,CancellationToken outer)
    {
        Check(c);
        if(c.Role!="generator")throw new InvalidDataException("Generator role expected");
        using var guard=new NoSpoolGuard(c.EvidenceDirectory,c.Role);
        using var journal=new Journal(Path.Combine(c.EvidenceDirectory,"events.jsonl"),c.Role,c.JournalLimit);
        RuntimeIdentity.Verify(c.Identity,journal);
        using var telemetry=new HttpTelemetryTrace(journal);
        var counters=new RoleCounters();
        var hooks=Hooks(c,journal);
        using var lifetime=CancellationTokenSource.CreateLinkedTokenSource(outer);
        var token=lifetime.Token;
        using var client=new GeneratorClient(TransportProfile.Parse(c.Trial.Transport),c.Root,journal,hooks,counters);
        var prepared=await PrepareRequests(c,fixtures,journal,hooks,token);
        // Manifest of expected recipe values, independent of later observed bytes.
        WriteNew(Path.Combine(c.EvidenceDirectory,"oracles.json"),prepared.SelectMany(b=>b).Select(a=>new
        {
            correlation=a.Request.Correlation,phase=a.Descriptor.Phase,request=a.RequestExpected,
            response=a.ResponseExpected,application_status=a.Oracle.Status,
            decoded_bytes=a.Compressed?.DecodedBytes,decoded_sha256=a.Compressed?.DecodedSha256,
            wire_sha256=a.Compressed?.WireSha256
        }).ToArray());
        var metrics=Metrics(c,counters,token);
        try
        {
            journal.Event("role-ready",detail:c.Trial.Trial);
            await RoleSignals.WaitAsync(c.ControlDirectory,Signal(c,journal,"clock"),token);
            journal.Event("clock-echo",detail:c.Trial.Trial);
            var start=RoleSignals.WaitAsync(c.ControlDirectory,Signal(c,journal,"start"),token);
            if(await Task.WhenAny(start,metrics)==metrics){await metrics;throw new InvalidOperationException("Metrics ended");}
            await start;
            int index=0;
            foreach(var batch in prepared)
            {
                token.ThrowIfCancellationRequested();
                if(metrics.IsCompleted){await metrics;throw new InvalidOperationException("Metrics ended");}
                // Explicit release only after controller independently validates
                // previous controls/evidence. No implicit advance.
                var release=RoleSignals.WaitAsync(c.ControlDirectory,
                    Signal(c,journal,"batch","batch-"+(index+1)),token);
                if(await Task.WhenAny(release,metrics)==metrics)
                {await metrics;throw new InvalidOperationException("Metrics ended before batch release");}
                await release;
                journal.Event("batch-start",bytes:batch.Length,detail:batch[0].Descriptor.Phase);
                using var requestLifetime=CancellationTokenSource.CreateLinkedTokenSource(token);
                Task? abortWatcher=null;
                if(batch.Length==1&&batch[0].Descriptor.Fault=="abort")
                    abortWatcher=RoleSignals.WaitAsync(c.ControlDirectory,
                        Signal(c,journal,"abort",batch[0].Request.Correlation),requestLifetime.Token);
                Task<object> running=RunBatch(batch,c,client,journal,counters,requestLifetime.Token);
                if(abortWatcher is not null)
                {
                    var first=await Task.WhenAny(running,abortWatcher,metrics);
                    if(first==abortWatcher)
                    {
                        await abortWatcher;
                        journal.Event("generator-client-abort",batch[0].Request.Correlation,batch[0].Request.Attempt);
                        requestLifetime.Cancel();
                    }
                    else if(first==metrics)
                    {
                        requestLifetime.Cancel();await metrics;
                        throw new InvalidOperationException("Metrics ended during request");
                    }
                }
                else if(await Task.WhenAny(running,metrics)==metrics)
                {
                    requestLifetime.Cancel();await metrics;
                    throw new InvalidOperationException("Metrics ended during request");
                }
                var observed=await running;
                requestLifetime.Cancel();
                if(abortWatcher is not null)
                    try{await abortWatcher;}catch(OperationCanceledException) when(requestLifetime.IsCancellationRequested){}
                WriteNew(Path.Combine(c.EvidenceDirectory,"batch-"+(++index)+".json"),observed);
                journal.Event("batch-drained",bytes:counters.Active,detail:"batch-"+index);
                journal.Event("batch-end",bytes:batch.Length,detail:batch[0].Descriptor.Phase);
                // No next batch without a fresh boot-bound release signal.
            }
            if(counters.Active!=0)throw new InvalidOperationException("Generator active request leak");
        }
        finally
        {
            lifetime.Cancel();
            try{await metrics;}catch(OperationCanceledException) when(lifetime.IsCancellationRequested){}
            finally{client.Dispose();}
        }
        telemetry.Dispose();
        telemetry.Verify();
        guard.Verify(journal);
        journal.Event("role-complete",bytes:counters.Peak);
        journal.Event("journal-sealed");
    }

    private static async Task<object> RunBatch(PreparedRequest[] batch,RoleContext c,
        GeneratorClient client,Journal journal,RoleCounters counters,CancellationToken token)
    {
        if(batch.Any(a=>a.Descriptor.TlsProbe is not null))
        {
            if(c.Trial.Group!="Q00" || batch.Length!=1 || c.Root is null)
                throw new InvalidDataException("Invalid TLS qualification batch");
            var a=batch[0];
            using var active=counters.Enter();
            return await QualificationTls.ProbeAsync(a.Descriptor.TlsProbe!,a.Request.Correlation,
                a.Request.Attempt,c.Root,journal,token);
        }
        if(batch.Any(a=>a.RawCell is not null))
        {
            if(batch.Length!=1||batch[0].RawCell is null||batch[0].RawBody is null)
                throw new InvalidDataException("Raw batch mismatch");
            var a=batch[0];
            using var active=counters.Enter();
            return await RawFraming.SendAsync(a.RawCell!,a.Request.Correlation,a.Request.Attempt,
                a.RawBody!,c.Root,journal,token);
        }
        return await client.BatchAsync(batch.Select(a=>a.Request).ToArray(),c.Trial.Mode=="direct",token);
    }

    private static void WriteNew(string path,object value)
    {
        using var file=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.Read);
        JsonSerializer.Serialize(file,value);
        file.Flush(true);
    }
}
