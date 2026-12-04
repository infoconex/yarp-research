using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StreamingLab;

public sealed record RecipeSegment(
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("repeat")] int Repeat);

public sealed record FixtureRecipe(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("format")] string Format,
    [property: JsonPropertyName("encoding")] string EncodingName,
    [property: JsonPropertyName("bom_hex")] string BomHex,
    [property: JsonPropertyName("headers")] Dictionary<string,string> Headers,
    [property: JsonPropertyName("body_authority")] string BodyAuthority,
    [property: JsonPropertyName("byte_count")] int ByteCount,
    [property: JsonPropertyName("sha256")] string Sha256,
    [property: JsonPropertyName("discriminator_end_offset_exclusive")] int? DiscriminatorEnd,
    [property: JsonPropertyName("split_offsets")] int[] SplitOffsets,
    [property: JsonPropertyName("pause_after_offset")] int? PauseAfterOffset,
    [property: JsonPropertyName("segments")] RecipeSegment[] Segments);

public sealed record FixtureCatalog(
    [property: JsonPropertyName("schema")] int Schema,
    [property: JsonPropertyName("fixture_count")] int FixtureCount,
    [property: JsonPropertyName("fixtures")] FixtureRecipe[] Fixtures);

public static class FixtureRecipes
{
    public static FixtureCatalog Load(Stream source)
    {
        var result = JsonSerializer.Deserialize<FixtureCatalog>(source)
            ?? throw new InvalidDataException("Missing fixture catalog");
        if (result.Schema != 1 || result.FixtureCount != 46 ||
            result.Fixtures.Length != result.FixtureCount ||
            result.Fixtures.Select(f => f.Id).Distinct(StringComparer.Ordinal).Count() != 46)
            throw new InvalidDataException("Fixture coverage mismatch");
        return result;
    }

    // Only small classification fixtures use this materialization (maximum 128 KiB).
    // Large transfer payloads must use an independent incremental generator.
    public static byte[] Materialize(FixtureRecipe recipe)
    {
        if (recipe.ByteCount is < 1 or > 131072)
            throw new InvalidDataException("Fixture bound exceeded");
        Encoding encoding = recipe.EncodingName switch
        {
            "utf8" => new UTF8Encoding(false, true),
            "utf16le" => new UnicodeEncoding(false, false, true),
            "utf16be" => new UnicodeEncoding(true, false, true),
            _ => throw new InvalidDataException("Unknown encoding recipe")
        };
        var bom = Convert.FromHexString(recipe.BomHex);
        byte[] result = new byte[recipe.ByteCount];
        int cursor = 0;
        void Append(ReadOnlySpan<byte> bytes)
        {
            if (bytes.Length > result.Length - cursor)
                throw new InvalidDataException("Fixture byte count exceeded");
            bytes.CopyTo(result.AsSpan(cursor));
            cursor += bytes.Length;
        }
        Append(bom);
        foreach (var segment in recipe.Segments)
        {
            if (segment.Repeat < 1 || segment.Text.Length == 0 || segment.Text.Length > 8192)
                throw new InvalidDataException("Invalid recipe segment");
            var bytes = encoding.GetBytes(segment.Text);
            for (int i = 0; i < segment.Repeat; i++) Append(bytes);
        }
        if (cursor != result.Length ||
            !Convert.ToHexString(SHA256.HashData(result)).Equals(recipe.Sha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Fixture oracle mismatch");
        if (recipe.SplitOffsets.Any(x => x <= 0 || x >= cursor) ||
            !recipe.SplitOffsets.SequenceEqual(recipe.SplitOffsets.Distinct().Order()) ||
            (recipe.PauseAfterOffset is int gate && !recipe.SplitOffsets.Contains(gate)))
            throw new InvalidDataException("Invalid fixture split or gate");
        return result;
    }

    // Write split chunks at exact application byte offsets. TCP/TLS may coalesce writes;
    // an actual split at the receiver needs separate observed read/gate evidence.
    public static async Task WriteAsync(FixtureRecipe recipe, Stream target,
        Func<int, CancellationToken, Task> afterSplit, CancellationToken token)
    {
        var bytes = Materialize(recipe);
        int cursor = 0;
        foreach (int end in recipe.SplitOffsets.Append(bytes.Length))
        {
            await target.WriteAsync(bytes.AsMemory(cursor, end - cursor), token);
            await target.FlushAsync(token);
            cursor = end;
            if (end != bytes.Length) await afterSplit(end, token);
        }
    }
}
