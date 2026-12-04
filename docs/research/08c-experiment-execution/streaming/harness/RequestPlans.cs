using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;

namespace StreamingLab;

// Deserializes static per-attempt descriptors. This does not authorize or launch
// a trial. The host controller must bind them to the immutable schedule and run.
public sealed record AttemptDescriptor
{
    public required string Correlation { get; init; }
    public required string Phase { get; init; }
    public required long RequestBytes { get; init; }
    public required long ResponseBytes { get; init; }
    public required string Role { get; init; }
    public required string Format { get; init; }
    public string? Outcome { get; init; }
    public string? FixtureId { get; init; }
    public string? Selector { get; init; }
    public int[]? SplitOffsets { get; init; }
    public int? PauseAfterOffset { get; init; }
    public bool KnownLength { get; init; } = true;
    public bool ExpectContinue { get; init; }
    public string? LockedFeature { get; init; }
    public string? Kind { get; init; }
    public long? DecodedBytes { get; init; }
    public string? RawCellId { get; init; }
    public bool RequestIsUpperBound { get; init; }
    public long SinkReadRate { get; init; }
    public string? Fault { get; init; }
    public string? Gate { get; init; }
    public long Rate { get; init; }
    public int? TotalSeconds { get; init; }
    public int? IdleSeconds { get; init; }
    public bool ExplicitProxyReplay { get; init; }
    public int? PaceSeconds { get; init; }
    public string? TlsProbe { get; init; }
    public string Attempt => Correlation + ".1";
}

public sealed record TrialDescriptor
{
    public required string Trial { get; init; }
    public required int Sequence { get; init; }
    public required string Group { get; init; }
    public required string Lane { get; init; }
    public required int Rep { get; init; }
    public required int Seed { get; init; }
    public required string CellId { get; init; }
    public required string Mode { get; init; }
    public required string Transport { get; init; }
    public required string Direction { get; init; }
    public required int Concurrency { get; init; }
    public required string[] Roles { get; init; }
    public required AttemptDescriptor[][] Batches { get; init; }
    public required int ReservedRequests { get; init; }
    public required long ReservedTrafficBytes { get; init; }
    public required int ExplicitProxyReplay { get; init; }
    public required bool ExecutionPermitted { get; init; }

    public static TrialDescriptor Read(Stream input, bool qualificationOnly = false)
    {
        var trial=JsonSerializer.Deserialize<TrialDescriptor>(input,new JsonSerializerOptions
        {
            PropertyNamingPolicy=JsonNamingPolicy.SnakeCaseLower,
            MaxDepth=32
        }) ?? throw new InvalidDataException("Missing descriptor");
        // It is deliberately a non-authorizing plan, even when consumed by a
        // separately gated future runtime.
        if(trial.ExecutionPermitted || trial.Lane is not ("S" or "M") ||
            trial.Rep is <1 or >3 || trial.Seed!=8100+trial.Rep ||
            trial.Sequence is <1 or >2028 || trial.Concurrency is <1 or >4 ||
            (qualificationOnly ? trial.Group != "Q00" || trial.Sequence > 18 ||
                trial.Mode is not ("direct" or "native" or "header" or "prefix")
                : trial.Group is not ("S01" or "S02" or "S03" or "S04" or "S05" or "S06")) ||
            trial.Batches.Length==0 || trial.Batches.Any(x=>x.Length<1 || x.Length>trial.Concurrency))
            throw new InvalidDataException("Invalid trial identity or topology");
        var attempts=trial.Batches.SelectMany(x=>x).ToArray();
        if(attempts.Length+trial.ExplicitProxyReplay!=trial.ReservedRequests ||
            attempts.Select(x=>x.Correlation).Distinct(StringComparer.Ordinal).Count()!=attempts.Length ||
            attempts.Any(x=>x.RequestBytes<1 || x.RequestBytes>Bounds.BodyBytes+1 ||
                x.ResponseBytes<1 || x.ResponseBytes>Bounds.BodyBytes+1 ||
                x.Role is not ("A" or "B" or "anonymous") ||
                x.Phase is not ("pre" or "main" or "warmup" or "post")) ||
            trial.ExplicitProxyReplay!=(trial.Mode=="negative-replay"?1:0))
            throw new InvalidDataException("Attempt accounting mismatch");
        if (qualificationOnly && (trial.ExplicitProxyReplay != 0 ||
            attempts.Any(x => x.Fault is not null || x.Gate is not null || x.ExplicitProxyReplay ||
                x.LockedFeature is not null || x.RawCellId is not null || x.Kind is not null ||
                x.TlsProbe is not (null or "tls-hostname" or "tls-root") ||
                x.TotalSeconds is not (null or 120))))
            throw new InvalidDataException("Science or unsupported fault in qualification plan");
        var roles=new HashSet<string>(new[]{"generator","collector","sink-a","sink-b"},StringComparer.Ordinal);
        if(trial.Mode!="direct") roles.Add("proxy");
        if(trial.Roles.Length!=roles.Count || !roles.SetEquals(trial.Roles))
            throw new InvalidDataException("Role allocation differs from plan");
        long bytes=attempts.Sum(x=>checked(x.RequestBytes+x.ResponseBytes+16384));
        if(trial.ExplicitProxyReplay==1)
            bytes=checked(bytes+10L*1024*1024+1024+16384);
        if(checked(bytes*(trial.Mode=="direct"?1:2))>trial.ReservedTrafficBytes)
            throw new InvalidDataException("Trial exceeds reserved offered-byte bound");
        return trial;
    }
}

