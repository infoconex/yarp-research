using System.Diagnostics;
using System.Security.Cryptography;

namespace StreamingLab;

// Deliberately library-only: no runnable experiment entry point during incomplete implementation.
public static class Bounds
{
    public const int PrefixBytes = 65536;
    public const int TokenBytes = 4096;
    public const int Depth = 32;
    public const long BodyBytes = 150L * 1024 * 1024;
    public static readonly TimeSpan PrefixTimeout = TimeSpan.FromSeconds(2);
    public static readonly TimeSpan IdleTimeout = TimeSpan.FromSeconds(3);
}

// Ownership stays with the HTTP server. Wrappers never seek or close the underlying body.
public abstract class ReadOnlyBody(Stream inner) : Stream
{
    protected Stream Inner { get; } = inner;
    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override void Flush() => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException("Async only");
    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken token)
        => ReadAsync(buffer.AsMemory(offset, count), token).AsTask();
    public abstract override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default);
}

public sealed class LimitExceededException() : IOException("Request exceeds effective byte cap") { }

// Counts original bytes exactly once. At the cap, a single-byte EOF probe distinguishes
// exactly-at-limit from overrun. The extra byte is never delivered downstream.
public sealed class CappedBody(Stream inner, long limit, Action<int> onRead) : ReadOnlyBody(inner)
{
    private readonly byte[] _probe = new byte[1];
    private bool _ended;
    private bool _failed;
    public long BytesDelivered { get; private set; }
    public long BytesObserved { get; private set; }
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        if (_failed) throw new LimitExceededException();
        if (_ended || buffer.IsEmpty) return 0;
        if (limit < 0) throw new ArgumentOutOfRangeException(nameof(limit));
        long left = limit - BytesDelivered;
        int n = left == 0
            ? await Inner.ReadAsync(_probe.AsMemory(), token)
            : await Inner.ReadAsync(buffer[..(int)Math.Min(left, buffer.Length)], token);
        BytesObserved += n;
        onRead(n);
        if (n == 0) { _ended = true; return 0; }
        if (left == 0) { _failed = true; throw new LimitExceededException(); }
        BytesDelivered += n;
        return n;
    }
}

public sealed record PrefixCapture(byte[] Buffer, int Count, bool EndOfBody, TimeSpan Elapsed)
{
    public ReadOnlyMemory<byte> Bytes => Buffer.AsMemory(0, Count);
    // A caller must not mutate Buffer or instantiate more than one replay.
    public Stream Replay(Stream original) => new ReplayBody(original, Bytes);
}

public static class PrefixReader
{
    // Read up to the cap, not an unbounded ReadToEnd. A complete small body observes EOF;
    // exactly 64 KiB is not proof of EOF and must be treated as a partial document.
    public static async Task<PrefixCapture> CaptureAsync(Stream body, CancellationToken aborted)
    {
        var watch = Stopwatch.StartNew();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(aborted);
        timeout.CancelAfter(Bounds.PrefixTimeout);
        byte[] buffer = new byte[Bounds.PrefixBytes];
        int count = 0;
        bool eof = false;
        while (count < buffer.Length)
        {
            int n = await body.ReadAsync(buffer.AsMemory(count), timeout.Token);
            if (n == 0) { eof = true; break; }
            count += n;
        }
        timeout.Token.ThrowIfCancellationRequested();
        if (watch.Elapsed > Bounds.PrefixTimeout) throw new TimeoutException("Prefix deadline exceeded");
        return new(buffer, count, eof, watch.Elapsed);
    }
}

public sealed class ReplayBody(Stream inner, ReadOnlyMemory<byte> prefix) : ReadOnlyBody(inner)
{
    private int _offset;
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        if (buffer.IsEmpty) return 0;
        int n = Math.Min(buffer.Length, prefix.Length - _offset);
        if (n == 0) return await Inner.ReadAsync(buffer, token);
        prefix.Slice(_offset, n).CopyTo(buffer);
        _offset += n;
        return n;
    }
}

public sealed record BodyDigest(long Bytes, string Sha256);

// Never commits or asserts fidelity: caller compares to an independently computed oracle
// and full-document validation before ledger commit.
public static class StreamDigest
{
    public static async Task<BodyDigest> ConsumeAsync(Stream stream, long cap, CancellationToken token)
    {
        if (cap < 0) throw new ArgumentOutOfRangeException(nameof(cap));
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[16384];
        long count = 0;
        while (true)
        {
            int n = await stream.ReadAsync(buffer.AsMemory(), token);
            if (n == 0) break;
            count = checked(count + n);
            if (count > cap) throw new LimitExceededException();
            hash.AppendData(buffer, 0, n);
        }
        return new(count, Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant());
    }
}
