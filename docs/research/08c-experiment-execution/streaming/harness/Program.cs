using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace StreamingLab;

// Distinct qualification/science role entrypoints. Neither grants authority.
// Both require reviewed immutable code; science additionally requires a fresh
// externally authorized, one-use scientific admission marker and frozen plan.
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
            // Diagnostic-only entry: capped preparation controller supplies the
            // expected file; no server, request, marker or admission operations.
            if(args.Length==2&&args[0]=="preparation-identity")
            {
                if(Environment.GetEnvironmentVariable("LAB_ROLE")!="prepare")
                    throw new InvalidDataException("Preparation role required");
                var expected=Read<ExpectedRuntime>(args[1]);
                var observed=RuntimeIdentity.Verify(expected);
                var negatives=RuntimeIdentity.NegativeControls(expected,observed);
                Console.WriteLine("PREPARATION_IDENTITY "+JsonSerializer.Serialize(
                    new {status="PASS",observed,negative_controls=negatives},JsonOptions));
                return 0;
            }
            if(args.Length!=1||args[0] is not ("qualification-role" or "qualification-tls" or "science-role" or "science-tls"))
                throw new InvalidDataException("Unregistered role entry");
            bool science=args[0].StartsWith("science-",StringComparison.Ordinal);
            using(var release=JsonDocument.Parse(File.ReadAllBytes("/opt/streaming/harness/release-status.json")))
            {
                var state=release.RootElement;
                if(!state.GetProperty("qualification_launch_enabled").GetBoolean()||
                    state.GetProperty("science_launch_enabled").GetBoolean()||
                    science&&(!state.TryGetProperty("scientific_source_ready",out var ready)||!ready.GetBoolean()))
                    throw new InvalidDataException("Repository implementation hold");
            }
            string role=Environment.GetEnvironmentVariable("LAB_ROLE")??"";
            bool tlsStage=args[0].EndsWith("-tls",StringComparison.Ordinal);
            if(tlsStage?role!="collector":role is not ("generator" or "proxy" or "sink-a" or "sink-b"))
                throw new InvalidDataException("Unknown role");
            string trialName=Environment.GetEnvironmentVariable("LAB_TRIAL")??"";
            if(!System.Text.RegularExpressions.Regex.IsMatch(trialName,@"\A[A-Za-z0-9_-]{1,80}\z"))
                throw new InvalidDataException("Invalid trial label");
            string control="/control/"+trialName;
            string generation=Environment.GetEnvironmentVariable("LAB_GENERATION")??"1";
            if(generation!="1"&&(!science||role!="proxy"||generation!="2"||tlsStage))
                throw new InvalidDataException("Invalid role generation");
            var launch=Read<Launch>(control+"/"+role+(generation=="2"?"-g2":"")+".launch.json");
            if(launch.Role!=role||launch.Reservation is "8C1-QUAL-20261203-01" or "8C1-QUAL-20261204-02" or "8C1-QUAL-20261204-03" or "8C1-QUAL-20261204-04" or "8C1-QUAL-20261204-05"||
                !launch.Reservation.StartsWith(science?"8C1-SCI-":"8C1-QUAL-",StringComparison.Ordinal)||
                launch.DeadlineSeconds<1||launch.DeadlineSeconds>7200||
                !System.Text.RegularExpressions.Regex.IsMatch(launch.Run,@"\A[A-Za-z0-9_-]{1,64}\z"))
                throw new InvalidDataException("Invalid qualification launch binding");
            if(science)
            {
                const string admitted="/control/science-admitted.json";
                if(Hash(admitted)!=launch.MarkerSha256)throw new InvalidDataException("Scientific marker hash mismatch");
                using var sci=JsonDocument.Parse(File.ReadAllBytes(admitted));
                var s=sci.RootElement;
                if(s.GetProperty("kind").GetString()!="SCIENCE_ADMITTED"||
                    s.GetProperty("run_id").GetString()!=launch.Run||
                    s.GetProperty("reservation").GetString()!=launch.Reservation||
                    s.GetProperty("index_sha256").GetString()!=Hash("/control/science-plan-index.json"))
                    throw new InvalidDataException("Scientific authority binding mismatch");
                using var index=JsonDocument.Parse(File.ReadAllBytes("/control/science-plan-index.json"));
                if(index.RootElement.GetProperty("trials").GetProperty(trialName).GetString()!=launch.TrialSha256)
                    throw new InvalidDataException("Scientific frozen plan mismatch");
                using var reserved=JsonDocument.Parse(File.ReadAllBytes(control+"/reserved.json"));
                if(reserved.RootElement.GetProperty("trial").GetString()!=trialName||
                    reserved.RootElement.GetProperty("marker_sha256").GetString()!=launch.MarkerSha256)
                    throw new InvalidDataException("Scientific trial not reserved");
            }
            else
            {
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
            }
            string trialPath=control+"/trial.json";
            if(Hash(trialPath)!=launch.TrialSha256)
                throw new InvalidDataException("Trial binding mismatch");
            using var input=File.OpenRead(trialPath);
            var trial=TrialDescriptor.Read(input,qualificationOnly:!science);
            if(trial.Trial!=trialName) throw new InvalidDataException("Trial name mismatch");
            if(!science)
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
                "/evidence/"+trialName+(generation=="2"?"-g2":""),launch.Limits,leaf,root,launch.JournalLimit);
            if(role=="generator")await RoleRuntime.GeneratorAsync(context,fixtures,lifetime.Token);
            else await RoleRuntime.ServerAsync(context,fixtures,lifetime.Token);
            return 0;
        }
        catch(IdentityFailure failure)
        {
            Console.Error.WriteLine(failure.Message);
            return 1;
        }
        catch(Exception ex)
        {
            // Only controlled exception type in container logs; never secrets or paths.
            Console.Error.WriteLine("LAB_ROLE_FAILED "+ex.GetType().Name);
            return 1;
        }
    }
}
