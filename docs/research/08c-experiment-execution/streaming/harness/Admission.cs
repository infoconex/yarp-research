using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace StreamingLab;

public static class Admission
{
    // This is a coarse synthetic identity contract, not authentication against an IdP.
    // Actual ingress must strip/reject duplicate untrusted identity headers and own this mapping.
    public static bool Authorized(string role, string target)
        => (role == "A" || role == "B") && role == target;

    // Invoke BEFORE routing/body access. A read-only/missing feature is not evidence of an effective limit.
    public static int? TrySetPreReadCap(HttpContext context)
    {
        var request = context.Request;
        if (request.ContentLength is long n && (n < 0 || n > Bounds.BodyBytes))
            return StatusCodes.Status413PayloadTooLarge;
        if (request.Headers.ContainsKey("Content-Encoding"))
            return StatusCodes.Status415UnsupportedMediaType;
        var feature = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
        if (feature is null || feature.IsReadOnly)
            return StatusCodes.Status400BadRequest;
        feature.MaxRequestBodySize = Bounds.BodyBytes;
        if (feature.MaxRequestBodySize != Bounds.BodyBytes)
            return StatusCodes.Status400BadRequest;
        return null;
    }
}
