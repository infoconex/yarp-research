using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace StreamingLab;

public sealed record PayloadSegment(byte[] Bytes, long Repeat);

// Constant-size generation: one bounded block per segment, not one object per block.
// No temporary file, whole-body MemoryStream, or full-document string for large data.
public sealed class PayloadPlan
{
    private readonly PayloadSegment[] _segments;
    public long Length { get; }

    private PayloadPlan(IEnumerable<PayloadSegment> segments, long expected)
    {
        _segments = segments.Where(s => s.Repeat > 0).ToArray();
        Length = _segments.Aggregate(0L, (n, s) =>
            checked(n + checked(s.Bytes.LongLength * s.Repeat)));
        if (Length != expected || expected is < 1 or > Bounds.BodyBytes + 1)
            throw new InvalidDataException("Payload plan size outside exact contract");
        if (_segments.Any(s => s.Bytes.Length is < 1 or > 4096))
            throw new InvalidDataException("Unbounded payload segment");
    }

    public static PayloadPlan Create(string format, string target, long bytes,
        bool response = false, bool fault = false)
    {
        if (target is not ("A" or "B")) throw new ArgumentException("Invalid target");
        if (fault && !response) throw new ArgumentException("Fault is a response");
        string start, block, end;
        if (format == "json")
        {
            start = fault ? "{\"error\":\"synthetic\",\"payload\":[" :
                response ? "{\"result\":\"ok\",\"payload\":[" :
                "{\"target\":\"" + target + "\",\"payload\":[";
            // Trailing zero avoids trailing-comma grammar ambiguity.
            block = "\"" + new string('p', 2045) + "\",";
            end = "0]}";
        }
        else
        {
            string ns = format switch
            {
                "soap11" => "http://schemas.xmlsoap.org/soap/envelope/",
                "soap12" => "http://www.w3.org/2003/05/soap-envelope",
                _ => throw new ArgumentException("Unsupported payload format")
            };
            string envelope = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><s:Envelope xmlns:s=\"" +
                ns + "\"><s:Body>";
            string close = "</s:Body></s:Envelope>";
            if (fault && format == "soap11")
            {
                start = envelope + "<s:Fault><faultcode>s:Server</faultcode><faultstring>synthetic</faultstring><detail><l:Data xmlns:l=\"urn:lab:request\">";
                end = "</l:Data></detail></s:Fault>" + close;
            }
            else if (fault)
            {
                start = envelope + "<s:Fault><s:Code><s:Value>s:Receiver</s:Value></s:Code><s:Reason><s:Text xml:lang=\"en\">synthetic</s:Text></s:Reason><s:Detail><l:Data xmlns:l=\"urn:lab:request\">";
                end = "</l:Data></s:Detail></s:Fault>" + close;
            }
            else if (response)
            {
                start = envelope + "<l:Response xmlns:l=\"urn:lab:request\">";
                end = "</l:Response>" + close;
            }
            else
            {
                start = envelope + "<l:Request xmlns:l=\"urn:lab:request\"><m:Invoke xmlns:m=\"urn:lab:" +
                    target + "\"/>";
                end = "</l:Request>" + close;
            }
            block = "<l:Chunk>" + new string('p', 2029) + "</l:Chunk>";
        }
        byte[] prefix = Encoding.UTF8.GetBytes(start);
        byte[] repeated = Encoding.UTF8.GetBytes(block);
        byte[] suffix = Encoding.UTF8.GetBytes(end);
        long spare = bytes - prefix.Length - suffix.Length;
        if (spare < 0) throw new InvalidDataException("Payload too small for synthetic grammar");
        long count = spare / repeated.Length;
        int pad = (int)(spare % repeated.Length);
        var segments = new List<PayloadSegment> { new(prefix, 1), new(repeated, count) };
        if (pad > 0) segments.Add(new(Encoding.UTF8.GetBytes(new string(' ', pad)), 1));
        segments.Add(new(suffix, 1));
        return new PayloadPlan(segments, bytes);
    }

    // Independent expected byte sequence calculation, with no network traffic.
    public BodyDigest ExpectedDigest()
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var s in _segments)
            for (long i = 0; i < s.Repeat; i++) hash.AppendData(s.Bytes);
        return new(Length, Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant());
    }

    public async Task<BodyDigest> WriteAsync(Stream stream, long bytesPerSecond,
        Func<long, CancellationToken, ValueTask> progress, CancellationToken token)
    {
        if (bytesPerSecond < 0) throw new ArgumentOutOfRangeException(nameof(bytesPerSecond));
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var clock = Stopwatch.StartNew();
        // Coalesce bounded segments to avoid millions of tiny socket writes.
        var buffer = new byte[16384];
        int used = 0;
        long written = 0;
        async ValueTask FlushAsync()
        {
            if (used == 0) return;
            token.ThrowIfCancellationRequested();
            if (bytesPerSecond > 0)
            {
                var due = TimeSpan.FromSeconds((written + used) / (double)bytesPerSecond);
                var delay = due - clock.Elapsed;
                if (delay > TimeSpan.Zero) await Task.Delay(delay, token);
            }
            await stream.WriteAsync(buffer.AsMemory(0, used), token);
            await stream.FlushAsync(token);
            hash.AppendData(buffer, 0, used);
            written += used;
            used = 0;
            await progress(written, token);
        }
        foreach (var s in _segments)
        {
            for (long rep = 0; rep < s.Repeat; rep++)
            {
                if (s.Bytes.Length > buffer.Length - used) await FlushAsync();
                s.Bytes.AsSpan().CopyTo(buffer.AsSpan(used));
                used += s.Bytes.Length;
            }
        }
        await FlushAsync();
        if (written != Length) throw new InvalidDataException("Payload generation count mismatch");
        return new(written, Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant());
    }
}
