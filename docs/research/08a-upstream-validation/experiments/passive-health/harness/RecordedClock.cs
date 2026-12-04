// Test-only deterministic instrumentation. No changes to YARP product source.
#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Yarp.Research.PassiveHealth;

internal sealed class Trace
{
    private static readonly object _lock = new();
    private static int _sequence;
    private readonly string _path = Environment.GetEnvironmentVariable("PH_TRACE")
        ?? throw new InvalidOperationException("PH_TRACE is required for a scenario.");
    public readonly List<string> Failures = new();
    public void Event(string kind, object? detail = null)
    {
        lock (_lock)
        {
            File.AppendAllText(_path, JsonSerializer.Serialize(new
            {
                seq = ++_sequence, utc = DateTimeOffset.UtcNow, monotonic = Stopwatch.GetTimestamp(),
                monotonicFrequency = Stopwatch.Frequency, kind, detail
            }) + "\n");
        }
    }
    public void Check(string assertion, bool valid, object? observed = null, bool control = false)
    {
        Event("assertion", new { assertion, expected = true, observed = valid, detail = observed,
            status = valid ? "PASS" : control ? "INCONCLUSIVE" : "FAIL", control });
        if (!valid)
        {
            if (control) throw new InvalidOperationException("Control failed: " + assertion);
            Failures.Add(assertion);
        }
    }
}

internal sealed class RecordedClock : TimeProvider
{
    private readonly Trace _trace;
    private readonly object _lock = new();
    private long _ticks = TimeSpan.FromSeconds(100).Ticks;
    private readonly List<Registration> _timers = new();
    public RecordedClock(Trace trace) => _trace = trace;
    public double Now => TimeSpan.FromTicks(Interlocked.Read(ref _ticks)).TotalSeconds - 100;
    public override long TimestampFrequency => TimeSpan.TicksPerSecond * 7;
    public override long GetTimestamp() => Interlocked.Read(ref _ticks) * 7;
    public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddTicks(Interlocked.Read(ref _ticks));
    public void Advance(double seconds)
    {
        lock (_lock)
        {
            if (seconds < Now) throw new InvalidOperationException("Clock cannot reverse");
            Interlocked.Exchange(ref _ticks, TimeSpan.FromSeconds(100 + seconds).Ticks);
            Log("advance", null);
        }
    }
    private void Log(string kind, Registration? timer, string? delivery = null)
    {
        _trace.Event(kind, new { time = Now, ticks = GetTimestamp(), frequency = TimestampFrequency,
            timer = timer?.Id, due = timer?.Due, disposed = timer?.Disposed, delivery,
            conditionalRemoval = "unknown (no product instrumentation)" });
    }
    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        lock (_lock)
        {
            var timer = new Registration(this, _timers.Count, callback, state);
            _timers.Add(timer);
            Log("create", timer);
            timer.Change(dueTime, period);
            return timer;
        }
    }
    public int Count { get { lock (_lock) return _timers.Count; } }
    public int[] DueAt(double t)
    {
        lock (_lock) return _timers.Where(x => !x.Disposed && x.Due.HasValue && x.Due.Value <= t + .0000001).Select(x => x.Id).ToArray();
    }
    public int[] ArmedAt(double t)
    {
        lock (_lock) return _timers.Where(x => !x.Disposed && x.Due.HasValue && Math.Abs(x.Due.Value - t) < 0.000001).Select(x => x.Id).ToArray();
    }
    public bool IsDisposed(int id) { lock (_lock) return _timers[id].Disposed; }
    public Action Queue(int id)
    {
        Registration timer;
        lock (_lock)
        {
            timer = _timers[id];
            if (timer.Disposed || !timer.Due.HasValue || timer.Due.Value > Now + .0000001)
                throw new InvalidOperationException("Only a live due callback can be queued");
            Log("queued", timer);
            timer.Due = null;
        }
        return () =>
        {
            lock (_lock) Log("deliver", timer, "captured callback (may have been disposed)");
            // Both pinned implementations await already completed Tasks for these actions.
            // The callback returns after synchronous action and rearm; async actions are not modeled.
            timer.Callback(timer.State);
            lock (_lock) Log("delivery-return", timer);
        };
    }
    // Explicit adversarial seam: capture a callback before disposal, then deliver at its
    // recorded original due time. This simulates a previously queued delivery, not OS timing.
    public Action CaptureForDisposalSimulation(int id)
    {
        Registration timer; double due;
        lock (_lock)
        {
            timer = _timers[id];
            if (timer.Disposed || !timer.Due.HasValue) throw new InvalidOperationException("No armed callback to capture");
            due = timer.Due.Value; Log("capture-before-disposal", timer, "synthetic queued-callback seam");
        }
        return () =>
        {
            lock (_lock)
            {
                if (Now + .0000001 < due) throw new InvalidOperationException("Cannot deliver before original due");
                Log("deliver-retired", timer, "synthetic queued-callback seam");
            }
            timer.Callback(timer.State);
            lock (_lock) Log("delivery-return", timer);
        };
    }
    public void FireDue()
    {
        // Snapshot: never invent a callback for a disposed or missing registration.
        foreach (var id in DueAt(Now)) Queue(id)();
    }
    private sealed class Registration : ITimer
    {
        private readonly RecordedClock _owner;
        public int Id { get; }
        public TimerCallback Callback { get; }
        public object? State { get; }
        public double? Due { get; set; }
        public bool Disposed { get; private set; }
        public Registration(RecordedClock owner, int id, TimerCallback callback, object? state)
        { _owner = owner; Id = id; Callback = callback; State = state; }
        public bool Change(TimeSpan dueTime, TimeSpan period)
        {
            lock (_owner._lock)
            {
                if (Disposed) throw new ObjectDisposedException(nameof(Registration));
                if (period != Timeout.InfiniteTimeSpan) throw new InvalidOperationException("Expected one-shot timer");
                Due = dueTime == Timeout.InfiniteTimeSpan ? null : _owner.Now + dueTime.TotalSeconds;
                _owner.Log("change", this);
                return true;
            }
        }
        public void Dispose()
        {
            lock (_owner._lock)
            {
                Disposed = true;
                _owner.Log("dispose", this);
            }
        }
        public ValueTask DisposeAsync() { Dispose(); return default; }
    }
}
