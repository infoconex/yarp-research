using System.Collections.Concurrent;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Xml;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace StreamingLab;

public sealed record SinkOracle(BodyDigest ExpectedRequest, PayloadPlan Response, int Status,
    bool Trailers, long ReadBytesPerSecond, long WriteBytesPerSecond, string Role);

// Per-process effects are deliberately synthetic, not application durability proof.
public sealed class CommitLedger(Journal journal)
{
    private readonly ConcurrentDictionary<string, string> _commits = new(StringComparer.Ordinal);
    public bool Commit(string correlation, string observedAttempt, BodyDigest digest)
    {
        bool first = _commits.TryAdd(correlation, observedAttempt);
        journal.Event(first ? "commit" : "duplicate-commit-attempt",
            correlation, observedAttempt, digest.Bytes, digest.Sha256);
        return first;
    }
}

public sealed class PacedReadBody(Stream inner, long rate) : ReadOnlyBody(inner)
{
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private long _bytes;
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default)
    {
        if (buffer.IsEmpty) return 0;
        int n = await Inner.ReadAsync(buffer[..Math.Min(buffer.Length, 16384)], token);
        _bytes += n;
        if (rate > 0 && n > 0)
        {
            var delay = TimeSpan.FromSeconds(_bytes / (double)rate) - _clock.Elapsed;
            if (delay > TimeSpan.Zero) await Task.Delay(delay, token);
        }
        return n;
    }
}

