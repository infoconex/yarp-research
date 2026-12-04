using System.Text.Json;

namespace StreamingLab;

// Synthetic JSON contract: root object, one top-level target string A/B.
// Do not use this as a general-purpose application JSON authorization policy.
public sealed class JsonAuthority
{
    private JsonReaderState _state = new(new JsonReaderOptions
    {
        MaxDepth = Bounds.Depth,
        AllowTrailingCommas = false,
        CommentHandling = JsonCommentHandling.Disallow
    });
    private bool _rootStarted, _rootEnded, _expectTarget;
    public string? Target { get; private set; }

    // Return bytes consumed, retaining partial token bytes in the caller's fixed buffer.
    // isFinal=true requires a complete document and the unique discriminator.
    public int Consume(ReadOnlySpan<byte> bytes, bool isFinal)
    {
        var reader = new Utf8JsonReader(bytes, isFinal, _state);
        while (reader.Read())
        {
            if (reader.ValueSpan.Length > Bounds.TokenBytes ||
                reader.BytesConsumed - reader.TokenStartIndex > Bounds.TokenBytes)
                throw new InvalidDataException("JSON encoded token exceeds bound");
            var type = reader.TokenType;
            // Force strict UTF-8 decoding for all strings, not just the authority value.
            if (type is JsonTokenType.String or JsonTokenType.PropertyName)
                _ = reader.GetString();
            if (!_rootStarted)
            {
                if (type != JsonTokenType.StartObject || reader.CurrentDepth != 0)
                    throw new InvalidDataException("JSON root must be an object");
                _rootStarted = true;
                continue;
            }
            if (_rootEnded) throw new InvalidDataException("Trailing JSON value");
            if (_expectTarget)
            {
                if (type != JsonTokenType.String || reader.CurrentDepth != 1)
                    throw new InvalidDataException("Invalid JSON target type");
                Target = reader.GetString() switch
                {
                    "A" => "A", "B" => "B",
                    _ => throw new InvalidDataException("Invalid JSON target")
                };
                _expectTarget = false;
            }
            else if (type == JsonTokenType.PropertyName && reader.CurrentDepth == 1 &&
                reader.ValueTextEquals("target"u8))
            {
                if (Target is not null) throw new InvalidDataException("Duplicate JSON target");
                _expectTarget = true;
            }
            if (type == JsonTokenType.EndObject && reader.CurrentDepth == 0)
                _rootEnded = true;
        }
        int consumed = checked((int)reader.BytesConsumed);
        _state = reader.CurrentState;
        if (bytes.Length - consumed > Bounds.TokenBytes)
            throw new InvalidDataException("Incomplete JSON token exceeds bound");
        if (isFinal && (!_rootStarted || !_rootEnded || _expectTarget || Target is null))
            throw new InvalidDataException("Missing authority or incomplete JSON");
        return consumed;
    }

    public static string ParsePrefix(ReadOnlySpan<byte> bytes, bool complete)
    {
        var parser = new JsonAuthority();
        parser.Consume(bytes, complete);
        if (parser.Target is null || parser._expectTarget)
            throw new InvalidDataException("JSON discriminator not complete within prefix");
        return parser.Target;
    }

    public static async Task<string> ParseFullAsync(Stream stream, CancellationToken token)
    {
        var parser = new JsonAuthority();
        // At most one incomplete token plus the next read, independent of document length.
        var buffer = new byte[Bounds.TokenBytes * 2 + 16];
        int retained = 0;
        while (true)
        {
            token.ThrowIfCancellationRequested();
            int n = await stream.ReadAsync(buffer.AsMemory(retained), token);
            int available = retained + n;
            int consumed = parser.Consume(buffer.AsSpan(0, available), n == 0);
            if (n == 0)
            {
                if (consumed != available) throw new InvalidDataException("Unconsumed JSON at EOF");
                return parser.Target ?? throw new InvalidDataException("Missing JSON authority");
            }
            retained = available - consumed;
            if (retained > Bounds.TokenBytes || retained == buffer.Length)
                throw new InvalidDataException("JSON streaming token bound exceeded");
            buffer.AsSpan(consumed, retained).CopyTo(buffer);
        }
    }
}
