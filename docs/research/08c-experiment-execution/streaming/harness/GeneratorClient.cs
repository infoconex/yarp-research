using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;

namespace StreamingLab;

public sealed record RequestBody(long Length, Func<Stream, CancellationToken, Task> Write)
{
    public static RequestBody FromPlan(PayloadPlan plan, long rate, Journal journal,
        string correlation, string attempt) => new(plan.Length, async (stream, token) =>
    {
        var progress=new ProgressTrace(journal,"generator-upload-progress",correlation,attempt);
        bool first = true;
        var digest = await plan.WriteAsync(stream, rate, (bytes, _) =>
        {
            if (first)
            {
                first = false;
                journal.Event("generator-first-write", correlation, attempt, bytes);
            }
            progress.Observe(bytes);
            return ValueTask.CompletedTask;
        }, token);
        progress.Observe(digest.Bytes,final:true);
        journal.Event("generator-last-write", correlation, attempt, digest.Bytes, digest.Sha256);
    });

    public static RequestBody FromFixture(FixtureRecipe recipe,
        Func<int, CancellationToken, Task> afterSplit) => new(recipe.ByteCount,
            (stream, token) => FixtureRecipes.WriteAsync(recipe, stream, afterSplit, token));
}

public sealed record GeneratorRequest(string Correlation, string Attempt, string Role,
    string Selector, IReadOnlyDictionary<string, string> ContentHeaders,
    RequestBody Body, bool KnownLength, bool ExpectContinue, bool AdvertiseTrailers);

public sealed record GeneratorResult(string Correlation, string Attempt, int? Status,
    string? Protocol, BodyDigest? Response, string? Trailer, long ElapsedTicks, string? Error);

// Deliberately single serialization at generator. A second actual client attempt
// is never silently accepted. This alone cannot detect transport-level retries in
// YARP's outbound handler; sink attempt IDs and additional telemetry are required.
public sealed class SingleSendContent(RequestBody body, bool knownLength, Action repeated) : HttpContent
{
    private int _serializations;
    protected override bool TryComputeLength(out long length)
    {
        length = body.Length;
        return knownLength;
    }

    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        => SerializeToStreamAsync(stream, context, CancellationToken.None);

    protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context,
        CancellationToken cancellationToken)
    {
        if (Interlocked.Increment(ref _serializations) != 1)
        {
            repeated();
            throw new InvalidOperationException("Unexpected client body reserialization");
        }
        await body.Write(stream, cancellationToken);
    }
}

