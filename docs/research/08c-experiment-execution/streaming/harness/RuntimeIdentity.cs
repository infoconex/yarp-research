using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Yarp.ReverseProxy.Forwarder;

namespace StreamingLab;

public sealed record ExpectedRuntime(string Lane,string ProductSha256,string HarnessSha256,
    string CorelibSha256,string AspNetHostingSha256,string UpstreamCommit);

// No raw informational-version text, assembly paths or arbitrary exception text.
internal sealed class IdentityFailure : Exception
{
    internal string Predicate { get; }
    internal IdentityFailure(string predicate,string expected,string observed)
        : base($"RUNTIME_IDENTITY_FAILED predicate={SafePredicate(predicate)} expected={Safe(expected)} observed={Safe(observed)}")
        => Predicate=SafePredicate(predicate);
    private static string SafePredicate(string predicate) => predicate switch
    {
        "lane" or "upstream-commit" or "linux" or "architecture" or "runtime-version"
        or "hosting-name" or "hosting-file" or "informational-version-present"
        or "informational-commit" or "product-sha256" or "harness-sha256"
        or "corelib-sha256" or "hosting-sha256" or "core-directory" or "aspnet-directory"
        or "product-load" or "hosting-load" or "informational-version-read"
        or "product-location" or "product-read" or "harness-location" or "harness-read"
        or "corelib-location" or "corelib-read" or "hosting-location" or "hosting-read"
        or "negative-control" => predicate,
        _ => "unknown"
    };
    private static string Safe(string value) =>
        value is {Length: <=64} && Regex.IsMatch(value, @"\A(?:[0-9a-f]{40}|[0-9a-f]{64}|[0-9]{1,6}(?:\.[0-9]{1,6}){1,3}|true|false|S|M|S-or-M|unsupported|unavailable|readable|X64|not-X64|present|missing)\z")
        ? value! : "invalid";
}

public sealed record ObservedRuntime(bool Linux,string Architecture,string RuntimeVersion,
    bool HostingNameMatches,bool HostingFileMatches,bool InformationalVersionPresent,
    bool InformationalCommitMatches,string InformationalVersionSha256,string ProductSha256,
    string HarnessSha256,string CorelibSha256,string AspNetHostingSha256,
    bool CoreDirectoryMatches,bool AspNetDirectoryMatches);

