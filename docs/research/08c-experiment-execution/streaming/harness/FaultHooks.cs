namespace StreamingLab;

public sealed record PlannedGate(string Correlation, string Attempt, GatePhase Phase);

// Only exact preregistered request/phase pairs are eligible. No arbitrary
// inbound headers select faults. Collector decisions must match actual boot.
public sealed class FaultHooks(FaultGate gate, IReadOnlyList<PlannedGate> planned, Journal journal)
{
    public bool HasConnectGate => planned.Any(p => p.Phase == GatePhase.Connect);
    public bool Applies(string correlation, string attempt, GatePhase phase) =>
        planned.Any(p => p.Correlation == correlation && p.Attempt == attempt && p.Phase == phase);

    public async ValueTask ReachAsync(string correlation, string attempt, GatePhase phase,
        long bytes, Action? abort, CancellationToken token)
    {
        if (!Applies(correlation, attempt, phase)) return;
        var decision = await gate.ArriveAsync(correlation, attempt, phase, bytes,
            TimeSpan.FromSeconds(120), token);
        switch (decision)
        {
            case GateDecision.Release: return;
            case GateDecision.Abort:
                if (abort is null)
                    throw new IOException("Synthetic outbound connect abort");
                journal.Event("fault-abort", correlation, attempt, bytes, phase.ToString());
                abort();
                throw new OperationCanceledException("Synthetic fault abort", token);
            case GateDecision.Shutdown:
                // Do not turn a gate decision into a fake process retirement.
                // Actual controller Stop/Wait/inspect/boot replacement is required.
                throw new InvalidOperationException("Controller must retire actual role");
            default: throw new InvalidDataException("Unknown gate decision");
        }
    }
}

public sealed class ObservedReadBody(Stream inner, Journal journal, string correlation,
    string attempt, FaultHooks? hooks, GatePhase phase, Action abort,
    IReadOnlyList<int>? splitOffsets = null, long? declaredLength = null) : ReadOnlyBody(inner)
{
    private bool _first = true, _eof;
    private long _count;
    private readonly ProgressTrace _progress=new(journal,"proxy-inbound-progress",correlation,attempt);
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default)
    {
        if (_eof || buffer.IsEmpty) return 0;
        if (_first)
        {
            _first = false;
            if (hooks is not null) await hooks.ReachAsync(correlation, attempt, phase, 0, abort, token);
            journal.Event("inbound-first-read-call", correlation, attempt);
        }
        int n = await Inner.ReadAsync(buffer, token);
        if (n == 0)
        {
            _eof = true;
            journal.Event("inbound-eof", correlation, attempt, _count);
            _progress.Observe(_count,final:true);
        }
        else
        {
            if (_count == 0) journal.Event("first-inbound-read", correlation, attempt, n);
            long before = _count;
            _count = checked(_count+n);
            _progress.Observe(_count);
            if (declaredLength is long length && _count==length)
                journal.Event("inbound-last-declared-byte",correlation,attempt,_count);
            if (splitOffsets is not null)
                foreach (int boundary in splitOffsets)
                    if (before < boundary && _count >= boundary)
                        journal.Event(_count == boundary ? "receiver-split-exact" : "receiver-split-crossed",
                            correlation, attempt, _count, boundary.ToString());
        }
        return n;
    }
}

public sealed class AfterReadGateBody(Stream inner, FaultHooks? hooks, string correlation,
    string attempt, Action abort) : ReadOnlyBody(inner)
{
    private bool _gateReached;
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default)
    {
        int n = await Inner.ReadAsync(buffer, token);
        if (n > 0 && !_gateReached)
        {
            _gateReached = true;
            if (hooks is not null)
                await hooks.ReachAsync(correlation, attempt, GatePhase.MidUpload, n, abort, token);
        }
        return n;
    }
}
