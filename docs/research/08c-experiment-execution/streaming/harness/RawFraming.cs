using System.Buffers.Binary;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace StreamingLab;

public sealed record RawFrameObservation(byte Type, byte Flags, int Stream, int Length, uint? ErrorCode);
public sealed record RawFramingResult(int? Http1Status, string? Alpn,
    IReadOnlyList<RawFrameObservation> Frames, string? Error, bool EndObserved,
    string Correlation, string Attempt, int? Http2Status, string Terminal,
    long ObservedResponseBytes);

// Four fixed malformed framing fixtures only, sent to the isolated lab proxy.
// No arbitrary host/port, no general raw packet API, no payload logging.
// This driver is not connected to any executable entry point.
public static class RawFraming
{
    private const string Host = "proxy";
    private const int Port = 8080;
    private const int MaxFrame = 16384;
    private const int MaxObserved = 65536;

    public static async Task<RawFramingResult> SendAsync(string cellId,
        string correlation, string attempt, byte[] validSoapBody,
        X509Certificate2? root, Journal journal, CancellationToken token)
    {
        if (cellId is not ("S03-cl-te" or "S03-dup-cl" or "S03-h2-short" or "S03-h2-long") ||
            validSoapBody.Length != 1024)
            throw new InvalidDataException("Unapproved malformed fixture");
        foreach (var label in new[] { correlation, attempt })
            if (label.Length is < 1 or > 80 || label.Any(c =>
                !char.IsAsciiLetterOrDigit(c) && c is not ('.' or '_' or '-')))
                throw new InvalidDataException("Invalid raw fixture correlation");
        var frames = new List<RawFrameObservation>();
        string? alpn = null;
        int? status = null, h2Status=null;
        long receivedBytes=0;
        try
        {
            using var tcp = new TcpClient();
            await tcp.ConnectAsync(Host, Port, token);
            using NetworkStream network = tcp.GetStream();
            journal.Event("raw-connected",correlation,attempt,
                (tcp.Client.LocalEndPoint as System.Net.IPEndPoint)?.Port??0,cellId);
            if (cellId is "S03-cl-te" or "S03-dup-cl")
            {
                string header = "POST /ingress HTTP/1.1\r\nHost: proxy:8080\r\n" +
                    "X-Lab-Role: A\r\nX-Lab-Target: A\r\nX-Lab-Correlation: " + correlation +
                    "\r\nX-Lab-Attempt: " + attempt +
                    "\r\nContent-Type: text/xml; charset=utf-8\r\nSOAPAction: \"urn:lab:A:Invoke\"\r\n" +
                    "Connection: close\r\nContent-Length: 1024\r\n" +
                    (cellId == "S03-cl-te" ? "Transfer-Encoding: chunked\r\n\r\n400\r\n" :
                        "Content-Length: 1025\r\n\r\n");
                await network.WriteAsync(Encoding.ASCII.GetBytes(header), token);
                await network.WriteAsync(validSoapBody, token);
                if (cellId == "S03-cl-te")
                    await network.WriteAsync("\r\n0\r\n\r\n"u8.ToArray(), token);
                await network.FlushAsync(token);
                journal.Event("raw-offered", correlation, attempt, 1024, cellId);
                status = await ReadStatusAsync(network, token);
                // Connection: close was requested. Require actual EOF, not just
                // a status line; bound all response bytes and never retain payload.
                byte[] discard=new byte[4096];
                int n;
                while((n=await network.ReadAsync(discard.AsMemory(),token))!=0)
                {
                    receivedBytes+=n;
                    if(receivedBytes>MaxObserved)throw new InvalidDataException("Raw H1 response bound");
                }
                journal.Event("raw-terminal",correlation,attempt,receivedBytes,"h1-eof");
                return new(status,null,frames,null,true,correlation,attempt,null,"h1-eof",receivedBytes);
            }
            if (root is null) throw new InvalidDataException("Pinned synthetic CA required");
            using var tls = new SslStream(network, leaveInnerStreamOpen: false);
            var policy = new X509ChainPolicy
            {
                TrustMode = X509ChainTrustMode.CustomRootTrust,
                RevocationMode = X509RevocationMode.NoCheck,
                DisableCertificateDownloads = true
            };
            policy.CustomTrustStore.Add(root);
            await tls.AuthenticateAsClientAsync(new SslClientAuthenticationOptions
            {
                TargetHost = Host, CertificateChainPolicy = policy,
                ApplicationProtocols = new List<SslApplicationProtocol> { SslApplicationProtocol.Http2 },
                EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13
            }, token);
            if (tls.NegotiatedApplicationProtocol != SslApplicationProtocol.Http2)
                throw new InvalidDataException("Exact H2 ALPN required");
            alpn = "h2";
            await tls.WriteAsync("PRI * HTTP/2.0\r\n\r\nSM\r\n\r\n"u8.ToArray(), token);
            // RFC 7541 dynamic table disabled for this bounded response observer.
            // This changes header compression, not the registered framing fault.
            await FrameAsync(tls,4,0,0,new byte[]{0,1,0,0,0,0},token);
            // HPACK static indexed pseudo-headers plus literal without indexing,
            // no Huffman/dynamic table dependency. Valid SOAP body, inconsistent length.
            var fields = new List<byte> { 0x83, 0x87 }; // POST, https
            Literal(fields, 4, null, "/ingress");
            Literal(fields, 1, null, "proxy:8080");
            Literal(fields, 28, null, cellId == "S03-h2-short" ? "1025" : "1023");
            Literal(fields, 31, null, "text/xml; charset=utf-8");
            Literal(fields, 0, "soapaction", "\"urn:lab:A:Invoke\"");
            Literal(fields, 0, "x-lab-role", "A");
            Literal(fields, 0, "x-lab-target", "A");
            Literal(fields, 0, "x-lab-correlation", correlation);
            Literal(fields, 0, "x-lab-attempt", attempt);
            await FrameAsync(tls, 1, 4, 1, fields.ToArray(), token); // END_HEADERS
            await FrameAsync(tls, 0, 1, 1, validSoapBody, token); // END_STREAM
            journal.Event("raw-offered", correlation, attempt, 1024, cellId);
            int seen = 0;
            bool settingsAck=false, continuation=false, endHeadersStream=false;
            using var headerBlock=new MemoryStream(8192);
            while (seen < MaxObserved && frames.Count < 64)
            {
                byte[] header = new byte[9];
                await tls.ReadExactlyAsync(header.AsMemory(), token);
                int length = (header[0] << 16) | (header[1] << 8) | header[2];
                if (length > MaxFrame || seen + 9 + length > MaxObserved)
                    throw new InvalidDataException("Raw response observation bound exceeded");
                byte type = header[3], flags = header[4];
                int stream = BinaryPrimitives.ReadInt32BigEndian(header.AsSpan(5)) & int.MaxValue;
                byte[] body = new byte[length];
                await tls.ReadExactlyAsync(body.AsMemory(), token);
                seen += 9 + length;receivedBytes=seen;
                uint? error = type switch
                {
                    3 when length == 4 => BinaryPrimitives.ReadUInt32BigEndian(body),
                    7 when length >= 8 => BinaryPrimitives.ReadUInt32BigEndian(body.AsSpan(4)),
                    _ => null
                };
                frames.Add(new(type, flags, stream, length, error));
                if(type==4 && stream==0)
                {
                    if((flags&1)!=0)
                    {
                        if(length!=0)throw new InvalidDataException("Invalid SETTINGS ACK");
                        settingsAck=true;
                    }
                    else await FrameAsync(tls,4,1,0,Array.Empty<byte>(),token);
                }
                if (type == 6 && (flags & 1) == 0 && stream == 0 && length == 8)
                    await FrameAsync(tls, 6, 1, 0, body, token);
                if(continuation && (type!=9 || stream!=1))
                    throw new InvalidDataException("Interrupted header block");
                if(stream==1 && type is 1 or 9)
                {
                    if(type==1)
                    {
                        if(continuation||!settingsAck)throw new InvalidDataException("Header compression state unconfirmed");
                        headerBlock.SetLength(0);
                        endHeadersStream=(flags&1)!=0;
                        int start=(flags&8)!=0?1:0;
                        int padding=(flags&8)!=0?(length>0?body[0]:throw new InvalidDataException("Invalid padding")):0;
                        if((flags&32)!=0)start+=5;
                        if(start+padding>length)throw new InvalidDataException("Invalid HEADERS length");
                        headerBlock.Write(body,start,length-start-padding);
                    }
                    else
                    {
                        if(!continuation)throw new InvalidDataException("Unexpected CONTINUATION");
                        headerBlock.Write(body);
                    }
                    if(headerBlock.Length>8192)throw new InvalidDataException("HPACK header bound");
                    continuation=(flags&4)==0;
                    if(!continuation)
                    {
                        int? decoded=HpackStatus.Decode(headerBlock.ToArray());
                        if(decoded is int value)
                        {
                            if(h2Status is >=200)throw new InvalidDataException("Duplicate final status");
                            h2Status=value;
                        }
                        if(endHeadersStream)
                        {
                            journal.Event("raw-terminal",correlation,attempt,receivedBytes,"h2-end-stream");
                            return new(null,alpn,frames,null,true,correlation,attempt,h2Status,"h2-end-stream",receivedBytes);
                        }
                    }
                }
                string? terminal=stream==1&&type==3&&length==4?"h2-reset":
                    stream==1&&type==0&&(flags&1)!=0?"h2-end-stream":
                    type==7&&stream==0&&length>=8&&error!=0?"h2-goaway-error":null;
                if(terminal is not null)
                {
                    journal.Event("raw-terminal",correlation,attempt,receivedBytes,terminal);
                    return new(null,alpn,frames,null,true,correlation,attempt,h2Status,terminal,receivedBytes);
                }
            }
            return new(null,alpn,frames,"ObservationBound",false,correlation,attempt,h2Status,"bound",receivedBytes);
        }
        catch (Exception ex) when (ex is IOException or SocketException or AuthenticationException or OperationCanceledException or InvalidDataException)
        {
            journal.Event("raw-error", correlation, attempt, detail: ex.GetType().Name);
            var socket=ex as SocketException ?? ex.InnerException as SocketException;
            bool reset=socket?.SocketErrorCode is SocketError.ConnectionReset or SocketError.ConnectionAborted;
            if(reset)journal.Event("raw-terminal",correlation,attempt,receivedBytes,"connection-reset");
            return new(status,alpn,frames,ex.GetType().Name,reset,correlation,attempt,h2Status,
                reset?"connection-reset":"unconfirmed",receivedBytes);
        }
    }

