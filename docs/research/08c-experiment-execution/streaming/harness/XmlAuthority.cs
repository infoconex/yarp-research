using System.Xml;

namespace StreamingLab;

// Extra lexical guard for the deliberately narrow synthetic XML grammar. XmlReader
// remains responsible for XML syntax, namespaces, nesting and declaration semantics.
// We reject all declarations except the XML declaration, DTDs, CDATA and entities.
// Text/markup (including complete start tags) are conservatively limited to 4096
// encoded bytes before XmlReader receives a chunk, so it cannot accumulate a huge
// attribute/comment/text token from the wire.
public sealed class XmlLexicalGuard
{
    private enum Kind { Text, Start, Bang, BangDash, Tag, Comment, Pi }
    private Kind _kind;
    private int _length, _dashCount, _quote;
    private bool _question;
    private readonly bool _utf16, _bigEndian;
    private int _pending = -1;

    public XmlLexicalGuard(string encoding)
    {
        _utf16 = encoding is "utf16le" or "utf16be";
        _bigEndian = encoding == "utf16be";
        if (!_utf16 && encoding != "utf8") throw new InvalidDataException("Unsupported XML encoding");
    }

    public void Feed(ReadOnlySpan<byte> bytes)
    {
        foreach (int b in bytes)
        {
            if (!_utf16) { Scan(b, 1); continue; }
            if (_pending < 0) { _pending = b; continue; }
            int code = _bigEndian ? (_pending << 8) | b : _pending | (b << 8);
            _pending = -1;
            Scan(code, 2);
        }
    }

    public void Finish()
    {
        if (_pending >= 0 || _kind != Kind.Text)
            throw new InvalidDataException("Truncated XML lexical token");
    }

    private void Scan(int ch, int bytes)
    {
        if (_kind == Kind.Text && ch == '<')
        {
            _kind = Kind.Start;
            _length = bytes;
            return;
        }
        _length += bytes;
        if (_length > Bounds.TokenBytes)
            throw new InvalidDataException("XML encoded lexical token exceeds bound");
        switch (_kind)
        {
            case Kind.Text:
                if (ch == '&') throw new InvalidDataException("XML entities not supported");
                break;
            case Kind.Start:
                _kind = ch switch
                {
                    '!' => Kind.Bang, '?' => Kind.Pi, _ => Kind.Tag
                };
                _quote = 0;
                _question = false;
                if (ch == '>') EndToken();
                break;
            case Kind.Bang:
                if (ch != '-') throw new InvalidDataException("DTD/CDATA/declaration rejected");
                _kind = Kind.BangDash;
                break;
            case Kind.BangDash:
                if (ch != '-') throw new InvalidDataException("Malformed XML comment");
                _kind = Kind.Comment;
                _dashCount = 0;
                break;
            case Kind.Comment:
                if (ch == '>' && _dashCount == 2) { EndToken(); break; }
                _dashCount = ch == '-' ? Math.Min(_dashCount + 1, 3) : 0;
                break;
            case Kind.Pi:
                if (_question && ch == '>') { EndToken(); break; }
                _question = ch == '?';
                break;
            case Kind.Tag:
                if (ch == '&') throw new InvalidDataException("XML entities not supported");
                if (_quote != 0)
                {
                    if (ch == _quote) _quote = 0;
                }
                else if (ch is '\'' or '"') _quote = ch;
                else if (ch == '>') EndToken();
                break;
        }
    }

    private void EndToken()
    {
        _kind = Kind.Text;
        _length = 0;
    }
}

// Throw rather than synthesize EOF at an incomplete prefix boundary. A parser
// error is not a boundary success. Exact-boundary reader lookahead is a required
// qualification check; do not infer it from this source.
public sealed class PrefixExhaustedException() : IOException("Bounded prefix exhausted") { }

public sealed class XmlGuardedBody(
    Stream inner, XmlLexicalGuard guard, CancellationToken requestToken, bool partialPrefix)
    : ReadOnlyBody(inner)
{
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default)
    {
        requestToken.ThrowIfCancellationRequested();
        if (buffer.IsEmpty) return 0;
        using var combined = CancellationTokenSource.CreateLinkedTokenSource(requestToken, token);
        int n = await Inner.ReadAsync(buffer[..Math.Min(buffer.Length, 8192)], combined.Token);
        if (n == 0)
        {
            if (partialPrefix) throw new PrefixExhaustedException();
            guard.Finish();
        }
        else guard.Feed(buffer.Span[..n]);
        return n;
    }

    // XmlReader's initialization and parser may use synchronous reads. They are
    // permitted only for the already materialized prefix; never for a live body.
    public override int Read(byte[] buffer, int offset, int count)
    {
        if (Inner is not MemoryStream) return base.Read(buffer, offset, count);
        requestToken.ThrowIfCancellationRequested();
        if (count == 0) return 0;
        int n = Inner.Read(buffer, offset, Math.Min(count, 8192));
        if (n == 0)
        {
            if (partialPrefix) throw new PrefixExhaustedException();
            guard.Finish();
        }
        else guard.Feed(buffer.AsSpan(offset, n));
        return n;
    }
}

