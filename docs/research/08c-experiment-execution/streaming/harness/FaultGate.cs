using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace StreamingLab;

public enum GatePhase
{
    Classifier, Connect, Headers, MidUpload, MidResponse, ClientRead,
    BeforeBody, PostCommit, FixtureSplit1, FixtureSplit2
}
public enum GateDecision { Release, Abort, Shutdown }

// A per-run, per-correlation barrier. Arrival is recorded before waiting. Only the
// collector may publish a decision file via its writable control mount; data roles
// see that volume read-only. The controller must independently observe the arrival
// and correct boot ID before deciding. A watchdog timeout is an infrastructure
// failure, never a successful candidate timeout.
public sealed record GateSignal(string Run, string Correlation, string Boot,
    string Phase, string Decision);

public sealed class FaultGate
{
    private readonly string _run;
    private readonly string _control;
    private readonly Journal _journal;
    private readonly HashSet<string> _arrived = new(StringComparer.Ordinal);
    private readonly object _sync = new();

    public FaultGate(string run, string control, Journal journal)
    {
        CheckLabel(run);
        _run = run;
        _control = Path.GetFullPath(control);
        _journal = journal;
    }

    private static void CheckLabel(string s)
    {
        if (!Regex.IsMatch(s, @"\A[A-Za-z0-9._-]{1,80}\z") || s is "." or "..")
            throw new InvalidDataException("Invalid gate identity");
    }

    private string Key(string correlation, GatePhase phase)
    {
        CheckLabel(correlation);
        return correlation + "." + _journal.Boot + "." + phase;
    }

    public async Task<GateDecision> ArriveAsync(string correlation, string attempt,
        GatePhase phase, long bytes, TimeSpan watchdog, CancellationToken token)
    {
        if (watchdog <= TimeSpan.Zero || watchdog > TimeSpan.FromSeconds(120))
            throw new ArgumentOutOfRangeException(nameof(watchdog));
        string key = Key(correlation, phase);
        lock (_sync)
            if (!_arrived.Add(key)) throw new InvalidDataException("Repeated phase arrival");
        var path = Path.Combine(_control, _run, key + ".decision.json");
        if (File.Exists(path)) throw new InvalidDataException("Stale prepublished gate signal");
        _journal.Event("gate-arrival", correlation, attempt, bytes, phase.ToString());
        var clock = Stopwatch.StartNew();
        try
        {
            while (true)
            {
                token.ThrowIfCancellationRequested();
                if (clock.Elapsed >= watchdog)
                {
                    _journal.Event("gate-watchdog", correlation, attempt, bytes, phase.ToString());
                    throw new TimeoutException("Controller gate watchdog expired");
                }
                if (File.Exists(path))
                {
                    var info = new FileInfo(path);
                    if (info.Length is < 2 or > 1024 || info.LinkTarget is not null)
                        throw new InvalidDataException("Invalid gate signal file");
                    using var file = File.OpenRead(path);
                    var signal = await JsonSerializer.DeserializeAsync<GateSignal>(file, cancellationToken: token)
                        ?? throw new InvalidDataException("Missing gate signal");
                    if (signal.Run != _run || signal.Correlation != correlation ||
                        signal.Boot != _journal.Boot || signal.Phase != phase.ToString() ||
                        !Enum.TryParse<GateDecision>(signal.Decision, false, out var decision) ||
                        !Enum.IsDefined(decision) || signal.Decision != decision.ToString())
                        throw new InvalidDataException("Unmatched gate decision");
                    _journal.Event("gate-decision", correlation, attempt, bytes, phase + ":" + decision);
                    return decision;
                }
                await Task.Delay(10, token);
            }
        }
        catch (OperationCanceledException)
        {
            _journal.Event("gate-canceled", correlation, attempt, bytes, phase.ToString());
            throw;
        }
    }
}

public static class GatePublisher
{
    // Invoke only after collector sees and validates actual arrival, and with
    // its own bounded decision schedule. This function does not read arrival evidence.
    public static void Publish(string directory, GateSignal signal)
    {
        foreach (string s in new[] { signal.Run, signal.Correlation, signal.Boot, signal.Phase, signal.Decision })
            if (!Regex.IsMatch(s, @"\A[A-Za-z0-9._-]{1,80}\z") || s is "." or "..")
                throw new InvalidDataException("Invalid gate signal");
        if (!Enum.TryParse<GatePhase>(signal.Phase, false, out var phase) ||
            signal.Phase != phase.ToString() ||
            !Enum.TryParse<GateDecision>(signal.Decision, false, out var decision) ||
            signal.Decision != decision.ToString())
            throw new InvalidDataException("Invalid gate phase/decision");
        string folder = Path.Combine(directory, signal.Run);
        if (!Directory.Exists(folder)) throw new InvalidDataException("No active run control directory");
        string path = Path.Combine(folder, signal.Correlation + "." + signal.Boot + "." + signal.Phase + ".decision.json");
        string tmp = path + ".partial";
        using (var output = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            JsonSerializer.Serialize(output, signal);
            output.Flush(true);
        }
        File.Move(tmp, path, overwrite: false);
    }
}