public sealed class GeneratorClient : IDisposable
{
    private readonly HttpClient _client;
    private readonly Journal _journal;
    private readonly TransportProfile _transport;
    private readonly FaultHooks? _hooks;
    private readonly RoleCounters? _counters;
    public GeneratorClient(TransportProfile transport, X509Certificate2? root, Journal journal,
        FaultHooks? hooks = null, RoleCounters? counters = null)
    {
        _transport = transport;
        _hooks = hooks;
        _counters = counters;
        _journal = journal;
        var handler = new SocketsHttpHandler
        {
            UseProxy = false, AllowAutoRedirect = false, UseCookies = false,
            AutomaticDecompression = DecompressionMethods.None, MaxConnectionsPerServer = 4,
            EnableMultipleHttp2Connections = false, MaxResponseHeadersLength = 8,
            ConnectTimeout = TimeSpan.FromSeconds(15)
        };
        if (transport.Tls) SyntheticTrust.Apply(handler,
            root ?? throw new InvalidDataException("Synthetic trust root required"));
        _client = new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan };
    }

    public async Task<GeneratorResult[]> BatchAsync(IReadOnlyList<GeneratorRequest> requests,
        bool direct, CancellationToken token)
    {
        if (requests.Count is < 1 or > 4 ||
            requests.Select(x => x.Attempt).Distinct(StringComparer.Ordinal).Count() != requests.Count)
            throw new InvalidDataException("Invalid batch or duplicate attempt");
        var start = new TaskCompletionSource<long>(TaskCreationOptions.RunContinuationsAsynchronously);
        var tasks = requests.Select(async request =>
        {
            using var queued = _counters?.Queue();
            long offeredAt = await start.Task.WaitAsync(token);
            queued?.Dispose();
            return await SendOnceAsync(request, direct, offeredAt, token);
        }).ToArray();
        start.SetResult(Stopwatch.GetTimestamp());
        return await Task.WhenAll(tasks);
    }

    private async Task<GeneratorResult> SendOnceAsync(GeneratorRequest spec, bool direct,
        long offeredAt, CancellationToken token)
    {
        using var active = _counters?.Enter();
        using var telemetry=HttpTelemetryTrace.Bind(spec.Correlation,spec.Attempt);
        long began = Stopwatch.GetTimestamp();
        _counters?.Lag(began-offeredAt);
        _journal.Event("generator-offered", spec.Correlation, spec.Attempt, spec.Body.Length,
            (began - offeredAt).ToString());
        using var requestCancellation = CancellationTokenSource.CreateLinkedTokenSource(token);
        token = requestCancellation.Token;
        int? status = null;
        string? protocol = null;
        try
        {
            if (spec.Role is not ("A" or "B" or "anonymous") || spec.Selector is not ("A" or "B"))
                throw new InvalidDataException("Invalid synthetic request plan");
            string role = direct ? "sink-" + spec.Selector.ToLowerInvariant() : "proxy";
            string path = direct ? spec.Selector.ToLowerInvariant() + "/ingress" : "ingress";
            using var request = new HttpRequestMessage(HttpMethod.Post, _transport.Address(role) + path)
            {
                Version = _transport.Version, VersionPolicy = HttpVersionPolicy.RequestVersionExact
            };
            request.Headers.Add("X-Lab-Role", spec.Role);
            request.Headers.Add("X-Lab-Target", spec.Selector);
            request.Headers.Add("X-Lab-Correlation", spec.Correlation);
            request.Headers.Add("X-Lab-Attempt", spec.Attempt);
            request.Headers.ExpectContinue = spec.ExpectContinue;
            if (spec.AdvertiseTrailers) request.Headers.TE.Add(new TransferCodingWithQualityHeaderValue("trailers"));
            if (!spec.KnownLength && _transport.Version == HttpVersion.Version11)
                request.Headers.TransferEncodingChunked = true;
            using var content = new SingleSendContent(spec.Body, spec.KnownLength,
                () => _journal.Event("generator-repeat", spec.Correlation, spec.Attempt));
            request.Content = content;
            foreach (var header in spec.ContentHeaders)
            {
                if (header.Key is not ("Content-Type" or "SOAPAction" or "Content-Encoding"))
                    throw new InvalidDataException("Unapproved synthetic content header");
                if (header.Key == "SOAPAction")
                    request.Headers.Add(header.Key, header.Value);
                else if (!content.Headers.TryAddWithoutValidation(header.Key, header.Value))
                    throw new InvalidDataException("Invalid content header");
            }
            using var response = await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token);
            status = (int)response.StatusCode;
            protocol = response.Version.ToString();
            _journal.Event("generator-headers", spec.Correlation, spec.Attempt, status.Value, protocol);
            using var stream = await response.Content.ReadAsStreamAsync(token);
            var progress=new ProgressTrace(_journal,"generator-download-progress",spec.Correlation,spec.Attempt);
            bool first = true;
            using var hashing = new HashingBody(stream, Bounds.BodyBytes, (n, count) =>
            {
                if (first && n > 0)
                {
                    first = false;
                    _journal.Event("generator-first-response", spec.Correlation, spec.Attempt, count);
                }
                if(n>0)progress.Observe(count);
            });
            byte[] buffer = new byte[16384];
            bool gated = false;
            int received;
            while ((received = await hashing.ReadAsync(buffer.AsMemory(), token)) != 0)
            {
                if (!gated && _hooks is not null)
                {
                    gated = true;
                    await _hooks.ReachAsync(spec.Correlation, spec.Attempt, GatePhase.ClientRead,
                        received, requestCancellation.Cancel, token);
                }
            }
            var digest = hashing.CompletedDigest;
            progress.Observe(digest.Bytes,final:true);
            string? trailer = null;
            if (response.TrailingHeaders.TryGetValues("X-Lab-Trailer", out var trailers))
            {
                var values = trailers.Take(2).ToArray();
                trailer = values.Length == 1 && values[0] == "synthetic" ? "synthetic" : "invalid";
            }
            _journal.Event("generator-terminal", spec.Correlation, spec.Attempt, digest.Bytes, digest.Sha256);
            return new(spec.Correlation, spec.Attempt, status, protocol, digest, trailer,
                Stopwatch.GetTimestamp() - began, null);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or OperationCanceledException)
        {
            _journal.Event("generator-error", spec.Correlation, spec.Attempt, detail: ex.GetType().Name);
            return new(spec.Correlation, spec.Attempt, status, protocol, null, null,
                Stopwatch.GetTimestamp() - began, ex.GetType().Name);
        }
    }

    public void Dispose() => _client.Dispose();
}
