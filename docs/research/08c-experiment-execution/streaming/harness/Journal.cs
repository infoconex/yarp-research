using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace StreamingLab;

// One file per boot/role, owned by that process. No payloads, arbitrary headers,
// credentials or exception messages. Aggregate evidence cap requires controller.
public sealed class Journal : IDisposable
{
    private readonly FileStream _file;
    private readonly long _limit;
    private readonly object _gate = new();
    private long _sequence;
    public string Boot { get; } = Guid.NewGuid().ToString("N");
    public string Role { get; }

    public Journal(string path, string role, long maximumBytes)
    {
        if (maximumBytes <= 0 || maximumBytes > 2147483648L)
            throw new ArgumentOutOfRangeException(nameof(maximumBytes));
        Role = role;
        _limit = maximumBytes;
        _file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
    }

    public void Event(string phase, string correlation = "", string attempt = "",
        long bytes = 0, string detail = "")
    {
        // Callers supply controlled synthetic labels, numeric counts, SHA-256 or exception types.
        if (phase.Length > 64 || correlation.Length > 96 || attempt.Length > 96 ||
            detail.Length > 256)
            throw new InvalidDataException("Evidence field bound exceeded");
        lock (_gate)
        {
            byte[] encoded = JsonSerializer.SerializeToUtf8Bytes(new
            {
                seq = ++_sequence, utc = DateTimeOffset.UtcNow,
                ticks = Stopwatch.GetTimestamp(), frequency = Stopwatch.Frequency,
                boot = Boot, role = Role, phase, correlation, attempt, bytes, detail
            });
            if (_file.Length + encoded.Length + 1 > _limit)
                throw new IOException("Role evidence cap exceeded");
            _file.Write(encoded);
            _file.WriteByte((byte)'\n');
            _file.Flush();
        }
    }

    public void Dispose() { lock (_gate) _file.Dispose(); }
}
