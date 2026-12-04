namespace StreamingLab;

public sealed record NegativeReplayPlan(string Correlation, string OriginalAttempt,
    string ReplayAttempt, long Bytes, string ExpectedTarget);

// Logical outbound invocations are not proof of physical TCP/HTTP2 attempts.
// Independently count observed sink attempts and instrument transport when
// necessary. The intentional negative control is limited to exactly one
// synthetic main S06 request, not a generic forwarding retry implementation.
public sealed class OutboundEvidenceHandler(HttpMessageHandler inner, Journal journal,
    NegativeReplayPlan? negative) : DelegatingHandler(inner)
{
    private int _resend;
    public static (string correlation,string attempt) ReadIdentity(HttpRequestMessage request)
    {
        string Read(string name)
        {
            if (!request.Headers.TryGetValues(name,out var values))
                throw new InvalidDataException("Missing outbound correlation");
            var entries=values.Take(2).ToArray();
            if(entries.Length!=1 || entries[0].Length is <1 or >80)
                throw new InvalidDataException("Invalid outbound correlation");
            return entries[0];
        }
        return (Read("X-Lab-Correlation"),Read("X-Lab-Attempt"));
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken token)
    {
        var (correlation,attempt)=ReadIdentity(request);
        using var telemetry=HttpTelemetryTrace.Bind(correlation,attempt);
        journal.Event("outbound-handler-send",correlation,attempt,detail:request.Version.ToString());
        try
        {
            var result=await base.SendAsync(request,token);
            journal.Event("outbound-handler-headers",correlation,attempt,(int)result.StatusCode,
                result.Version.ToString());
            return result;
        }
        catch(HttpRequestException) when(negative is not null &&
            negative.Correlation==correlation && negative.OriginalAttempt==attempt &&
            !token.IsCancellationRequested)
        {
            if(Interlocked.Exchange(ref _resend,1)!=0)
                throw new InvalidOperationException("More than one explicit negative replay");
            var uri=request.RequestUri;
            if(negative.Bytes!=10L*1024*1024 || negative.ExpectedTarget!="A" ||
                negative.ReplayAttempt==attempt || uri is null || uri.Scheme!="https" ||
                uri.Host!="sink-a" || uri.Port!=8080 || uri.AbsolutePath!="/a/ingress" ||
                !string.IsNullOrEmpty(uri.Query) || request.Method!=HttpMethod.Post)
                throw new InvalidDataException("Negative replay outside exact synthetic scope");
            using var replay=new HttpRequestMessage(HttpMethod.Post,uri)
            {
                Version=request.Version,VersionPolicy=HttpVersionPolicy.RequestVersionExact
            };
            replay.Headers.Add("X-Lab-Correlation",correlation);
            replay.Headers.Add("X-Lab-Attempt",negative.ReplayAttempt);
            replay.Headers.Add("X-Lab-Role","A");
            replay.Headers.Add("X-Lab-Target","A");
            replay.Headers.Add("SOAPAction","\"urn:lab:A:Invoke\"");
            var body=PayloadPlan.Create("soap11","A",negative.Bytes);
            replay.Content=new SingleSendContent(RequestBody.FromPlan(body,0,journal,
                correlation,negative.ReplayAttempt),true,
                ()=>journal.Event("negative-replay-reserialization",correlation,negative.ReplayAttempt));
            replay.Content.Headers.ContentType=System.Net.Http.Headers.MediaTypeHeaderValue.Parse("text/xml; charset=utf-8");
            journal.Event("negative-resend-start",correlation,negative.ReplayAttempt,negative.Bytes);
            // Deliberately separate synthetic send, never replay arbitrary captured user data.
            using var replayTelemetry=HttpTelemetryTrace.Bind(correlation,negative.ReplayAttempt);
            var result=await base.SendAsync(replay,token);
            journal.Event("negative-resend-headers",correlation,negative.ReplayAttempt,
                (int)result.StatusCode,result.Version.ToString());
            return result;
        }
    }
}
