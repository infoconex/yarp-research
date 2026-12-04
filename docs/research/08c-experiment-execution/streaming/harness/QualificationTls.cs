using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace StreamingLab;

public sealed record TlsProbeResult(string Correlation,string Attempt,string Probe,
    bool Connected,bool Rejected,string? Error,string? PolicyErrors);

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
        SslPolicyErrors? observed=null;
        using var stream=new SslStream(tcp.GetStream(),false,(_,_,_,errors)=>
        {
            observed=errors;
            return errors==SslPolicyErrors.None; // never bypass platform validation
        });
        var policy=new X509ChainPolicy
        {
            TrustMode=X509ChainTrustMode.CustomRootTrust,
            RevocationMode=X509RevocationMode.NoCheck,
            DisableCertificateDownloads=true
        };
        using var unrelatedKey=RSA.Create(2048);
        var unrelatedRequest=new CertificateRequest("CN=Unrelated Synthetic Root",unrelatedKey,
            HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
        unrelatedRequest.CertificateExtensions.Add(new X509BasicConstraintsExtension(true,false,0,true));
        using var unrelated=unrelatedRequest.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-5),
            DateTimeOffset.UtcNow.AddHours(1));
        policy.CustomTrustStore.Add(probe=="tls-hostname"?root:unrelated);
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
            return new(correlation,attempt,probe,true,false,null,observed?.ToString());
        }
        catch(AuthenticationException ex)
        {
            journal.Event("tls-probe-rejected",correlation,attempt,detail:probe);
            var required=probe=="tls-hostname"?SslPolicyErrors.RemoteCertificateNameMismatch:
                SslPolicyErrors.RemoteCertificateChainErrors;
            // A broken connection or a generic handshake failure is not evidence
            // of the expected certificate validation rejection.
            return new(correlation,attempt,probe,true,observed.HasValue &&
                observed.Value.HasFlag(required),ex.GetType().Name,observed?.ToString());
        }
    }
}
