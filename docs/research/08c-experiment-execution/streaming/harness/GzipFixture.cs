using System.IO.Compression;
using System.Security.Cryptography;

namespace StreamingLab;

// Approved S03 decoded-size boundaries only. Compress incrementally into a
// bounded wire buffer (<=1 MiB); never materialize the decoded 150 MiB body.
public sealed record GzipRecipe(long DecodedBytes, string DecodedSha256, byte[] Wire, string WireSha256);

public static class GzipFixture
{
    public static async Task<GzipRecipe> CreateAsync(long decodedBytes, CancellationToken token)
    {
        if (decodedBytes < Bounds.BodyBytes - 1 || decodedBytes > Bounds.BodyBytes + 1)
            throw new InvalidDataException("Unapproved decoded boundary");
        var block = new byte[16384];
        Array.Fill(block, (byte)'p');
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var wire = new CappedWriteMemory(1048576);
        long done = 0;
        using (var gzip = new GZipStream(wire, CompressionLevel.Fastest, leaveOpen: true))
        {
            while (done < decodedBytes)
            {
                token.ThrowIfCancellationRequested();
                int count = (int)Math.Min(block.Length, decodedBytes - done);
                await gzip.WriteAsync(block.AsMemory(0, count), token);
                hash.AppendData(block, 0, count);
                done += count;
            }
        }
        byte[] bytes = wire.ToArray();
        if (bytes.Length == 0 || bytes.Length > 1048576)
            throw new InvalidDataException("Gzip wire cap violated");
        return new(done, Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant(),
            bytes, Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
    }

    // A MemoryStream is intentional ONLY for this <=1 MiB compressed wire fixture.
    // It is not part of the large streaming/no-spool comparator path.
    private sealed class CappedWriteMemory(int cap) : Stream
    {
        private readonly MemoryStream _inner = new();
        private void Check(int n)
        {
            if (n < 0 || _inner.Length + n > cap) throw new InvalidDataException("Gzip wire cap");
        }
        public byte[] ToArray() => _inner.ToArray();
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => _inner.Length;
        public override long Position { get => _inner.Position; set => throw new NotSupportedException(); }
        public override void Flush() => _inner.Flush();
        public override void Write(byte[] buffer, int offset, int count)
        { Check(count); _inner.Write(buffer, offset, count); }
        public override void Write(ReadOnlySpan<byte> buffer)
        { Check(buffer.Length); _inner.Write(buffer); }
        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
        { Check(buffer.Length); return _inner.WriteAsync(buffer, cancellationToken); }
        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        { Check(count); return _inner.WriteAsync(buffer, offset, count, cancellationToken); }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        protected override void Dispose(bool disposing) { if (disposing) _inner.Dispose(); base.Dispose(disposing); }
    }
}
