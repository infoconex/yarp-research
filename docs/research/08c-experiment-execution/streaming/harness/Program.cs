using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace StreamingLab;

// Qualification-only role entry. This is NOT host authorization. The
// Dockerfile candidate remains inert until the entire package is reviewed.
// No science or general execution entry point, no arbitrary paths/hosts.
public static class Program
{
    private static readonly JsonSerializerOptions JsonOptions=new()
    { PropertyNamingPolicy=JsonNamingPolicy.SnakeCaseLower,MaxDepth=32 };

    private sealed record Launch(
        string Run,string Reservation,string Role,string TrialSha256,
        string MarkerSha256,ExpectedRuntime Identity,int DeadlineSeconds,
        RoleLimit Limits,long JournalLimit);

    private static string Hash(string path)
    {
        using var stream=File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    private static T Read<T>(string path) where T : class
    {
        var info=new FileInfo(path);
        if(!info.Exists||info.LinkTarget is not null||info.Length is <2 or >1048576)
            throw new InvalidDataException("Missing or invalid control document");
        using var stream=File.OpenRead(path);
        return JsonSerializer.Deserialize<T>(stream,JsonOptions) ??
            throw new InvalidDataException("Invalid control document");
    }

    public static async Task<int> Main(string[] args)
    {
        try
        {
            using(var release=JsonDocument.Parse(File.ReadAllBytes("/opt/streaming/harness/release-status.json")))
            {
                if(!release.RootElement.GetProperty("qualification_launch_enabled").GetBoolean()||
                    release.RootElement.GetProperty("science_launch_enabled").GetBoolean())
                    throw new InvalidDataException("Repository implementation hold");
            }
            if(args.Length!=1||args[0] is not ("qualification-role" or "qualification-tls"))
                throw new InvalidDataException("Qualification-only entry required");
            string role=Environment.GetEnvironmentVariable("LAB_ROLE")??"";
            bool tlsStage=args[0]=="qualification-tls";
            if(tlsStage?role!="collector":role is not ("generator" or "proxy" or "sink-a" or "sink-b"))
                throw new InvalidDataException("Unknown role");
            string trialName=Environment.GetEnvironmentVariable("LAB_TRIAL")??"";
            if(!System.Text.RegularExpressions.Regex.IsMatch(trialName,@"\A[A-Za-z0-9_-]{1,80}\z"))
                throw new InvalidDataException("Invalid trial label");
            string control="/control/"+trialName;
            var launch=Read<Launch>(control+"/"+role+".launch.json");
            if(launch.Role!=role||launch.Reservation=="8C1-QUAL-20261203-01"||
                !launch.Reservation.StartsWith("8C1-QUAL-",StringComparison.Ordinal)||
                launch.DeadlineSeconds is <1 or >900||
                !System.Text.RegularExpressions.Regex.IsMatch(launch.Run,@"\A[A-Za-z0-9_-]{1,64}\z"))
                throw new InvalidDataException("Invalid qualification launch binding");
            string marker="/state/runs/"+launch.Run+"/markers/prepared.json";
            if(Hash(marker)!=launch.MarkerSha256)
                throw new InvalidDataException("Prepared marker hash mismatch");
            using(var doc=JsonDocument.Parse(File.ReadAllBytes(marker)))
            {
                var binding=doc.RootElement.GetProperty("binding");
                if(doc.RootElement.GetProperty("kind").GetString()!="PREPARED_NOT_QUALIFIED"||
                    binding.GetProperty("run_id").GetString()!=launch.Run||
                    binding.GetProperty("authority").GetProperty("reservation").GetString()!=launch.Reservation)
                    throw new InvalidDataException("Prepared binding mismatch");
            }
            using(var consumed=JsonDocument.Parse(File.ReadAllBytes(
                "/state/runs/"+launch.Run+"/markers/consumed.json")))
            {
                var d=consumed.RootElement;
                if(d.GetProperty("kind").GetString()!="QUALIFICATION_CONSUMED"||
                    d.GetProperty("marker_sha256").GetString()!=launch.MarkerSha256||
                    d.GetProperty("reservation").GetString()!=launch.Reservation)
                    throw new InvalidDataException("Unconsumed/wrong qualification marker");
            }
            string trialPath=control+"/trial.json";
            if(Hash(trialPath)!=launch.TrialSha256)
                throw new InvalidDataException("Trial binding mismatch");
            using var input=File.OpenRead(trialPath);
            var trial=TrialDescriptor.Read(input,qualificationOnly:true);
            if(trial.Trial!=trialName) throw new InvalidDataException("Trial name mismatch");
            using(var catalog=JsonDocument.Parse(File.ReadAllBytes(
                "/opt/streaming/harness/qualification-trials.json")))
            using(var actual=JsonDocument.Parse(File.ReadAllBytes(trialPath)))
            {
                var expected=catalog.RootElement.GetProperty("trials").EnumerateArray()
                    .Single(x=>x.GetProperty("trial").GetString()==trialName);
                if(!JsonElement.DeepEquals(expected,actual.RootElement))
                    throw new InvalidDataException("Qualification trial differs from frozen plan");
            }
            if(tlsStage)
            {
                RoleMetrics.Verify(launch.Limits);
                if(TransportProfile.Parse(trial.Transport).Tls)
                {
                    using var material=TlsMaterial.Create(DateTimeOffset.UtcNow);
                    material.WriteRoot(control+"/root.cer");
                    foreach(string target in new[]{"proxy","sink-a","sink-b"})
                    {
                        if(!trial.Roles.Contains(target,StringComparer.Ordinal))continue;
                        string folder="/tls/"+target+"/"+trialName;
                        Directory.CreateDirectory(folder);
                        material.WriteLeaf(target,folder+"/leaf.pfx");
                    }
                }
                return 0;
            }
            using var fixturesFile=File.OpenRead("/opt/streaming/harness/fixtures/s02.json");
            var fixtures=FixtureRecipes.Load(fixturesFile);
            bool tls=TransportProfile.Parse(trial.Transport).Tls;
            using var root=tls?X509CertificateLoader.LoadCertificateFromFile(control+"/root.cer"):null;
            using var leaf=tls&&role!="generator"?X509CertificateLoader.LoadPkcs12FromFile(
                "/tls/"+trialName+"/leaf.pfx",string.Empty,X509KeyStorageFlags.EphemeralKeySet):null;
            using var lifetime=new CancellationTokenSource(TimeSpan.FromSeconds(launch.DeadlineSeconds));
            var context=new RoleContext(launch.Run,role,trial,launch.Identity,control,
                "/evidence/"+trialName,launch.Limits,leaf,root,launch.JournalLimit);
            if(role=="generator")await RoleRuntime.GeneratorAsync(context,fixtures,lifetime.Token);
            else await RoleRuntime.ServerAsync(context,fixtures,lifetime.Token);
            return 0;
        }
        catch(Exception ex)
        {
            // Only controlled exception type in container logs; never secrets or paths.
            Console.Error.WriteLine("QUALIFICATION_ROLE_FAILED "+ex.GetType().Name);
            return 1;
        }
    }
}
