#!/usr/bin/env bash
set -Eeuo pipefail
readonly pin=5debb6f658cd209b36f5d39db15473644c04fea7
root="$(cd "$(dirname "$0")" && pwd)"
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
work="$(mktemp -d "${RUNNER_TEMP:-/tmp}/yarp-container.XXXXXXXX")"
container="yarp-exp05-$$"
image="yarp-exp05:local-$$"
backend_pid=""
cleanup() {
  docker rm -f "$container" >/dev/null 2>&1 || true
  docker image rm "$image" >/dev/null 2>&1 || true
  if [[ -n "$backend_pid" ]]; then kill "$backend_pid" 2>/dev/null || true; fi
  rm -rf -- "$work" || true
}
trap cleanup EXIT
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
cp -R "$root/host" "$work/host"
dotnet restore "$work/host/ProxyHost.csproj" --source "$work/packages" --source https://api.nuget.org/v3/index.json
dotnet publish "$work/host/ProxyHost.csproj" -c Release --no-restore -o "$work/publish"
cp "$root/Dockerfile" "$work/publish/Dockerfile"
docker pull mcr.microsoft.com/dotnet/aspnet:10.0
base="$(docker image inspect --format '{{index .RepoDigests 0}}' mcr.microsoft.com/dotnet/aspnet:10.0)"
[[ "$base" == *@sha256:* ]]
docker build --build-arg "BASE_IMAGE=$base" -t "$image" "$work/publish"
echo "Upstream: $pin"
echo "Base image: $base"
echo "Built image: $(docker image inspect --format '{{.Id}}' "$image")"
sha256sum "$work"/packages/Infoconex.Yarp.ReverseProxy.3.0.0-community.1.nupkg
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
docker run -d --name "$container" --add-host=host.docker.internal:host-gateway \
  -p 127.0.0.1::8080 \
  -e "ReverseProxy__Clusters__backend__Destinations__one__Address=http://host.docker.internal:$port/" "$image"
address="$(docker port "$container" 8080/tcp)"
ready=false
for attempt in {1..60}; do
  if curl -fsS "http://$address/healthz" >/dev/null; then ready=true; break; fi
  sleep 1
done
if [[ "$ready" != true ]]; then docker logs "$container"; exit 1; fi
body="$(curl -fsS "http://$address/api/hello")"
echo "Forwarded response: $body"
[[ "$body" == "backend:/api/hello" ]]
git diff --quiet && git diff --cached --quiet
echo "Container forwarding smoke test passed."