public static class XmlAuthority
{
    public static string EncodingOf(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length < 2) throw new InvalidDataException("Incomplete XML encoding");
        if (bytes.Length >= 4 && (bytes[..4].SequenceEqual(new byte[] { 0, 0, 254, 255 }) ||
            bytes[..4].SequenceEqual(new byte[] { 255, 254, 0, 0 })))
            throw new InvalidDataException("UTF-32 unsupported");
        if (bytes[0] == 255 && bytes[1] == 254) return "utf16le";
        if (bytes[0] == 254 && bytes[1] == 255) return "utf16be";
        if (bytes[0] == 0 || bytes[1] == 0)
            throw new InvalidDataException("Unsupported or unmarked UTF-16");
        return "utf8";
    }

    public static async Task<string> ParseAsync(Stream stream, string encoding,
        string format, bool partialPrefix, CancellationToken token)
    {
        string soapNs = format switch
        {
            "soap11" => "http://schemas.xmlsoap.org/soap/envelope/",
            "soap12" => "http://www.w3.org/2003/05/soap-envelope",
            _ => throw new InvalidDataException("Unsupported SOAP format")
        };
        const string labNs = "urn:lab:request";
        using var bounded = new XmlGuardedBody(stream, new XmlLexicalGuard(encoding), token, partialPrefix);
        var settings = new XmlReaderSettings
        {
            Async = true,
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            IgnoreComments = false,
            IgnoreProcessingInstructions = false,
            CloseInput = false,
            ConformanceLevel = ConformanceLevel.Document
        };
        using var reader = XmlReader.Create(bounded, settings);
        bool envelope = false, body = false, request = false, completed = false;
        string? target = null;
        try
        {
            while (await reader.ReadAsync())
            {
                token.ThrowIfCancellationRequested();
                if (reader.Depth > Bounds.Depth)
                    throw new InvalidDataException("XML depth bound exceeded");
                switch (reader.NodeType)
                {
                    case XmlNodeType.XmlDeclaration:
                        string? declared = reader.GetAttribute("encoding")?.ToUpperInvariant();
                        if (declared is not null &&
                            (encoding == "utf8" ? declared != "UTF-8" :
                            declared != "UTF-16" &&
                            declared != (encoding == "utf16le" ? "UTF-16LE" : "UTF-16BE")))
                            throw new InvalidDataException("XML encoding declaration conflict");
                        break;
                    case XmlNodeType.Element:
                        if (reader.Depth == 0 && !envelope && reader.LocalName == "Envelope" &&
                            reader.NamespaceURI == soapNs && !reader.IsEmptyElement)
                            envelope = true;
                        else if (reader.Depth == 1 && envelope && !body && reader.LocalName == "Body" &&
                            reader.NamespaceURI == soapNs && !reader.IsEmptyElement)
                            body = true;
                        else if (reader.Depth == 2 && body && !request && reader.LocalName == "Request" &&
                            reader.NamespaceURI == labNs && !reader.IsEmptyElement)
                            request = true;
                        else if (reader.Depth == 3 && request && reader.LocalName == "Invoke" &&
                            reader.IsEmptyElement)
                        {
                            if (target is not null) throw new InvalidDataException("Duplicate XML discriminator");
                            target = reader.NamespaceURI switch
                            {
                                "urn:lab:A" => "A", "urn:lab:B" => "B",
                                _ => throw new InvalidDataException("XML action namespace mismatch")
                            };
                        }
                        else if (reader.Depth == 3 && request && reader.LocalName == "Chunk" &&
                            reader.NamespaceURI == labNs && target is not null)
                        {
                            // Synthetic bounded payload chunk, not an authority token.
                        }
                        else throw new InvalidDataException("Unexpected synthetic SOAP element");
                        if (reader.MoveToFirstAttribute())
                        {
                            do
                            {
                                if (reader.NamespaceURI != "http://www.w3.org/2000/xmlns/")
                                    throw new InvalidDataException("Unsupported SOAP attribute");
                            } while (reader.MoveToNextAttribute());
                            reader.MoveToElement();
                        }
                        break;
                    case XmlNodeType.EndElement:
                        if (reader.Depth == 0) completed = true;
                        break;
                    case XmlNodeType.Text:
                        if (reader.Depth != 4 || target is null)
                            throw new InvalidDataException("Unexpected SOAP text");
                        break;
                    case XmlNodeType.Whitespace:
                    case XmlNodeType.SignificantWhitespace:
                    case XmlNodeType.Comment:
                        break;
                    default:
                        throw new InvalidDataException("Unsupported XML node type");
                }
            }
        }
        catch (Exception ex) when (partialPrefix && IsBoundary(ex))
        {
            // Only a real read-boundary signal after a complete discriminator.
            // A malformed token visible to XmlReader is still rejected. The full
            // sink always parses to EOF; a truncated prefix is never a commit proof.
            token.ThrowIfCancellationRequested();
            return target ?? throw new InvalidDataException("Incomplete XML discriminator", ex);
        }
        if (!completed || !request || target is null)
            throw new InvalidDataException("Incomplete SOAP document or authority");
        return target;
    }

    private static bool IsBoundary(Exception e)
    {
        // Do not infer boundary from exception text.
        for (Exception? p = e; p is not null; p = p.InnerException)
            if (p is PrefixExhaustedException) return true;
        return false;
    }
}
