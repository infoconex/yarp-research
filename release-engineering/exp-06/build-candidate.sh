#!/usr/bin/env bash
set -Eeuo pipefail
readonly pin="${UPSTREAM_COMMIT:-5debb6f658cd209b36f5d39db15473644c04fea7}"
readonly version="${CANDIDATE_VERSION:-3.0.0-community.1}"
readonly base="mcr.microsoft.com/dotnet/aspnet@sha256:48d998547a4ababd526e52f9d11420393ca8671648025978813ec7f46feae8b4"
[[ "$pin" =~ ^[0-9a-f]{40}$ ]] || { echo "A full lowercase commit SHA is required"; exit 1; }
[[ "$version" =~ ^3\.0\.0-community\.[1-9][0-9]*$ ]] || { echo "Unsupported candidate version"; exit 1; }
: "${OUTPUT_DIR:?Set OUTPUT_DIR to an empty output directory}"
mkdir -p "$OUTPUT_DIR"
out="$(cd "$OUTPUT_DIR" && pwd)"
[[ -z "$(ls -A "$out")" ]] || { echo "Output directory is not empty"; exit 1; }
root="$(cd "$(dirname "$0")/.." && pwd)"
work="$(mktemp -d "${RUNNER_TEMP:-/tmp}/yarp-candidate.XXXXXXXX")"
container="yarp-candidate-$$"
image="yarp-candidate:${version}-$$"
backend_pid=""
cleanup() {
  docker rm -f "$container" >/dev/null 2>&1 || true
  if [[ -n "$backend_pid" ]]; then kill "$backend_pid" 2>/dev/null || true; fi
  rm -rf -- "$work" || true
}
trap cleanup EXIT
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 NO_COLOR=1
git init -q "$work/upstream"
cd "$work/upstream"
git remote add origin https://github.com/dotnet/yarp.git
git fetch --depth 1 origin "$pin"
git checkout --detach FETCH_HEAD
[[ "$(git rev-parse HEAD)" == "$pin" ]]
python3 - <<'PY'
import xml.etree.ElementTree as ET
if ET.parse("eng/Versions.props").findtext(".//{*}VersionPrefix") != "3.0.0":
    raise RuntimeError("This candidate process supports the 3.0.0 development line")
PY
bash ./pack.sh --configuration Release --projects "$PWD/src/ReverseProxy/Yarp.ReverseProxy.csproj" \
  /p:AssemblyVersion=3.0.0.0 /p:FileVersion=3.0.0.0 "/p:InformationalVersion=$version"
export DOTNET_ROOT="$PWD/.dotnet" PATH="$PWD/.dotnet:$PATH"
dotnet pack src/ReverseProxy/Yarp.ReverseProxy.csproj -c Release --no-build --no-restore \
  --output "$out" /p:PackageId=Infoconex.Yarp.ReverseProxy "/p:PackageVersion=$version"
export CANDIDATE_OUT="$out" CANDIDATE_WORK="$work" CANDIDATE_VER="$version"
python3 - <<'PY'
import hashlib, json, os, shutil, zipfile
from pathlib import Path
import xml.etree.ElementTree as ET
out, work, version = Path(os.environ["CANDIDATE_OUT"]), Path(os.environ["CANDIDATE_WORK"]), os.environ["CANDIDATE_VER"]
main = out / f"Infoconex.Yarp.ReverseProxy.{version}.nupkg"
if not main.is_file():
    raise RuntimeError("Missing library package")
with zipfile.ZipFile(main) as package:
    if package.testzip() or "lib/net10.0/Yarp.ReverseProxy.dll" not in package.namelist():
        raise RuntimeError("Invalid library package contents")
    meta = ET.fromstring(package.read(next(n for n in package.namelist() if n.endswith(".nuspec"))))
    fields = {e.tag.split("}")[-1]: e.text for e in next(e for e in meta if e.tag.split("}")[-1] == "metadata")}
    if fields["id"] != "Infoconex.Yarp.ReverseProxy" or fields["version"] != version:
        raise RuntimeError("Unexpected library package identity")
symbols = out / f"Infoconex.Yarp.ReverseProxy.{version}.symbols.nupkg"
status = "not generated"
if symbols.exists():
    with zipfile.ZipFile(symbols) as package:
        names = package.namelist()
        pdbs = [n for n in names if n.endswith("/Yarp.ReverseProxy.pdb")]
        bad = package.testzip()
    same = hashlib.sha256(main.read_bytes()).digest() == hashlib.sha256(symbols.read_bytes()).digest()
    print("Symbols inspection:", {"pdbs": pdbs, "duplicate_library": same, "invalid_entry": bad}, flush=True)
    if same or bad or not pdbs:
        status = "excluded: duplicate, invalid archive or missing PDB"
        shutil.move(str(symbols), str(work / symbols.name))
    else:
        status = "included"
(work / "symbols-status.json").write_text(json.dumps(status))
PY
for item in unit:ReverseProxy.Tests/Yarp.ReverseProxy.Tests.csproj functional:ReverseProxy.FunctionalTests/Yarp.ReverseProxy.FunctionalTests.csproj; do
  label="${item%%:*}"
  project="${item#*:}"
  dotnet test --project "$PWD/test/$project" --framework net10.0 --configuration Release 2>&1 | tee "$work/$label.log"
