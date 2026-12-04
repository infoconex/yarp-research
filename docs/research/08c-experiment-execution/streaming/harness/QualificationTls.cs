using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace StreamingLab;

public sealed record TlsProbeResult(string Correlation,string Attempt,string Probe,
    bool Connected,bool Rejected,string? Error);

// Negative certificate verification only. No HTTP bytes sent, no fallback,
// no arbitrary target, no disable-validation callback.
public static class QualificationTls
{
    public static async Task<TlsProbeResult> ProbeAsync(string probe,string correlation,string attempt,
        X509Certificate2 root,Journal journal,CancellationToken token)
    {
        if(probe is not ("tls-hostname" or "tls-root"))
            throw new InvalidDataException("Unapproved TLS control");
        using var tcp=new TcpClient();
        await tcp.ConnectAsync("proxy",8080,token);
        using var stream=new SslStream(tcp.GetStream());
        var policy=new X509ChainPolicy
        {
            TrustMode=X509ChainTrustMode.CustomRootTrust,
            RevocationMode=X509RevocationMode.NoCheck,
            DisableCertificateDownloads=true
        };
        // An empty custom-root store intentionally rejects the synthetic CA.
        if(probe=="tls-hostname")policy.CustomTrustStore.Add(root);
        journal.Event("tls-probe-connected",correlation,attempt,detail:probe);
        try
        {
            await stream.AuthenticateAsClientAsync(new SslClientAuthenticationOptions
            {
                TargetHost=probe=="tls-hostname"?"wrong-name.invalid":"proxy",
                CertificateChainPolicy=policy,
                ApplicationProtocols=[SslApplicationProtocol.Http11]
            },token);
            journal.Event("tls-probe-unexpected-success",correlation,attempt,detail:probe);
            return new(correlation,attempt,probe,true,false,null);
        }
        catch(AuthenticationException ex)
        {
            journal.Event("tls-probe-rejected",correlation,attempt,detail:probe);
            return new(correlation,attempt,probe,true,true,ex.GetType().Name);
        }
    }
}
