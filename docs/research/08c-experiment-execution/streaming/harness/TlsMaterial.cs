using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace StreamingLab;

// Short-lived synthetic CA and three exact DNS SANs. No OS trust-store changes,
// real credentials, public endpoints or disabled certificate validation.
public sealed class TlsMaterial : IDisposable
{
    public X509Certificate2 Root { get; }
    public IReadOnlyDictionary<string,X509Certificate2> Leaves { get; }

    private TlsMaterial(X509Certificate2 root, Dictionary<string,X509Certificate2> leaves)
    {
        Root=root;
        Leaves=leaves;
    }

    public static TlsMaterial Create(DateTimeOffset now)
    {
        using var caKey=RSA.Create(3072);
        var request=new CertificateRequest("CN=StreamingLab Synthetic Root",caKey,
            HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(true,false,0,true));
        request.CertificateExtensions.Add(new X509KeyUsageExtension(
            X509KeyUsageFlags.KeyCertSign|X509KeyUsageFlags.CrlSign,true));
        request.CertificateExtensions.Add(new X509SubjectKeyIdentifierExtension(request.PublicKey,false));
        using var ca=request.CreateSelfSigned(now.AddMinutes(-5),now.AddHours(24));
        var publicRoot=X509CertificateLoader.LoadCertificate(ca.Export(X509ContentType.Cert));
        var leaves=new Dictionary<string,X509Certificate2>(StringComparer.Ordinal);
        try
        {
            foreach (string name in new[]{"proxy","sink-a","sink-b"})
            {
                using var key=RSA.Create(2048);
                var leaf=new CertificateRequest("CN="+name,key,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
                leaf.CertificateExtensions.Add(new X509BasicConstraintsExtension(false,false,0,true));
                leaf.CertificateExtensions.Add(new X509KeyUsageExtension(
                    X509KeyUsageFlags.DigitalSignature|X509KeyUsageFlags.KeyEncipherment,true));
                leaf.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(
                    new OidCollection {new Oid("1.3.6.1.5.5.7.3.1")},false));
                var san=new SubjectAlternativeNameBuilder();
                san.AddDnsName(name);
                leaf.CertificateExtensions.Add(san.Build());
                leaf.CertificateExtensions.Add(new X509SubjectKeyIdentifierExtension(leaf.PublicKey,false));
                byte[] serial=RandomNumberGenerator.GetBytes(16);
                serial[0]&=0x7f;
                if (serial.All(x=>x==0)) serial[^1]=1;
                using var signed=leaf.Create(ca,now.AddMinutes(-5),now.AddHours(12),serial);
                leaves.Add(name,signed.CopyWithPrivateKey(key));
            }
            return new(publicRoot,leaves);
        }
        catch
        {
            foreach(var leaf in leaves.Values) leaf.Dispose();
            publicRoot.Dispose();
            throw;
        }
    }

    // These are ephemeral synthetic keys only. A future orchestrator must keep
    // them in owned run-local storage, exclude private bytes from evidence/ZIP,
    // and give each role only its leaf plus the public trust root.
    public void WriteRoot(string path) => WriteNew(path,Root.Export(X509ContentType.Cert));
    public void WriteLeaf(string role,string path)
    {
        if(!Leaves.TryGetValue(role,out var leaf)) throw new InvalidDataException("Unknown TLS role");
        WriteNew(path,leaf.Export(X509ContentType.Pkcs12,string.Empty));
    }
    private static void WriteNew(string path,byte[] bytes)
    {
        var options=new FileStreamOptions
        {
            Mode=FileMode.CreateNew,Access=FileAccess.Write,Share=FileShare.None
        };
        if(!OperatingSystem.IsLinux()) throw new PlatformNotSupportedException("Linux lab required");
        options.UnixCreateMode=UnixFileMode.UserRead|UnixFileMode.UserWrite;
        using var file=new FileStream(path,options);
        file.Write(bytes);
        file.Flush(true);
    }

    public void Dispose()
    {
        foreach(var leaf in Leaves.Values) leaf.Dispose();
        Root.Dispose();
    }
}