done
mkdir -p "$work/host"
cp -R "$root/exp-05/host/." "$work/host/"
sed -i "s/3.0.0-community.1/$version/g" "$work/host/ProxyHost.csproj"
export NUGET_PACKAGES="$work/consumer-nuget"
dotnet restore "$work/host/ProxyHost.csproj" --source "$out" --source https://api.nuget.org/v3/index.json
python3 - "$out" "$NUGET_PACKAGES" "$version" <<'PY'
import hashlib, sys
from pathlib import Path
out, cache, version = Path(sys.argv[1]), Path(sys.argv[2]), sys.argv[3]
original = out / f"Infoconex.Yarp.ReverseProxy.{version}.nupkg"
restored = cache / "infoconex.yarp.reverseproxy" / version / f"infoconex.yarp.reverseproxy.{version}.nupkg"
if hashlib.sha256(original.read_bytes()).digest() != hashlib.sha256(restored.read_bytes()).digest():
    raise RuntimeError("Restored package differs from the candidate")
print("Consumer package hash verified.")
PY
dotnet publish "$work/host/ProxyHost.csproj" -c Release --no-restore -o "$work/publish"
cp "$root/exp-05/Dockerfile" "$work/publish/Dockerfile"
docker build --build-arg "BASE_IMAGE=$base" -t "$image" "$work/publish"
cat > "$work/backend.py" <<'PY'
from http.server import BaseHTTPRequestHandler, HTTPServer
from pathlib import Path
import sys
class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        body = ("backend:" + self.path).encode()
        self.send_response(200)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)
server = HTTPServer(("0.0.0.0", 0), Handler)
Path(sys.argv[1]).write_text(str(server.server_port))
server.serve_forever()
PY
python3 "$work/backend.py" "$work/backend-port" &
backend_pid=$!
for attempt in {1..50}; do [[ -s "$work/backend-port" ]] && break; sleep 0.2; done
port="$(cat "$work/backend-port")"
docker run -d --name "$container" --add-host=host.docker.internal:host-gateway -p 127.0.0.1::8080 \
  -e "ReverseProxy__Clusters__backend__Destinations__one__Address=http://host.docker.internal:$port/" "$image"
address="$(docker port "$container" 8080/tcp)"
ready=false
for attempt in {1..60}; do
  if curl -fsS "http://$address/healthz" >/dev/null 2>&1; then ready=true; break; fi
  sleep 1
done
if [[ "$ready" != true ]]; then docker logs "$container"; exit 1; fi
[[ "$(curl -fsS "http://$address/api/hello")" == "backend:/api/hello" ]]
export CANDIDATE_IMAGE_ID="$(docker image inspect --format '{{.Id}}' "$image")"
export CANDIDATE_BASE="$base" CANDIDATE_PIN="$pin" CANDIDATE_VER="$version" CANDIDATE_OUT="$out" CANDIDATE_WORK="$work"
export CANDIDATE_SDK="$(dotnet --version)"
python3 - <<'PY'
import hashlib, json, os, re
from pathlib import Path
e = os.environ
work, out = Path(e["CANDIDATE_WORK"]), Path(e["CANDIDATE_OUT"])
tests = {}
for label in ("unit", "functional"):
    log = re.sub(r"\x1b\[[0-9;]*m", "", (work / f"{label}.log").read_text())
    summaries = re.findall(r"total:\s*(\d+).*?failed:\s*(\d+).*?succeeded:\s*(\d+).*?skipped:\s*(\d+)", log, re.S | re.I)
    if len(summaries) != 1:
        raise RuntimeError(f"Missing or ambiguous test summary for {label}")
    total, failed, passed, skipped = map(int, summaries[0])
    if total < 1 or passed < 1 or failed or passed + skipped != total:
        raise RuntimeError(f"Unqualified test results for {label}")
    tests[label] = dict(total=total, passed=passed, failed=failed, skipped=skipped)
packages = {p.name: hashlib.sha256(p.read_bytes()).hexdigest() for p in sorted(out.glob("*.nupkg"))}
if not any(name.endswith(".nupkg") and not name.endswith(".symbols.nupkg") for name in packages):
    raise RuntimeError("Missing library package")
manifest = {
    "symbols": json.loads((work / "symbols-status.json").read_text()),
    "upstream_commit": e["CANDIDATE_PIN"], "version": e["CANDIDATE_VER"],
    "sdk": e["CANDIDATE_SDK"], "packages_sha256": packages, "tests": tests,
    "base_image": e["CANDIDATE_BASE"], "local_image_id": e["CANDIDATE_IMAGE_ID"],
    "container_forwarding": "passed", "publication": "none"
}
text = json.dumps(manifest, indent=2, sort_keys=True)
(out / "manifest.json").write_text(text + "\n")
print(text)
PY
git diff --quiet && git diff --cached --quiet || { echo "Tracked upstream source changed"; exit 1; }
echo "Candidate build completed."
