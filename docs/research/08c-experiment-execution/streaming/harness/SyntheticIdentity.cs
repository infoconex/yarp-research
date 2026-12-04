using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace StreamingLab;

public sealed record SyntheticIdentity(string Role, string Selector, string Correlation, string Attempt)
{
    public static string Header(HttpRequest request, string name)
    {
        if (!request.Headers.TryGetValue(name, out var value) || value.Count != 1 ||
            string.IsNullOrEmpty(value[0]))
            throw new InvalidDataException("Missing or repeated synthetic header");
        return value[0]!;
    }

    public static SyntheticIdentity Read(HttpRequest request)
    {
        string role = Header(request, "X-Lab-Role"), target = Header(request, "X-Lab-Target");
        string correlation = Header(request, "X-Lab-Correlation"), attempt = Header(request, "X-Lab-Attempt");
        if (role is not ("A" or "B" or "anonymous") || target is not ("A" or "B") ||
            !Regex.IsMatch(correlation, @"\A[a-zA-Z0-9._-]{1,80}\z") ||
            !Regex.IsMatch(attempt, @"\A[a-zA-Z0-9._-]{1,80}\z"))
            throw new InvalidDataException("Invalid synthetic identity");
        return new(role, target, correlation, attempt);
    }

    public static ContentContract Contract(HttpRequest request)
    {
        string type = Header(request, "Content-Type");
        string? action = request.Headers.ContainsKey("SOAPAction") ? Header(request, "SOAPAction") : null;
        return ContentContract.Parse(type, action);
    }
}
