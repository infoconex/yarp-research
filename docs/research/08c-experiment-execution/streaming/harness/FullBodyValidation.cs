using System.Security.Cryptography;

namespace StreamingLab;

public sealed class HashingBody(Stream inner, long limit, Action<int, long> progress) : ReadOnlyBody(inner)
{
    private readonly IncrementalHash _hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
    private bool _eof;
    private BodyDigest? _digest;
    public long Count { get; private set; }

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default)
    {
        if (_eof || buffer.IsEmpty) return 0;
        int n = await Inner.ReadAsync(buffer, token);
        if (n == 0)
        {
            _eof = true;
            _digest = new(Count, Convert.ToHexString(_hash.GetHashAndReset()).ToLowerInvariant());
            progress(0, Count);
            return 0;
        }
        Count = checked(Count + n);
        if (Count > limit) throw new LimitExceededException();
        _hash.AppendData(buffer.Span[..n]);
        progress(n, Count);
        return n;
    }

    public BodyDigest CompletedDigest => _digest ??
        throw new InvalidDataException("Body has not been validated to EOF");

    protected override void Dispose(bool disposing)
    {
        if (disposing) _hash.Dispose();
        base.Dispose(disposing);
    }
}

public sealed record ValidatedBody(string Target, BodyDigest Digest);

public static class FullBodyValidation
{
    // No effects here. The separate sink ledger must check target, role, expected
    // independent oracle, and this full-document result before recording commit.
    public static async Task<ValidatedBody> ValidateAsync(Stream body, ContentContract contract,
        Action<int, long> progress, CancellationToken token)
    {
        using var observed = new HashingBody(body, Bounds.BodyBytes, progress);
        string target;
        if (contract.Format == "json")
            target = await JsonAuthority.ParseFullAsync(observed, token);
        else
        {
            // Encoding probe is exactly four bytes (or earlier EOF), then replay to XmlReader.
            byte[] initial = new byte[4];
            int count = 0;
            while (count < initial.Length)
            {
                int n = await observed.ReadAsync(initial.AsMemory(count), token);
                if (n == 0) break;
                count += n;
            }
            string encoding = XmlAuthority.EncodingOf(initial.AsSpan(0, count));
            contract.VerifyEncoding(encoding);
            using var replay = new ReplayBody(observed, initial.AsMemory(0, count));
            target = await XmlAuthority.ParseAsync(replay, encoding, contract.Format, false, token);
        }
        contract.VerifyAction(target);
        token.ThrowIfCancellationRequested();
        return new(target, observed.CompletedDigest);
    }
}
