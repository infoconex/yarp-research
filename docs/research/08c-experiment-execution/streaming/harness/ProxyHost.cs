using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Xml;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Forwarder;
using Yarp.ReverseProxy.Model;

namespace StreamingLab;

public sealed record ProxyOptions(string Mode, TransportProfile Transport,
    TimeSpan ActivityTimeout, TimeSpan? TotalTimeout, string? LockedFeature,
    string? LockedCorrelation = null, FaultHooks? Hooks = null, NegativeReplayPlan? NegativeReplay = null,
    IReadOnlyDictionary<string,int[]>? SplitOffsets = null,
    CancellationToken ShutdownToken = default);

public static class ProxyHost
{
    private const string AuthorityKey = "streaming-lab-authority";
    private const string IdentityKey = "streaming-lab-identity";

    // Source-authored candidate, not a launch command. No dynamic cluster or
    // destination reassignment, no body buffering, no custom replay/retry policy.
    public static WebApplication Create(ProxyOptions opt, Journal journal,
        X509Certificate2? leaf, X509Certificate2? root, RoleCounters? counters = null)
    {
        if (opt.Mode is not ("native" or "native-early" or "header" or "prefix" or "pre-cap" or "one-send" or "negative-replay"))
            throw new InvalidDataException("Unsupported or not-yet-implemented proxy mode");
        if (opt.Transport.Tls && root is null) throw new InvalidDataException("Synthetic trust root required");
        if (opt.ActivityTimeout <= TimeSpan.Zero ||
            (opt.TotalTimeout is TimeSpan total && total <= TimeSpan.Zero))
            throw new InvalidDataException("Invalid deadline");
        if (opt.LockedFeature is not null && opt.LockedFeature is not ("effective" or "unverified"))
            throw new InvalidDataException("Unknown synthetic lock feature");
        if (opt.LockedFeature is not null && string.IsNullOrEmpty(opt.LockedCorrelation))
            throw new InvalidDataException("Synthetic lock must target only main correlation");
        if ((opt.Mode == "negative-replay") != (opt.NegativeReplay is not null))
            throw new InvalidDataException("Explicit negative replay plan required only for negative comparator");
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [] });
        KestrelEvidence.Configure(builder.Logging,journal);
        // Native early-read characterization intentionally preserves Kestrel's
        // initial 30,000,000 B setting until late YARP LimitsMiddleware.
        builder.WebHost.ConfigureKestrel(k => opt.Transport.Configure(k, leaf, 30_000_000,journal));
        var routes = new[] { "A", "B" }.Select(target => new RouteConfig
        {
            RouteId = "route-" + target, ClusterId = "cluster-" + target,
            Match = new RouteMatch { Path = "/" + target.ToLowerInvariant() + "/ingress",
                Methods = new[] { "POST" } },
            MaxRequestBodySize = Bounds.BodyBytes
        }).ToArray();
        var clusters = new[] { "A", "B" }.Select(target => new ClusterConfig
        {
            ClusterId = "cluster-" + target,
            Destinations = new Dictionary<string, DestinationConfig>
            {
                [target] = new() { Address = opt.Transport.Address("sink-" + target.ToLowerInvariant()) }
            },
            HttpClient = new HttpClientConfig { DangerousAcceptAnyServerCertificate = false },
            HttpRequest = new ForwarderRequestConfig
            {
                Version = opt.Transport.Version, VersionPolicy = HttpVersionPolicy.RequestVersionExact,
                ActivityTimeout = opt.ActivityTimeout, AllowResponseBuffering = false
            }
        }).ToArray();
        builder.Services.AddReverseProxy().LoadFromMemory(routes, clusters);
        builder.Services.AddSingleton<IForwarderHttpClientFactory>(new LabForwarderFactory(root, journal, opt.Hooks, opt.NegativeReplay));
        var app = builder.Build();

        if (counters is not null)
            app.Use(async (HttpContext context, RequestDelegate next) =>
            {
                using var active = counters.Enter();
                await next(context);
            });
        // Explicitly before UseRouting; only one synthetic ingress path.
        app.Use(async (HttpContext context, RequestDelegate next) =>
        {
            if (context.Request.Path != "/ingress" || !HttpMethods.IsPost(context.Request.Method))
            { context.Response.StatusCode = 404; return; }
            SyntheticIdentity identity;
            try { identity = SyntheticIdentity.Read(context.Request); }
            catch (InvalidDataException)
            { context.Response.StatusCode = 400; return; }
            context.Items[IdentityKey] = identity;
            journal.Event("offered", identity.Correlation, identity.Attempt, detail: context.Request.Protocol);
            journal.Event("proxy-connection",identity.Correlation,identity.Attempt,
                detail:KestrelEvidence.SafeConnectionId(context.Connection.Id));
            if (identity.Role == "anonymous")
            {
                journal.Event("coarse-deny", identity.Correlation, identity.Attempt);
                context.Response.StatusCode = 403;
                journal.Event("proxy-terminal",identity.Correlation,identity.Attempt,detail:"403");
                return;
            }

            var previous = context.RequestAborted;
            using var totalDeadline=new CancellationTokenSource();
            using var deadline=CancellationTokenSource.CreateLinkedTokenSource(previous,totalDeadline.Token,opt.ShutdownToken);
            using var totalRegistration=totalDeadline.Token.Register(()=>
                journal.Event("proxy-total-expired",identity.Correlation,identity.Attempt));
            if(opt.TotalTimeout is TimeSpan timeout)
            {
                journal.Event("proxy-total-start",identity.Correlation,identity.Attempt);
                totalDeadline.CancelAfter(timeout);
            }
            context.RequestAborted = deadline.Token;
            var original = context.Request.Body;
            var originalResponse=context.Response.Body;
            using var responseTrace=new ObservedWriteBody(originalResponse,journal,identity.Correlation,identity.Attempt);
            context.Response.Body=responseTrace;
            var originalLimit = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
            try
            {
                if (opt.LockedFeature is not null && identity.Correlation == opt.LockedCorrelation)
                    context.Features.Set<IHttpMaxRequestBodySizeFeature>(new LockedLimit(
                        opt.LockedFeature == "effective" ? Bounds.BodyBytes : null));
                string authority = identity.Selector;
                // Native comparators have no classifier. Label equivalent predispatch
                // gate separately; watchdog termination is not candidate cancellation.
                if (opt.Mode is not ("prefix" or "pre-cap") && opt.Hooks is not null &&
                    opt.Hooks.Applies(identity.Correlation, identity.Attempt, GatePhase.Classifier))
                {
                    journal.Event("native-predispatch-gate", identity.Correlation, identity.Attempt);
                    await opt.Hooks.ReachAsync(identity.Correlation, identity.Attempt,
                        GatePhase.Classifier, 0, context.Abort, deadline.Token);
                }
                using var observedBody = new ObservedReadBody(original, journal, identity.Correlation,
                    identity.Attempt, opt.Mode is "prefix" or "pre-cap" ? opt.Hooks : null,
                    GatePhase.Classifier, context.Abort,
                    opt.SplitOffsets?.GetValueOrDefault(identity.Correlation), context.Request.ContentLength);
                context.Request.Body = observedBody;
                if (opt.Mode is "prefix" or "pre-cap" or "header")
                {
                    var rejected = Admission.TrySetPreReadCap(context);
                    if (rejected is int status)
                    {
                        journal.Event("pre-read-deny", identity.Correlation, identity.Attempt, detail: status.ToString());
                        context.Response.StatusCode = status; return;
                    }
                    journal.Event("effective-cap", identity.Correlation, identity.Attempt, Bounds.BodyBytes);
                    long observed=0;
                    var capped = new CappedBody(observedBody, Bounds.BodyBytes, n =>
                    {
                        observed=checked(observed+n);
                        if(observed>Bounds.BodyBytes)
                            journal.Event("cap-overrun-byte",identity.Correlation,identity.Attempt,observed);
                    });
                    context.Request.Body = capped;
                    if (opt.Mode is "prefix" or "pre-cap")
                    {
                        journal.Event("prefix-start", identity.Correlation, identity.Attempt);
                        try
                        {
                            var result = await Classification.ReadPrefixAsync(capped,
                                SyntheticIdentity.Contract(context.Request), deadline.Token);
                            authority = result.Target;
                            journal.Event("classified", identity.Correlation, identity.Attempt,
                                result.Capture.Count, authority);
                            context.Request.Body = result.Capture.Replay(capped);
                        }
                        finally
                        {
                            journal.Event("prefix-end", identity.Correlation, identity.Attempt,
                                capped.BytesObserved);
                        }
                    }
                }
                context.Items[AuthorityKey] = authority;
                context.Request.Path = "/" + authority.ToLowerInvariant() + "/ingress";
                await next(context);
            }
            catch (Exception ex) when (ex is InvalidDataException or JsonException or XmlException or
                LimitExceededException or BadHttpRequestException or TimeoutException or OperationCanceledException)
            {
                journal.Event("terminal-error", identity.Correlation, identity.Attempt, detail: ex.GetType().Name);
                if (context.Response.HasStarted)
                {
                    journal.Event("proxy-abort-after-headers",identity.Correlation,identity.Attempt);
                    context.Abort();
                }
                else context.Response.StatusCode = ex switch
                {
                    LimitExceededException => 413,
                    BadHttpRequestException bad => bad.StatusCode,
                    TimeoutException or OperationCanceledException => 408,
                    _ => 400
                };
            }
            finally
            {
                totalDeadline.CancelAfter(Timeout.InfiniteTimeSpan);
                totalRegistration.Dispose();
                var forwarderError=context.Features.Get<IForwarderErrorFeature>();
                if(forwarderError is not null)
                    journal.Event("forwarder-error",identity.Correlation,identity.Attempt,
                        detail:forwarderError.Error.ToString());
                responseTrace.Complete();
                context.Response.Body=originalResponse;
                context.Request.Body = original;
                context.RequestAborted = previous;
                context.Features.Set(originalLimit);
                journal.Event("proxy-terminal", identity.Correlation, identity.Attempt,
                    detail: context.Response.StatusCode.ToString());
            }
        });
        app.UseRouting();
        // Independently validate the actual configured route selected by routing,
        // not a forwarded header or an assumed cluster mutation.
        app.Use(async (HttpContext context, RequestDelegate next) =>
        {
            if (context.Items[IdentityKey] is not SyntheticIdentity identity ||
                context.Items[AuthorityKey] is not string target)
            { context.Response.StatusCode = 403; return; }
            var actual = context.GetEndpoint()?.Metadata.GetMetadata<RouteModel>()?.Config;
            if (actual is null || actual.RouteId != "route-" + target || actual.ClusterId != "cluster-" + target ||
                !Admission.Authorized(identity.Role, target))
            {
                journal.Event("final-deny", identity.Correlation, identity.Attempt, detail: target);
                context.Response.StatusCode = 403; return;
            }
            journal.Event("final-authorized", identity.Correlation, identity.Attempt, detail: actual.RouteId);
            await next(context);
        });
        app.MapReverseProxy(proxy =>
        {
            if (opt.Mode == "native-early")
            {
                proxy.Use(async (HttpContext context, RequestDelegate next) =>
                {
                    var identity = (SyntheticIdentity)context.Items[IdentityKey]!;
                    var before = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
                    journal.Event("native-limit-before-read", identity.Correlation, identity.Attempt,
                        before?.MaxRequestBodySize ?? -1, before?.IsReadOnly.ToString() ?? "missing");
                    byte[] one = new byte[1];
                    var source = context.Request.Body;
                    int n = await source.ReadAsync(one.AsMemory(), context.RequestAborted);
                    var after = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
                    journal.Event("native-limit-after-read", identity.Correlation, identity.Attempt,
                        after?.MaxRequestBodySize ?? -1, after?.IsReadOnly.ToString() ?? "missing");
                    using var replay = new ReplayBody(source, one.AsMemory(0, n));
                    context.Request.Body = replay;
                    try { await next(context); }
                    finally { context.Request.Body = source; }
                });
            }
            proxy.UseSessionAffinity();
            proxy.UseLoadBalancing();
            proxy.UsePassiveHealthChecks();
        });
        return app;
    }

    // Explicit synthetic feature state only; not evidence of a real Kestrel cap.
    private sealed class LockedLimit(long? cap) : IHttpMaxRequestBodySizeFeature
    {
        public bool IsReadOnly => true;
        public long? MaxRequestBodySize
        {
            get => cap;
            set => throw new InvalidOperationException("Synthetic feature is read-only");
        }
    }
}
