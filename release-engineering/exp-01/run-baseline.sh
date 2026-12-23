#!/usr/bin/env bash
# Independent source baseline only. Never publish the generated packages.
set -Eeuo pipefail
readonly pin=4154b6d1eaa0712597e3482f817b400b55268cae
readonly tag=v2.3.0
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
work="$(mktemp -d "${RUNNER_TEMP:-/tmp}/yarp-baseline.XXXXXXXX")"
trap 'rm -rf -- "$work"' EXIT
report() {
  printf '%s\n' "$*"
  if [[ -n "${GITHUB_STEP_SUMMARY:-}" ]]; then
    printf '%s\n\n' "$*" >> "$GITHUB_STEP_SUMMARY"
  fi
}
report "EXP-01: upstream $tag ($pin)"
uname -a
git --version
python3 --version
git -c advice.detachedHead=false clone --depth 1 --branch "$tag" https://github.com/dotnet/yarp.git "$work/upstream"
cd "$work/upstream"
actual="$(git rev-parse HEAD)"
[[ "$actual" == "$pin" ]] || { report "FAIL: upstream source identity mismatch: $actual"; exit 1; }
git diff --quiet && git diff --cached --quiet || { report "FAIL: initial tracked source is not clean"; exit 1; }
cat global.json TFMs.props
report "Source identity: PASS ($actual)"
report "Stage 1: build and pack core library using upstream script"
if bash ./pack.sh --configuration Release --projects "$PWD/src/ReverseProxy/Yarp.ReverseProxy.csproj" 2>&1 | tee "$work/pack.log"; then
  report "Stage 1 exit: 0"
else
  status=$?
  report "Stage 1 exit: $status (build/pack failed)"
  exit "$status"
fi
if [[ -x .dotnet/dotnet ]]; then
  .dotnet/dotnet --info
  .dotnet/dotnet --list-runtimes
fi
report "Stage 2: compare local package assets to the official package"
curl --fail --silent --show-error --location --proto '=https' --retry 2 --max-time 120 \
  'https://api.nuget.org/v3-flatcontainer/yarp.reverseproxy/2.3.0/yarp.reverseproxy.2.3.0.nupkg' \
  --output "$work/reference.nupkg"
python3 - "$work/reference.nupkg" <<'PY'
from pathlib import Path
import hashlib
import sys
import xml.etree.ElementTree as ET
import zipfile

EXPECTED = {f"lib/{tfm}/Yarp.ReverseProxy.dll" for tfm in ("net6.0", "net7.0", "net8.0")}
def read_package(path):
    with zipfile.ZipFile(path) as package:
        bad = package.testzip()
        if bad:
            raise ValueError(f"Bad zip entry: {bad}")
        names = package.namelist()
        nuspec = ET.fromstring(package.read(next(n for n in names if n.endswith(".nuspec"))))
        metadata = next(e for e in nuspec if e.tag.split("}")[-1] == "metadata")
        meta = {e.tag.split("}")[-1]: e.text for e in metadata}
        assets = {name: hashlib.sha256(package.read(name)).hexdigest()
                  for name in names if name.startswith("lib/") and name.endswith("/Yarp.ReverseProxy.dll")}
    return {"path": str(path), "id": meta["id"], "version": meta["version"],
            "sha256": hashlib.sha256(path.read_bytes()).hexdigest(), "assets": assets}

reference = read_package(Path(sys.argv[1]))
candidates = []
for path in Path("artifacts/packages").rglob("*.nupkg"):
    if not path.name.lower().startswith("yarp.reverseproxy.") or path.name.lower().endswith(".symbols.nupkg"):
        continue
    candidate = read_package(path)
    if candidate["id"].lower() == "yarp.reverseproxy":
        candidates.append(candidate)
if len(candidates) != 1:
    raise RuntimeError(f"Expected one core package, found {len(candidates)}: {candidates}")
local = candidates[0]
for kind, pkg in (("official", reference), ("local", local)):
    print(kind, pkg, flush=True)
    if pkg["id"].lower() != "yarp.reverseproxy" or set(pkg["assets"]) != EXPECTED:
        raise RuntimeError(f"{kind}: unexpected core package ID or target assets")
if reference["version"] != "2.3.0":
    raise RuntimeError("Unexpected official package version")
print("Package asset structure: PASS; binary equality is not asserted.", flush=True)
PY
report "Stage 2 exit: 0 (package asset shape only)"
export DOTNET_ROOT="$PWD/.dotnet" PATH="$PWD/.dotnet:$PATH"
run_test() {
  local label="$1" project="$2" status
  report "Stage $label: $project (net8.0)"
  mkdir -p "$work/results/$label"
  if ./.dotnet/dotnet test "$PWD/$project" --configuration Release --framework net8.0 \
    --logger "trx;LogFileName=$label.trx" --results-directory "$work/results/$label" \
    -p:TestTFMs=net8.0 2>&1 | tee "$work/$label.log"; then
    :
  else
    status=$?
    report "Stage $label exit: $status"
    return "$status"
  fi
  python3 - "$work/results/$label/$label.trx" <<'PYTEST'
import sys
import xml.etree.ElementTree as ET

root = ET.parse(sys.argv[1]).getroot()
counters = root.find(".//{*}Counters")
if counters is None:
    raise RuntimeError("Test result has no counters")
values = {key: int(value) for key, value in counters.attrib.items()}
print("Test counters:", values, flush=True)
if values.get("total", 0) < 1 or values.get("executed", 0) < 1:
    raise RuntimeError("No tests executed")
if any(values.get(key, 0) for key in ("failed", "error", "timeout", "aborted")):
    raise RuntimeError("Test result contains failures")
PYTEST
  report "Stage $label exit: 0 (test counters verified)"
}
unit=0
functional=0
run_test 3 test/ReverseProxy.Tests/Yarp.ReverseProxy.Tests.csproj || unit=$?
run_test 4 test/ReverseProxy.FunctionalTests/Yarp.ReverseProxy.FunctionalTests.csproj || functional=$?
git diff --quiet && git diff --cached --quiet || { report "FAIL: tracked upstream source changed"; exit 1; }
report "Tracked source unchanged; unit exit $unit; functional exit $functional"
if [[ "$unit" != 0 || "$functional" != 0 ]]; then exit 1; fi
report "All commands passed. Qualification remains contingent on review of actual test counts, evidence and limitations."