    private static async Task<int> ReadStatusAsync(Stream stream, CancellationToken token)
    {
        byte[] one = new byte[1];
        var line = new List<byte>();
        while (line.Count < 256)
        {
            if (await stream.ReadAsync(one.AsMemory(), token) == 0)
                throw new EndOfStreamException("No complete HTTP status");
            line.Add(one[0]);
            if (one[0] == 10)
            {
                string[] parts = Encoding.ASCII.GetString(line.ToArray()).TrimEnd('\r','\n').Split(' ', 3);
                if (parts.Length < 2 || parts[0] != "HTTP/1.1" ||
                    !int.TryParse(parts[1], out int status) || status is < 100 or > 599)
                    throw new InvalidDataException("Invalid status line");
                return status;
            }
        }
        throw new InvalidDataException("Status line bound exceeded");
    }

    private static void Integer(List<byte> output, int value, int bits, byte pattern)
    {
        int cap = (1 << bits) - 1;
        if (value < cap) { output.Add((byte)(pattern | value)); return; }
        output.Add((byte)(pattern | cap)); value -= cap;
        while (value >= 128) { output.Add((byte)((value & 127) | 128)); value >>= 7; }
        output.Add((byte)value);
    }
    private static void String(List<byte> output, string value)
    {
        byte[] ascii = Encoding.ASCII.GetBytes(value);
        Integer(output, ascii.Length, 7, 0);
        output.AddRange(ascii);
    }
    private static void Literal(List<byte> output, int nameIndex, string? name, string value)
    {
        Integer(output, nameIndex, 4, 0);
        if (nameIndex == 0) String(output, name ?? throw new InvalidDataException("Missing header name"));
        String(output, value);
    }

    private static async Task FrameAsync(Stream stream, byte type, byte flags, int id,
        byte[] body, CancellationToken token)
    {
        if (body.Length > MaxFrame) throw new InvalidDataException("Frame exceeds fixed bound");
        byte[] head = new byte[9];
        head[0] = (byte)(body.Length >> 16); head[1] = (byte)(body.Length >> 8); head[2] = (byte)body.Length;
        head[3] = type; head[4] = flags;
        BinaryPrimitives.WriteInt32BigEndian(head.AsSpan(5), id);
        await stream.WriteAsync(head, token);
        await stream.WriteAsync(body, token);
        await stream.FlushAsync(token);
    }
}
