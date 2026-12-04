using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Server.Kestrel.Core;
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

    public void Configure(KestrelServerOptions options, X509Certificate2? leaf, long bodyLimit)
    {
        options.Limits.MaxRequestBodySize = bodyLimit;
        options.Limits.MaxRequestHeadersTotalSize = 8192;
        options.ListenAnyIP(8080, listen =>
        {
            listen.Protocols = Protocols;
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

public sealed class LabForwarderFactory(X509Certificate2? root) : ForwarderHttpClientFactory
{
    protected override void ConfigureHandler(ForwarderHttpClientContext context, SocketsHttpHandler handler)
    {
        base.ConfigureHandler(context, handler);
        if (context.NewConfig.DangerousAcceptAnyServerCertificate == true)
            throw new InvalidOperationException("TLS bypass prohibited");
        handler.MaxResponseHeadersLength = 8;
        if (root is not null) SyntheticTrust.Apply(handler, root);
    }
}