public static class RuntimeIdentity
{
    private static void Check(bool valid,string predicate,string expected,string observed)
    {
        if(!valid)throw new IdentityFailure(predicate,expected,observed);
    }
    private static string Flag(bool value)=>value?"true":"false";
    private static void Truth(bool value,string predicate)=>Check(value,predicate,"true",Flag(value));
    private static void Equal(string expected,string observed,string predicate)
        =>Check(expected==observed,predicate,expected,observed);
    private static string Pin(string lane)=>lane switch
    {
        "S"=>"4154b6d1eaa0712597e3482f817b400b55268cae",
        "M"=>"6ec4b30efe64088fc6861da0f27e5e69addc8221",
        _=>throw new IdentityFailure("lane","S-or-M","unsupported")
    };
    private static T Capture<T>(string predicate,Func<T> read)
    {
        try{return read();}
        catch(Exception){throw new IdentityFailure(predicate,"readable","unavailable");}
    }
    private static string Hash(Assembly assembly,string predicate)
    {
        Check(!string.IsNullOrEmpty(assembly.Location),predicate+"-location","present","missing");
        return Capture(predicate+"-read",()=>{
            using var stream=File.OpenRead(assembly.Location);
            return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
        });
    }
    private static ObservedRuntime Observe(string commit)
    {
        var product=Capture("product-load",()=>typeof(ForwarderRequestConfig).Assembly);
        var hosting=Capture("hosting-load",()=>Assembly.Load("Microsoft.AspNetCore.Hosting"));
        string? info=Capture("informational-version-read",()=>product.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);
        var core=typeof(object).Assembly;
        return new(OperatingSystem.IsLinux(),
            RuntimeInformation.ProcessArchitecture==Architecture.X64?"X64":"not-X64",
            Environment.Version.ToString(),
            hosting.GetName().Name=="Microsoft.AspNetCore.Hosting",
            Path.GetFileName(hosting.Location)=="Microsoft.AspNetCore.Hosting.dll",
            info is not null,info?.Contains(commit,StringComparison.OrdinalIgnoreCase)==true,
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(info??""))).ToLowerInvariant(),
            Hash(product,"product"),Hash(typeof(RuntimeIdentity).Assembly,"harness"),
            Hash(core,"corelib"),Hash(hosting,"hosting"),
            Path.GetFileName(Path.GetDirectoryName(core.Location)??"")=="10.0.15",
            Path.GetFileName(Path.GetDirectoryName(hosting.Location)??"")=="10.0.15");
    }
    private static void Validate(ExpectedRuntime expected,ObservedRuntime observed)
    {
        Equal(Pin(expected.Lane),expected.UpstreamCommit,"upstream-commit");
        Truth(observed.Linux,"linux");
        Equal("X64",observed.Architecture,"architecture");
        Equal("10.0.15",observed.RuntimeVersion,"runtime-version");
        Truth(observed.HostingNameMatches,"hosting-name");
        Truth(observed.HostingFileMatches,"hosting-file");
        Truth(observed.InformationalVersionPresent,"informational-version-present");
        Check(observed.InformationalCommitMatches,"informational-commit",expected.UpstreamCommit,"false");
        Equal(expected.ProductSha256,observed.ProductSha256,"product-sha256");
        Equal(expected.HarnessSha256,observed.HarnessSha256,"harness-sha256");
        Equal(expected.CorelibSha256,observed.CorelibSha256,"corelib-sha256");
        Equal(expected.AspNetHostingSha256,observed.AspNetHostingSha256,"hosting-sha256");
        Truth(observed.CoreDirectoryMatches,"core-directory");
        Truth(observed.AspNetDirectoryMatches,"aspnet-directory");
    }
    // The same checks run for preparation and every qualification/science role.
    public static ObservedRuntime Verify(ExpectedRuntime expected,Journal? journal=null)
    {
        string commit=Pin(expected.Lane);
        Equal(commit,expected.UpstreamCommit,"upstream-commit");
        var observed=Observe(commit);
        Validate(expected,observed);
        journal?.Event("loaded-identity",detail:expected.Lane+":"+expected.ProductSha256);
        return observed;
    }
    // Pure synthetic negative controls use the actual validator, not a second
    // implementation. No requests, role launch, or marker authority.
    public static string[] NegativeControls(ExpectedRuntime expected,ObservedRuntime observed)
    {
        var passed=new List<string>();
        void Reject(string predicate,ExpectedRuntime e,ObservedRuntime o)
        {
            try{Validate(e,o);}
            catch(IdentityFailure failure) when(failure.Predicate==predicate)
            {passed.Add(predicate);return;}
            throw new IdentityFailure("negative-control","true","false");
        }
        string Wrong(string hash)=>hash==new string('0',64)?new string('1',64):new string('0',64);
        Reject("lane",expected with {Lane="invalid"},observed);
        Reject("upstream-commit",expected with {UpstreamCommit=new string('0',40)},observed);
        Reject("linux",expected,observed with {Linux=false});
        Reject("architecture",expected,observed with {Architecture="not-X64"});
        Reject("runtime-version",expected,observed with {RuntimeVersion="10.0.14"});
        Reject("hosting-name",expected,observed with {HostingNameMatches=false});
        Reject("hosting-file",expected,observed with {HostingFileMatches=false});
        Reject("informational-version-present",expected,observed with {InformationalVersionPresent=false});
        Reject("informational-commit",expected,observed with {InformationalCommitMatches=false});
        Reject("product-sha256",expected,observed with {ProductSha256=Wrong(observed.ProductSha256)});
        Reject("harness-sha256",expected,observed with {HarnessSha256=Wrong(observed.HarnessSha256)});
        Reject("corelib-sha256",expected,observed with {CorelibSha256=Wrong(observed.CorelibSha256)});
        Reject("hosting-sha256",expected,observed with {AspNetHostingSha256=Wrong(observed.AspNetHostingSha256)});
        Reject("core-directory",expected,observed with {CoreDirectoryMatches=false});
        Reject("aspnet-directory",expected,observed with {AspNetDirectoryMatches=false});
        return passed.ToArray();
    }
}
