using System.Text.Json;
using System.Text.Json.Serialization;

namespace StreamingLab;

// Static workload descriptors: not an executable trial or success marker.
// Explicitly block every invocation until a reviewed complete runner exists.
public sealed record CellPlan(
    [property: JsonPropertyName("cell_id")] string CellId,
    [property: JsonPropertyName("group")] string Group,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("format")] string Format,
    [property: JsonPropertyName("transport")] string Transport,
    [property: JsonPropertyName("direction")] string Direction,
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("main_bytes_per_slot")] long MainBytes,
    [property: JsonPropertyName("concurrency")] int Concurrency,
    [property: JsonPropertyName("main_requests")] int MainRequests,
    [property: JsonPropertyName("warmup_requests")] int WarmupRequests,
    [property: JsonPropertyName("pre_controls")] int PreControls,
    [property: JsonPropertyName("post_controls")] int PostControls,
    [property: JsonPropertyName("expected")] string Expected,
    [property: JsonPropertyName("static_blocker")] string? StaticBlocker);

public sealed record WorkloadCatalog(
    [property: JsonPropertyName("schema")] int Schema,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("cells")] CellPlan[] Cells)
{
    public static WorkloadCatalog Read(Stream source)
    {
        var result = JsonSerializer.Deserialize<WorkloadCatalog>(source)
            ?? throw new InvalidDataException("Missing workload catalog");
        if (result.Schema != 1 || result.Status != "STATIC_PLAN_ONLY_NOT_EXECUTION_AUTHORITY" ||
            result.Cells.Length != 153 || result.Cells.Select(c => c.CellId).Distinct(StringComparer.Ordinal).Count() != 153 ||
            result.Cells.Any(c => c.Concurrency is < 1 or > 4 || c.MainRequests < 1 ||
                c.MainBytes < 0 || c.MainBytes > Bounds.BodyBytes + 1))
            throw new InvalidDataException("Invalid static workload plan");
        return result;
    }
}
