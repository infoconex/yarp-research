#!/usr/bin/env bash
set -Eeuo pipefail
readonly pin=5debb6f658cd209b36f5d39db15473644c04fea7
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
work="$(mktemp -d "${RUNNER_TEMP:-/tmp}/yarp-compat.XXXXXXXX")"
trap 'rm -rf -- "$work"' EXIT
git init -q "$work/upstream"
cd "$work/upstream"
git remote add origin https://github.com/dotnet/yarp.git
git fetch --depth 1 origin "$pin"
git checkout --detach FETCH_HEAD
[[ "$(git rev-parse HEAD)" == "$pin" ]]
echo "Upstream: $pin"
bash ./pack.sh --configuration Release --projects "$PWD/src/ReverseProxy/Yarp.ReverseProxy.csproj"
export DOTNET_ROOT="$PWD/.dotnet" PATH="$PWD/.dotnet:$PATH"
dotnet pack src/ReverseProxy/Yarp.ReverseProxy.csproj --configuration Release --no-build --no-restore \
  --output "$PWD/artifacts/community-packages" \
  /p:PackageId=Infoconex.Yarp.ReverseProxy /p:PackageVersion=3.0.0-community.1
mkdir -p "$work/packages" "$work/legacy" "$work/host"
python3 - "$work/packages" <<'PY'
from pathlib import Path
import shutil, sys, zipfile
import xml.etree.ElementTree as ET
matches = []
for p in Path("artifacts/community-packages").rglob("*.nupkg"):
    if p.name.lower().endswith(".symbols.nupkg"):
        continue
    with zipfile.ZipFile(p) as z:
        meta = ET.fromstring(z.read(next(n for n in z.namelist() if n.endswith(".nuspec"))))
        fields = {e.tag.split("}")[-1]: e.text for e in next(e for e in meta if e.tag.split("}")[-1] == "metadata")}
        if fields["id"].lower() == "infoconex.yarp.reverseproxy":
            if fields["version"] != "3.0.0-community.1" or "lib/net10.0/Yarp.ReverseProxy.dll" not in z.namelist():
                raise RuntimeError(f"Unexpected package metadata: {fields}")
            matches.append(p)
if len(matches) != 1:
    raise RuntimeError(f"Expected one renamed package, found {matches}")
shutil.copy(matches[0], Path(sys.argv[1]) / "Infoconex.Yarp.ReverseProxy.3.0.0-community.1.nupkg")
print("Renamed package:", matches[0], flush=True)
PY
export NUGET_PACKAGES="$work/nuget"
cat > "$work/legacy/Legacy.csproj" <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup>
  <ItemGroup><PackageReference Include="Yarp.ReverseProxy" Version="2.3.0" /></ItemGroup>
</Project>
EOF
cat > "$work/legacy/LegacyConsumer.cs" <<'EOF'
using Yarp.ReverseProxy.Configuration;
public static class LegacyConsumer
{
    public static string Run() => new RouteConfig { RouteId = "legacy-route" }.RouteId;
}
EOF
dotnet build "$work/legacy/Legacy.csproj" -c Release --source https://api.nuget.org/v3/index.json
cat > "$work/host/Host.csproj" <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework></PropertyGroup>
  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
    <PackageReference Include="Infoconex.Yarp.ReverseProxy" Version="3.0.0-community.1" />
    <Reference Include="Legacy"><HintPath>../legacy/bin/Release/net10.0/Legacy.dll</HintPath></Reference>
  </ItemGroup>
</Project>
EOF
cat > "$work/host/Program.cs" <<'EOF'
using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Yarp.ReverseProxy.Configuration;
class Program
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    static string RunLegacy() => LegacyConsumer.Run();
    static int Main(string[] args)
    {
        Console.WriteLine("Official assembly: " + AssemblyName.GetAssemblyName(args[0]).FullName);
        Console.WriteLine("Loaded community assembly: " + typeof(RouteConfig).Assembly.FullName);
        var services = new ServiceCollection();
        services.AddReverseProxy();
        Console.WriteLine("Registration succeeded");
        try {
            Console.WriteLine("Legacy consumer: " + RunLegacy());
            return 0;
        } catch (Exception ex) {
            Console.WriteLine("Legacy consumer failed: " + ex);
            return 2;
        }
    }
}
EOF
dotnet restore "$work/host/Host.csproj" --source "$work/packages" --source https://api.nuget.org/v3/index.json
dotnet build "$work/host/Host.csproj" -c Release --no-restore
dotnet "$work/host/bin/Release/net10.0/Host.dll" "$NUGET_PACKAGES/yarp.reverseproxy/2.3.0/lib/net8.0/Yarp.ReverseProxy.dll"
git diff --quiet && git diff --cached --quiet || { echo "Tracked upstream source changed"; exit 1; }
echo "Compatibility smoke test completed."
