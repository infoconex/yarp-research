using System.Diagnostics;

namespace StreamingLab;

public sealed record TrialReservation(string Id, int Requests, long TrafficBytes, int Streams);

// Reserve the accepted full offered-byte bound, even on partial/rejected sends.
// Controller integration must enforce per-row allocations and actual per-leg byte
// and metadata accounting; this class intentionally does not authorize execution.
public sealed class BudgetLedger
{
    private readonly object _gate = new();
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly TimeSpan _duration;
    private readonly int _maximumRequests;
    private readonly long _maximumBytes;
    private readonly HashSet<string> _seen = new(StringComparer.Ordinal);
    public int ReservedRequests { get; private set; }
    public long ReservedBytes { get; private set; }

    public BudgetLedger(TimeSpan duration, int maximumRequests, long maximumBytes)
    {
        if (duration <= TimeSpan.Zero || duration > TimeSpan.FromMinutes(630) ||
            maximumRequests is < 1 or > 9000 ||
            maximumBytes is < 1 or > 279172874240L)
            throw new ArgumentOutOfRangeException("Budget exceeds accepted package ceilings");
        _duration = duration;
        _maximumRequests = maximumRequests;
        _maximumBytes = maximumBytes;
    }

    public void CheckDeadline()
    {
        if (_clock.Elapsed >= _duration) throw new TimeoutException("Phase budget exhausted");
    }

    public TimeSpan Remaining => _duration - _clock.Elapsed;

    public void Reserve(TrialReservation trial)
    {
        lock (_gate)
        {
            CheckDeadline();
            if (string.IsNullOrWhiteSpace(trial.Id) || trial.Requests < 1 ||
                trial.TrafficBytes < 1 || trial.Streams is < 1 or > 4 || _seen.Contains(trial.Id))
                throw new InvalidDataException("Invalid or repeated reservation");
            int nextRequests = checked(ReservedRequests + trial.Requests);
            long nextBytes = checked(ReservedBytes + trial.TrafficBytes);
            if (nextRequests > _maximumRequests || nextBytes > _maximumBytes)
                throw new InvalidOperationException("Accepted phase budget exceeded");
            _seen.Add(trial.Id);
            ReservedRequests = nextRequests;
            ReservedBytes = nextBytes;
        }
    }

    public static BudgetLedger Qualification() =>
        new(TimeSpan.FromMinutes(15), 256, 17179869184L);
}