public sealed record PreparedRequest(AttemptDescriptor Descriptor, GeneratorRequest Request,
    SinkOracle Oracle, BodyDigest RequestExpected, BodyDigest ResponseExpected,
    string? RawCell, byte[]? RawBody, GzipRecipe? Compressed);

public static class RequestPlans
{
    public static IReadOnlyDictionary<string,int[]> ReceiverSplits(TrialDescriptor trial)
        => trial.Batches.SelectMany(b=>b).Where(x=>x.SplitOffsets is {Length:>0})
            .ToDictionary(x=>x.Correlation,x=>x.SplitOffsets!,StringComparer.Ordinal);

    public static PlannedGate[] PlannedGates(TrialDescriptor trial,string role)
    {
        var result=new List<PlannedGate>();
        foreach(var a in trial.Batches.SelectMany(x=>x).Where(a=>a.Phase=="main"))
        {
            void Add(GatePhase phase)=>result.Add(new(a.Correlation,a.Attempt,phase));
            if(role=="generator" && a.SplitOffsets is {Length:>0} splits)
                for(int i=0;i<splits.Length;i++) Add(i switch
                {0=>GatePhase.FixtureSplit1,1=>GatePhase.FixtureSplit2,_=>throw new InvalidDataException("Too many split gates")});
            if(trial.Group=="S05" && a.Fault!="total")
            {
                var pair=a.Gate switch
                {
                    "classifier"=>("proxy",GatePhase.Classifier),
                    "connect"=>("proxy",GatePhase.Connect),
                    "headers"=>("sink-a",GatePhase.Headers),
                    "midupload"=>("sink-a",GatePhase.MidUpload),
                    "midresponse"=>("sink-a",GatePhase.MidResponse),
                    "client-read"=>("generator",GatePhase.ClientRead),
                    _=>throw new InvalidDataException("Unknown S05 phase")
                };
                if(role==pair.Item1) Add(pair.Item2);
            }
            if(trial.Group=="S06" && role=="sink-a")
                Add(a.Fault switch
                {
                    "before-body"=>GatePhase.BeforeBody,
                    "midstream"=>GatePhase.MidUpload,
                    "postcommit"=>GatePhase.PostCommit,
                    _=>throw new InvalidDataException("Unknown S06 fault")
                });
        }
        return result.ToArray();
    }

    public static ProxyOptions Proxy(TrialDescriptor trial,FaultHooks? hooks,CancellationToken shutdown=default)
    {
        var main=trial.Batches.SelectMany(x=>x).Where(x=>x.Phase=="main").ToArray();
        var locked=main.SingleOrDefault(x=>x.LockedFeature is not null);
        var total=main.SingleOrDefault(x=>x.TotalSeconds is not null)?.TotalSeconds;
        NegativeReplayPlan? replay=null;
        if(trial.Mode=="negative-replay")
        {
            var request=main.Single(x=>x.ExplicitProxyReplay);
            replay=new(request.Correlation,request.Attempt,request.Correlation+".2",
                request.RequestBytes,"A");
        }
        return new(trial.Mode,TransportProfile.Parse(trial.Transport),
            trial.Group=="S05" || (trial.Group=="Q00" && trial.CellId=="long-progress")
                ?Bounds.IdleTimeout:TimeSpan.FromSeconds(100),
            trial.Mode=="prefix" && total is int seconds?TimeSpan.FromSeconds(seconds):null,
            locked?.LockedFeature,locked?.Correlation,hooks,replay,ReceiverSplits(trial),shutdown);
    }

