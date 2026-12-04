using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.Connections;
using Yarp.ReverseProxy.Forwarder;

namespace StreamingLab;

public sealed record TransportProfile(string Name, Version Version, HttpProtocols Protocols, bool Tls)
{
    public static TransportProfile Parse(string transport)
    {
        if (transport == "h2c") return new(transport, HttpVersion.Version20, HttpProtocols.Http2, false);
        if (transport.StartsWith("h2-tls", StringComparison.Ordinal))
            return new(transport, HttpVersion.Version20, HttpProtocols.Http2, true);
        if (transport == "h1-tls") return new(transport, HttpVersion.Version11, HttpProtocols.Http1, true);
        if (transport.StartsWith("h1-", StringComparison.Ordinal))
            return new(transport, HttpVersion.Version11, HttpProtocols.Http1, false);
        throw new InvalidDataException("Unsupported transport");
    }

    public string Address(string role)
    {
        if (role is not ("proxy" or "sink-a" or "sink-b"))
            throw new ArgumentException("Unknown internal role");
        return (Tls ? "https://" : "http://") + role + ":8080/";
    }

    public void Configure(KestrelServerOptions options, X509Certificate2? leaf, long bodyLimit, Journal journal)
    {
        options.Limits.MaxRequestBodySize = bodyLimit;
        options.Limits.MaxRequestHeadersTotalSize = 8192;
        options.ListenAnyIP(8080, listen =>
        {
            listen.Protocols = Protocols;
            // Observe TCP connection before HTTP parsing, including malformed
            // requests that never reach the application pipeline.
            listen.Use(next => async connection =>
            {
                string id=KestrelEvidence.SafeConnectionId(connection.ConnectionId);
                long port=(connection.RemoteEndPoint as IPEndPoint)?.Port??0;
                journal.Event("server-connection-open",bytes:port,detail:id);
                try{await next(connection);}
                finally{journal.Event("server-connection-close",bytes:port,detail:id);}
            });
            if (Tls) listen.UseHttps(leaf ?? throw new InvalidOperationException("Synthetic leaf required"));
        });
    }
}

public static class SyntheticTrust
{
    // Isolated lab CA only; platform hostname verification remains enabled.
    // No callback that ignores errors, OS trust-store changes or external revocation lookup.
    public static void Apply(SocketsHttpHandler handler, X509Certificate2 root)
    {
        var policy = new X509ChainPolicy
        {
            TrustMode = X509ChainTrustMode.CustomRootTrust,
            RevocationMode = X509RevocationMode.NoCheck,
            DisableCertificateDownloads = true
        };
        policy.CustomTrustStore.Add(root);
        handler.SslOptions.CertificateChainPolicy = policy;
    }
}

public sealed class LabForwarderFactory(X509Certificate2? root, Journal journal,
    FaultHooks? hooks = null, NegativeReplayPlan? negative = null) : ForwarderHttpClientFactory
{
    protected override void ConfigureHandler(ForwarderHttpClientContext context, SocketsHttpHandler handler)
    {
        base.ConfigureHandler(context, handler);
        if (context.NewConfig.DangerousAcceptAnyServerCertificate == true)
            throw new InvalidOperationException("TLS bypass prohibited");
        handler.MaxResponseHeadersLength = 8;
        if (root is not null) SyntheticTrust.Apply(handler, root);
        if (hooks?.HasConnectGate == true)
        {
            // Explicit fault-only connection lifecycle; apply equally to its controls.
            // Verify actual fresh connection and phase arrival, not a sleep-based inference.
            handler.PooledConnectionLifetime = TimeSpan.Zero;
            handler.ConnectCallback = async (ctx, token) =>
            {
                var (correlation, attempt) = OutboundEvidenceHandler.ReadIdentity(ctx.InitialRequestMessage);
                if (ctx.DnsEndPoint.Host is not ("sink-a" or "sink-b") || ctx.DnsEndPoint.Port != 8080)
                    throw new InvalidDataException("Unexpected destination in fault transport");
                await hooks.ReachAsync(correlation, attempt, GatePhase.Connect, 0, null, token);
                var socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
                try
                {
                    await socket.ConnectAsync(ctx.DnsEndPoint, token);
                    return new NetworkStream(socket, ownsSocket:true);
                }
                catch { socket.Dispose(); throw; }
            };
        }
    }

    protected override HttpMessageHandler WrapHandler(ForwarderHttpClientContext context, HttpMessageHandler handler)
        => new OutboundEvidenceHandler(handler, journal, negative);
}
