#!/usr/bin/env bash
set -Eeuo pipefail
readonly pin=5debb6f658cd209b36f5d39db15473644c04fea7
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
work="$(mktemp -d "${RUNNER_TEMP:-/tmp}/yarp-forward.XXXXXXXX")"
trap 'rm -rf -- "$work" || true' EXIT
git init -q "$work/upstream"
cd "$work/upstream"
git remote add origin https://github.com/dotnet/yarp.git
git fetch --depth 1 origin "$pin"
git checkout --detach FETCH_HEAD
[[ "$(git rev-parse HEAD)" == "$pin" ]]
bash ./pack.sh --configuration Release --projects "$PWD/src/ReverseProxy/Yarp.ReverseProxy.csproj" \
  /p:AssemblyVersion=3.0.0.0 /p:FileVersion=3.0.0.0 /p:InformationalVersion=3.0.0-community.1
export DOTNET_ROOT="$PWD/.dotnet" PATH="$PWD/.dotnet:$PATH"
dotnet pack src/ReverseProxy/Yarp.ReverseProxy.csproj -c Release --no-build --no-restore \
  --output "$work/packages" /p:PackageId=Infoconex.Yarp.ReverseProxy /p:PackageVersion=3.0.0-community.1
mkdir -p "$work/host"
cat > "$work/host/Host.csproj" <<'EOF'
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings></PropertyGroup>
  <ItemGroup><PackageReference Include="Infoconex.Yarp.ReverseProxy" Version="3.0.0-community.1" /></ItemGroup>
</Project>
EOF
cat > "$work/host/Program.cs" <<'EOF'
using System.Net;
using System.Reflection;
using System.Reflection.PortableExecutable;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Yarp.ReverseProxy.Configuration;

static string Address(WebApplication app) =>
    app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>().Addresses.Single();

var assembly = typeof(RouteConfig).Assembly;
Console.WriteLine("Assembly identity: " + assembly.FullName);
Console.WriteLine("Informational version: " + assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);
using (var stream = File.OpenRead(assembly.Location))
using (var pe = new PEReader(stream))
    Console.WriteLine("Strong-name signed flag: " + pe.PEHeaders.CorHeader?.Flags.HasFlag(CorFlags.StrongNameSigned));

var backendBuilder = WebApplication.CreateBuilder();
backendBuilder.WebHost.UseUrls("http://127.0.0.1:0");
var backend = backendBuilder.Build();
backend.MapGet("/{**path}", (HttpContext context) => "backend:" + context.Request.Path);
await backend.StartAsync();
try
{
    var builder = WebApplication.CreateBuilder();
    builder.WebHost.UseUrls("http://127.0.0.1:0");
    builder.Configuration.AddInMemoryCollection(new Dictionary<string, string> {
        ["ReverseProxy:Routes:route:ClusterId"] = "backend",
        ["ReverseProxy:Routes:route:Match:Path"] = "/api/{**catch-all}",
        ["ReverseProxy:Clusters:backend:Destinations:one:Address"] = Address(backend) + "/"
    });
    builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
    var proxy = builder.Build();
    proxy.MapReverseProxy();
    await proxy.StartAsync();
    try
    {
        using var client = new HttpClient();
        var result = await client.GetStringAsync(Address(proxy) + "/api/hello");
        Console.WriteLine("Forwarded response: " + result);
        if (result != "backend:/api/hello") throw new Exception("Unexpected forwarded response");
        var missing = await client.GetAsync(Address(proxy) + "/unmatched");
        Console.WriteLine("Unmatched status: " + (int)missing.StatusCode);
        if (missing.StatusCode != HttpStatusCode.NotFound) throw new Exception("Unexpected unmatched status");
    }
    finally { await proxy.StopAsync(); await proxy.DisposeAsync(); }
}
finally { await backend.StopAsync(); await backend.DisposeAsync(); }
EOF
dotnet restore "$work/host/Host.csproj" --source "$work/packages" --source https://api.nuget.org/v3/index.json
dotnet run --project "$work/host/Host.csproj" -c Release --no-restore --no-launch-profile
git diff --quiet && git diff --cached --quiet || { echo "Tracked upstream source changed"; exit 1; }
echo "Package forwarding smoke test passed."
