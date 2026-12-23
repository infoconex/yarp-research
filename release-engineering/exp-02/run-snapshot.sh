#!/usr/bin/env bash
set -Eeuo pipefail
readonly pin=5debb6f658cd209b36f5d39db15473644c04fea7
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
work="$(mktemp -d "${RUNNER_TEMP:-/tmp}/yarp-snapshot.XXXXXXXX")"
trap 'rm -rf -- "$work"' EXIT
git init -q "$work/upstream"
cd "$work/upstream"
git remote add origin https://github.com/dotnet/yarp.git
git fetch --depth 1 origin "$pin"
git checkout --detach FETCH_HEAD
[[ "$(git rev-parse HEAD)" == "$pin" ]] || { echo "Source identity mismatch"; exit 1; }
git diff --quiet && git diff --cached --quiet || { echo "Source is modified"; exit 1; }
echo "Source identity: $pin"
cat global.json TFMs.props
bash ./pack.sh --configuration Release --projects "$PWD/src/ReverseProxy/Yarp.ReverseProxy.csproj"
python3 - <<'PY'
from pathlib import Path
import hashlib
import xml.etree.ElementTree as ET
import zipfile

packages = [p for p in Path("artifacts/packages").rglob("*.nupkg")
            if p.name.lower().startswith("yarp.reverseproxy.") and not p.name.lower().endswith(".symbols.nupkg")]
if len(packages) != 1:
    raise RuntimeError(f"Expected one core package, found {packages}")
path = packages[0]
with zipfile.ZipFile(path) as package:
    if package.testzip():
        raise RuntimeError("Invalid package archive")
    names = package.namelist()
    nuspec = ET.fromstring(package.read(next(n for n in names if n.endswith(".nuspec"))))
    meta = next(e for e in nuspec if e.tag.split("}")[-1] == "metadata")
    fields = {e.tag.split("}")[-1]: e.text for e in meta}
    assets = [n for n in names if n.startswith("lib/") and n.endswith("/Yarp.ReverseProxy.dll")]
    if fields["id"].lower() != "yarp.reverseproxy" or assets != ["lib/net10.0/Yarp.ReverseProxy.dll"]:
        raise RuntimeError(f"Unexpected package: {fields['id']} {assets}")
print("Package:", path.name, fields["id"], fields["version"], assets)
print("SHA-256:", hashlib.sha256(path.read_bytes()).hexdigest())
PY
export DOTNET_ROOT="$PWD/.dotnet" PATH="$PWD/.dotnet:$PATH"
for project in test/ReverseProxy.Tests/Yarp.ReverseProxy.Tests.csproj test/ReverseProxy.FunctionalTests/Yarp.ReverseProxy.FunctionalTests.csproj; do
  echo "Running $project on net10.0"
  ./.dotnet/dotnet test --project "$PWD/$project" --framework net10.0
done
git diff --quiet && git diff --cached --quiet || { echo "Tracked upstream source changed"; exit 1; }
echo "Snapshot build and test commands completed."
