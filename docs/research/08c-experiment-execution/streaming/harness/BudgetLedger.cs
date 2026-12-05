namespace StreamingLab;

public sealed record TrialReservation(string Id, int Requests, long TrafficBytes, int Streams);

// Reserve the accepted full offered-byte bound, even on partial/rejected sends.
// Controller integration must enforce per-row allocations and actual per-leg byte
// and metadata accounting; this class intentionally does not authorize execution.
public sealed class BudgetLedger
{
    private readonly object _gate = new();
    private readonly int _maximumRequests;
    private readonly long _maximumBytes;
    private readonly HashSet<string> _seen = new(StringComparer.Ordinal);
    public int ReservedRequests { get; private set; }
    public long ReservedBytes { get; private set; }

    public BudgetLedger(int maximumRequests, long maximumBytes)
    {
        if (maximumRequests is < 1 or > 9000 ||
            maximumBytes is < 1 or > 279172874240L)
            throw new ArgumentOutOfRangeException("Budget exceeds accepted package ceilings");
        _maximumRequests = maximumRequests;
        _maximumBytes = maximumBytes;
    }

    public void Reserve(TrialReservation trial)
    {
        lock (_gate)
        {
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
        new(256, 17179869184L);
}