public static class SinkHost
{
    public static WebApplication Create(string target, TransportProfile transport,
        X509Certificate2? leaf, IReadOnlyDictionary<string, SinkOracle> oracles, Journal journal,
        FaultHooks? hooks = null, RoleCounters? counters = null)
    {
        if (target is not ("A" or "B")) throw new InvalidDataException("Unknown sink");
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [] });
        KestrelEvidence.Configure(builder.Logging,journal);
        builder.WebHost.ConfigureKestrel(k => transport.Configure(k, leaf, Bounds.BodyBytes,journal));
        var app = builder.Build();
        if (counters is not null)
            app.Use(async (HttpContext context, RequestDelegate next) =>
            {
                using var active = counters.Enter();
                await next(context);
            });
        var ledger = new CommitLedger(journal);
        // Internal sentinel for external-DTD negative controls. No resolver
        // call is permitted; a hit is an actual safety violation, not a 2xx.
        app.MapGet("/resolver-sentinel", (HttpContext context) =>
        {
            journal.Event("resolver-sentinel-hit",detail:target);
            context.Response.StatusCode=410;
            return Task.CompletedTask;
        });
        app.MapPost("/" + target.ToLowerInvariant() + "/ingress", async (HttpContext context) =>
        {
            SyntheticIdentity id;
            try { id = SyntheticIdentity.Read(context.Request); }
            catch (InvalidDataException) { context.Response.StatusCode = 400; return; }
            // Unique sink attempt ID, independent of the forwarded client attempt ID.
            string observed = Guid.NewGuid().ToString("N");
            journal.Event("sink-attempt", id.Correlation, observed, detail: id.Attempt);
            journal.Event("sink-protocol", id.Correlation, observed, detail: context.Request.Protocol);
            if (!oracles.TryGetValue(id.Correlation, out var oracle) ||
                oracle.Role != id.Role || !Admission.Authorized(id.Role, target))
            {
                journal.Event("sink-deny", id.Correlation, observed, detail: target);
                context.Response.StatusCode = 403;
                journal.Event("sink-terminal", id.Correlation, observed, detail:"403");
                return;
            }
            if (context.Request.Headers.ContainsKey("Content-Encoding"))
            {
                context.Response.StatusCode = 415;
                journal.Event("sink-compression-deny",id.Correlation,observed);
                journal.Event("sink-terminal",id.Correlation,observed,detail:"415");
                return;
            }
            bool firstRead = true, firstWrite = true;
            try
            {
                if (hooks is not null)
                    await hooks.ReachAsync(id.Correlation, id.Attempt, GatePhase.BeforeBody, 0,
                        context.Abort, context.RequestAborted);
                using var paced = new PacedReadBody(context.Request.Body, oracle.ReadBytesPerSecond);
                using var gateBody = new AfterReadGateBody(paced, hooks, id.Correlation, id.Attempt, context.Abort);
                var inboundProgress=new ProgressTrace(journal,"sink-inbound-progress",id.Correlation,observed);
                var validated = await FullBodyValidation.ValidateAsync(gateBody,
                    SyntheticIdentity.Contract(context.Request), (n, count) =>
                    {
                        if (firstRead && n > 0)
                        {
                            firstRead = false;
                            journal.Event("sink-first-read", id.Correlation, observed, count);
                        }
                        inboundProgress.Observe(count,final:n==0);
                        if (n == 0) journal.Event("sink-read-eof", id.Correlation, observed, count);
                    }, context.RequestAborted);
                if (validated.Target != target || validated.Digest != oracle.ExpectedRequest)
                    throw new InvalidDataException("Full-body authority or oracle mismatch");
                journal.Event("sink-validated", id.Correlation, observed,
                    validated.Digest.Bytes, validated.Digest.Sha256);
                // Application fault responses are not successful effects.
                if (oracle.Status < 400 && !ledger.Commit(id.Correlation, observed, validated.Digest))
                { context.Response.StatusCode = 409; return; }
                if (hooks is not null)
                {
                    await hooks.ReachAsync(id.Correlation, id.Attempt, GatePhase.PostCommit,
                        validated.Digest.Bytes, context.Abort, context.RequestAborted);
                    await hooks.ReachAsync(id.Correlation, id.Attempt, GatePhase.Headers,
                        validated.Digest.Bytes, context.Abort, context.RequestAborted);
                }
                context.Response.StatusCode = oracle.Status;
                context.Response.ContentType = SyntheticIdentity.Contract(context.Request).Format switch
                { "soap11" => "text/xml", "soap12" => "application/soap+xml", _ => "application/json" };
                if (oracle.Trailers)
                {
                    if (!context.Response.SupportsTrailers())
                        throw new InvalidDataException("Trailers not supported on negotiated transport");
                    context.Response.DeclareTrailer("X-Lab-Trailer");
                }
                else context.Response.ContentLength = oracle.Response.Length;
                var progress=new ProgressTrace(journal,"sink-response-progress",id.Correlation,observed);
                var digest = await oracle.Response.WriteAsync(context.Response.Body,
                    oracle.WriteBytesPerSecond, async (count, token) =>
                    {
                        if (firstWrite)
                        {
                            firstWrite = false;
                            journal.Event("sink-first-response", id.Correlation, observed, count);
                            if (hooks is not null)
                                await hooks.ReachAsync(id.Correlation, id.Attempt, GatePhase.MidResponse,
                                    count, context.Abort, token);
                        }
                        progress.Observe(count);
                    }, context.RequestAborted);
                progress.Observe(digest.Bytes,final:true);
                if (oracle.Trailers) context.Response.AppendTrailer("X-Lab-Trailer", "synthetic");
                journal.Event("sink-last-response", id.Correlation, observed, digest.Bytes, digest.Sha256);
            }
            catch (Exception ex) when (ex is InvalidDataException or JsonException or XmlException or
                LimitExceededException or BadHttpRequestException or OperationCanceledException)
            {
                journal.Event("sink-reject", id.Correlation, observed, detail: ex.GetType().Name);
                if (context.Response.HasStarted) context.Abort();
                else context.Response.StatusCode = ex switch
                {
                    LimitExceededException => 413,
                    BadHttpRequestException bad => bad.StatusCode,
                    OperationCanceledException => 408,
                    _ => 400
                };
            }
            finally { journal.Event("sink-terminal", id.Correlation, observed,
                detail:context.Response.StatusCode.ToString()); }
        });
        return app;
    }
}
