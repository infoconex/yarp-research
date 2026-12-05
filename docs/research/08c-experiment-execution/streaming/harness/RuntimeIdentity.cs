using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Yarp.ReverseProxy.Forwarder;

namespace StreamingLab;

public sealed record ExpectedRuntime(string Lane,string ProductSha256,string HarnessSha256,
    string CorelibSha256,string AspNetHostingSha256,string UpstreamCommit);

public static class RuntimeIdentity
{
    private static string Hash(Assembly assembly)
    {
        if(string.IsNullOrEmpty(assembly.Location)) throw new InvalidDataException("No assembly file location");
        using var stream=File.OpenRead(assembly.Location);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    // Compare loaded files, not just dotnet --info or a tag. This is a future
    // runtime guard; no loaded identity has been observed by source authoring.
    public static void Verify(ExpectedRuntime expected,Journal journal)
    {
        string commit=expected.Lane switch
        {
            "S"=>"4154b6d1eaa0712597e3482f817b400b55268cae",
            "M"=>"6ec4b30efe64088fc6861da0f27e5e69addc8221",
            _=>throw new InvalidDataException("Unknown lane")
        };
        if(expected.UpstreamCommit!=commit || !OperatingSystem.IsLinux() ||
            RuntimeInformation.ProcessArchitecture!=Architecture.X64 ||
            Environment.Version.ToString()!="10.0.15")
            throw new InvalidDataException("Runtime platform or pin mismatch");
        var product=typeof(ForwarderRequestConfig).Assembly;
        // Pin the same framework assembly without a deprecated hosting API anchor.
        var hosting=Assembly.Load("Microsoft.AspNetCore.Hosting");
        if(hosting.GetName().Name!="Microsoft.AspNetCore.Hosting" ||
            Path.GetFileName(hosting.Location)!="Microsoft.AspNetCore.Hosting.dll")
            throw new InvalidDataException("Loaded hosting assembly identity mismatch");
        string? info=product.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if(info is null || !info.Contains(commit,StringComparison.OrdinalIgnoreCase) ||
            Hash(product)!=expected.ProductSha256 ||
            Hash(typeof(RuntimeIdentity).Assembly)!=expected.HarnessSha256 ||
            Hash(typeof(object).Assembly)!=expected.CorelibSha256 ||
            Hash(hosting)!=expected.AspNetHostingSha256)
            throw new InvalidDataException("Loaded product/framework/harness identity mismatch");
        // Framework assembly path must resolve to the exact framework version.
        string core=Path.GetDirectoryName(typeof(object).Assembly.Location)??"";
        string asp=Path.GetDirectoryName(hosting.Location)??"";
        if(Path.GetFileName(core)!="10.0.15" || Path.GetFileName(asp)!="10.0.15")
            throw new InvalidDataException("Loaded framework directory mismatch");
        journal.Event("loaded-identity",detail:expected.Lane+":"+expected.ProductSha256);
    }
}
