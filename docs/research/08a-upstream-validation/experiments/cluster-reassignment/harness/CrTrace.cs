// Test-only shared evidence instrumentation. No product changes.
#nullable enable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Yarp.Research.ClusterReassignment;

internal sealed class CrTrace
{
    private static readonly object Sync = new();
    private static int _sequence;
    private readonly Dictionary<object, int> _tokens = new(ReferenceEqualityComparer.Instance);
    private readonly string _path = Environment.GetEnvironmentVariable("CR_TRACE")
        ?? throw new InvalidOperationException("CR_TRACE required");
    public readonly List<string> Failures = new();
    // Fail closed: only the explicit approved runner child environment enables perturbations.
    internal static bool ControlOnly => Environment.GetEnvironmentVariable("CR_SCENARIO_MODE") != "scientific";
    internal static IEnumerable<string> Modes(params string[] modes) => modes.Where(m => !ControlOnly || m != "C");
    private static int _requests;
    internal static int ReserveRequest(string mode)
    {
        if (ControlOnly && mode == "C") throw new InvalidOperationException("Cluster-only perturbation disabled");
        int cap = int.Parse(Environment.GetEnvironmentVariable("CR_REQUEST_LIMIT") ?? "0", System.Globalization.CultureInfo.InvariantCulture);
        int n = System.Threading.Interlocked.Increment(ref _requests);
        if (n > cap) throw new InvalidOperationException("Remaining request limit exceeded");
        return n;
    }
    public int Id(object? value)
    {
        if (value is null) return 0;
        lock (Sync)
        {
            if (!_tokens.TryGetValue(value, out int id)) _tokens.Add(value, id = _tokens.Count + 1);
            return id;
        }
    }
    public void Event(string kind, object? detail = null)
    {
        lock (Sync)
        {
            File.AppendAllText(_path, JsonSerializer.Serialize(new
            {
                seq = ++_sequence, utc = DateTimeOffset.UtcNow,
                monotonic = Stopwatch.GetTimestamp(), monotonicFrequency = Stopwatch.Frequency, kind, detail
            }) + "\n");
        }
    }
    public void Check(string name, bool ok, object? observed = null, bool control = false)
    {
        Event("assertion", new { assertion = name, expected = true, observed = ok, detail = observed,
            status = ok ? "PASS" : control ? "INCONCLUSIVE" : "FAIL", control });
        if (!ok)
        {
            if (control) throw new InvalidOperationException("Invalid control: " + name);
            Failures.Add(name);
        }
    }
    public void Complete() => Event("scenario-completed", new { failures = Failures.ToArray() });
}

internal sealed class CrTelemetry : IDisposable
{
    internal sealed record InvokeRecord(string Cluster, string Route, string Destination);
    internal sealed record ActivityRecord(string? Cluster, string? Route, string? Destination, string Status, string? Correlation);
    internal readonly ConcurrentQueue<InvokeRecord> Invokes = new();
    internal readonly ConcurrentQueue<ActivityRecord> Activities = new();
    private readonly ActivityListener _listener;
    private readonly NativeEvents _events;
    public CrTelemetry(CrTrace trace)
    {
        _listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == "Yarp.ReverseProxy",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            SampleUsingParentId = (ref ActivityCreationOptions<string> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = activity =>
            {
                if (activity.OperationName != "proxy.forwarder") return;
                var row = new ActivityRecord(activity.GetTagItem("proxy.cluster_id")?.ToString(),
                    activity.GetTagItem("proxy.route_id")?.ToString(), activity.GetTagItem("proxy.destination_id")?.ToString(),
                    activity.Status.ToString(), activity.GetTagItem("lab.request")?.ToString());
                Activities.Enqueue(row); trace.Event("activity", row);
            }
        };
        ActivitySource.AddActivityListener(_listener);
        _events = new NativeEvents(this, trace);
    }
    private sealed class NativeEvents : EventListener
    {
        private CrTelemetry? _owner;
        private CrTrace? _trace;
        public NativeEvents(CrTelemetry owner, CrTrace trace)
        {
            _owner = owner; _trace = trace;
            foreach (var source in EventSource.GetSources()) OnEventSourceCreated(source);
        }
        protected override void OnEventSourceCreated(EventSource eventSource)
        {
            if (eventSource.Name == "Yarp.ReverseProxy") EnableEvents(eventSource, EventLevel.Informational);
        }
        protected override void OnEventWritten(EventWrittenEventArgs data)
        {
            if (_owner is null || _trace is null || data.EventName != "ForwarderInvoke" ||
                data.Payload is not { Count: 3 } payload) return;
            var record = new InvokeRecord(payload[0]?.ToString() ?? "", payload[1]?.ToString() ?? "", payload[2]?.ToString() ?? "");
            _owner.Invokes.Enqueue(record); _trace.Event("ForwarderInvoke", record);
        }
    }
    public void Dispose() { _events.Dispose(); _listener.Dispose(); }
}

internal sealed class CrLogger<T> : ILogger<T>
{
    private readonly CrTrace _trace;
    internal readonly ConcurrentQueue<string> Clusters = new();
    internal CrLogger(CrTrace trace) => _trace = trace;
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel level) => true;
    public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error, Func<TState, Exception?, string> formatter)
    {
        var values = state is IEnumerable<KeyValuePair<string, object?>> structured
            ? structured.ToDictionary(x => x.Key, x => x.Value?.ToString()) : new Dictionary<string,string?>();
        if (values.TryGetValue("clusterId", out string? cluster) && cluster is not null) Clusters.Enqueue(cluster);
        _trace.Event("product-log", new { category = typeof(T).FullName, eventId = id.Id, eventName = id.Name,
            level = level.ToString(), message = formatter(state, error), fields = values });
    }
}
