using System.Diagnostics;
using System.Net.Http.Headers;

namespace StreamingLab;

public sealed record ContentContract(string Format, string? Action, string? Charset)
{
    public static ContentContract Parse(string contentType, string? soapAction)
    {
        if (!MediaTypeHeaderValue.TryParse(contentType, out var media))
            throw new InvalidDataException("Invalid media type");
        string? Parameter(string name)
        {
            var values = media.Parameters.Where(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                .Select(p => p.Value?.Trim('"')).ToArray();
            if (values.Length > 1) throw new InvalidDataException("Duplicate media parameter");
            return values.SingleOrDefault();
        }
        string? charset = Parameter("charset")?.ToLowerInvariant();
        return media.MediaType?.ToLowerInvariant() switch
        {
            "application/json" when (charset is null or "utf-8") && soapAction is null &&
                Parameter("action") is null => new("json", null, charset),
            "text/xml" when charset is null or "utf-8" or "utf-16" or "utf-16le" or "utf-16be"
                => new("soap11", soapAction?.Trim('"') ?? throw new InvalidDataException("Missing SOAPAction"), charset),
            "application/soap+xml" when soapAction is null &&
                (charset is null or "utf-8" or "utf-16" or "utf-16le" or "utf-16be")
                => new("soap12", Parameter("action") ?? throw new InvalidDataException("Missing SOAP12 action"), charset),
            _ => throw new InvalidDataException("Unsupported media type or encoding")
        };
    }

    public void VerifyEncoding(string encoding)
    {
        bool allowed = Charset switch
        {
            null => true,
            "utf-8" => encoding == "utf8",
            "utf-16" => encoding is "utf16le" or "utf16be",
            "utf-16le" => encoding == "utf16le",
            "utf-16be" => encoding == "utf16be",
            _ => false
        };
        if (!allowed) throw new InvalidDataException("Content-Type charset and body encoding disagree");
    }

    public void VerifyAction(string target)
    {
        if (Format != "json" && Action != $"urn:lab:{target}:Invoke")
            throw new InvalidDataException("SOAP action and namespace disagree");
    }
}

public sealed record ClassificationResult(string Target, PrefixCapture Capture, TimeSpan Elapsed);

public static class Classification
{
    // Call only after coarse guard and effective cap. This function never chooses
    // a YARP cluster, and its result is not a substitute for final authorization.
    public static async Task<ClassificationResult> ReadPrefixAsync(
        Stream original, ContentContract contract, CancellationToken aborted)
    {
        var watch = Stopwatch.StartNew();
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(aborted);
        deadline.CancelAfter(Bounds.PrefixTimeout);
        var captured = await PrefixReader.CaptureAsync(original, deadline.Token);
        string target;
        if (contract.Format == "json")
            target = JsonAuthority.ParsePrefix(captured.Bytes.Span, captured.EndOfBody);
        else
        {
            string encoding = XmlAuthority.EncodingOf(captured.Bytes.Span);
            contract.VerifyEncoding(encoding);
            // No extra full-prefix copy; expose the existing buffer as a read-only stream.
            using var prefix = new MemoryStream(captured.Buffer, 0, captured.Count, writable: false);
            target = await XmlAuthority.ParseAsync(prefix, encoding, contract.Format,
                !captured.EndOfBody, deadline.Token);
        }
        contract.VerifyAction(target);
        deadline.Token.ThrowIfCancellationRequested();
        if (watch.Elapsed > Bounds.PrefixTimeout)
            throw new TimeoutException("Combined prefix read and parse deadline exceeded");
        return new(target, captured, watch.Elapsed);
    }
}