    // Uses independently planned body recipes/known fixture digests, never
    // observed sink results as the expected oracle. Exact hashes still require
    // future runtime qualification of generation and fixture interpretation.
    public static async Task<PreparedRequest> BuildAsync(TrialDescriptor trial,
        AttemptDescriptor a,FixtureCatalog fixtures,Journal journal,FaultHooks? hooks,
        CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        string selector=a.Selector??"A",target=a.Selector??"A";
        var headers=new Dictionary<string,string>(StringComparer.Ordinal);
        string attempt=a.Attempt;
        bool fault=a.Outcome=="fault",trailers=a.Outcome=="trailer";
        int status=fault?(a.Format=="json"?400:500):200;
        long sendRate=trial.Direction=="download"?0:a.Rate;
        long responseRate=trial.Direction=="download"?a.Rate:0;
        if(a.PaceSeconds is int pace)
        {
            if(pace!=15 || a.Phase!="warmup") throw new InvalidDataException("Unexpected warmup duration");
            if(trial.Direction=="download") responseRate=a.ResponseBytes/pace;
            else sendRate=a.RequestBytes/pace;
        }
        RequestBody body;
        BodyDigest expected;
        byte[]? raw=null;
        GzipRecipe? gzip=null;
        if(a.FixtureId is not null)
        {
            var fixture=fixtures.Fixtures.Single(x=>x.Id==a.FixtureId);
            if(fixture.ByteCount!=a.RequestBytes || fixture.Format!=a.Format ||
                fixture.PauseAfterOffset!=a.PauseAfterOffset ||
                !fixture.SplitOffsets.SequenceEqual(a.SplitOffsets??[]))
                throw new InvalidDataException("Fixture descriptor mismatch");
            target=fixture.BodyAuthority;
            selector=fixture.Headers["X-Lab-Target"];
            if(a.Selector!=selector) throw new InvalidDataException("Fixture selector mismatch");
            foreach(var (key,value) in fixture.Headers)
                if(key!="X-Lab-Target") headers.Add(key,value);
            // Verify recipe hash/length separately from later observed streaming hash.
            _=FixtureRecipes.Materialize(fixture);
            expected=new(fixture.ByteCount,fixture.Sha256);
            body=RequestBody.FromFixture(fixture,async (offset,ct)=>
            {
                journal.Event("fixture-split-write",a.Correlation,attempt,offset);
                int index=Array.IndexOf(fixture.SplitOffsets,offset);
                if(hooks is null) throw new InvalidDataException("Split barrier missing");
                await hooks.ReachAsync(a.Correlation,attempt,index==0?GatePhase.FixtureSplit1:GatePhase.FixtureSplit2,
                    offset,null,ct);
            });
        }
        else
        {
            headers.Add("Content-Type",a.Format switch
            {
                "json"=>"application/json",
                "soap11"=>"text/xml; charset=utf-8",
                "soap12"=>$"application/soap+xml; charset=utf-8; action=\"urn:lab:{target}:Invoke\"",
                _=>throw new InvalidDataException("Unknown format")
            });
            if(a.Format=="soap11") headers.Add("SOAPAction",$"\"urn:lab:{target}:Invoke\"");
            if(a.Kind=="gzip-boundary")
            {
                if(a.DecodedBytes is not long decoded || !a.RequestIsUpperBound)
                    throw new InvalidDataException("Missing gzip decoded bound");
                gzip=await GzipFixture.CreateAsync(decoded,token);
                var wire=gzip.Wire;
                if(wire.LongLength>a.RequestBytes) throw new InvalidDataException("Gzip exceeds reservation");
                headers.Add("Content-Encoding","gzip");
                expected=new(wire.LongLength,gzip.WireSha256);
                body=new(wire.LongLength,(stream,ct)=>stream.WriteAsync(wire.AsMemory(),ct).AsTask());
            }
            else
            {
                var payload=PayloadPlan.Create(a.Format,target,a.RequestBytes);
                expected=payload.ExpectedDigest();
                body=RequestBody.FromPlan(payload,sendRate,journal,a.Correlation,attempt);
                if(a.RawCellId is not null)
                {
                    if(a.RequestBytes!=1024) throw new InvalidDataException("Raw fixture size mismatch");
                    using var bounded=new MemoryStream(1024);
                    var actual=await payload.WriteAsync(bounded,0,(_,_)=>ValueTask.CompletedTask,token);
                    if(actual!=expected) throw new InvalidDataException("Raw fixture hash mismatch");
                    raw=bounded.ToArray();
                }
            }
        }
        var response=PayloadPlan.Create(a.Format,target,a.ResponseBytes,response:true,fault:fault);
        var responseExpected=response.ExpectedDigest();
        var request=new GeneratorRequest(a.Correlation,attempt,a.Role,selector,headers,body,
            a.KnownLength,a.ExpectContinue,trailers);
        var oracle=new SinkOracle(expected,response,status,trailers,a.SinkReadRate,responseRate,a.Role);
        return new(a,request,oracle,expected,responseExpected,a.RawCellId,raw,gzip);
    }
}
