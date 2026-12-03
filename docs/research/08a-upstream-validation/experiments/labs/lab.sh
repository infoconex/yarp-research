#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
project=yarp-research-smoke
mkdir -p .lab-state
c(){ docker compose -f compose.yaml -p "$project" "$@"; }
local_context(){
  [[ -z "${DOCKER_HOST:-}" && -z "${DOCKER_CONTEXT:-}" ]] || { echo 'Clear Docker endpoint overrides; select the local context.' >&2; exit 1; }
  endpoint=$(docker context inspect --format '{{.Endpoints.docker.Host}}')
  [[ "$endpoint" == unix:* || "$endpoint" == npipe:* ]]
}
check(){
  local_context
  docker version; docker compose version
  read -r os arch cpu mem < <(docker info --format '{{.OSType}} {{.Architecture}} {{.NCPU}} {{.MemTotal}}')
  # Foundation engine floor, kept in sync with versions.json smoke profile.
  [[ "$os" == linux && ( "$arch" == x86_64 || "$arch" == amd64 ) ]] || { echo 'Linux AMD64 engine required' >&2; exit 1; }
  [[ "$cpu" -ge 2 && "$mem" -ge 2147483648 ]] || { echo "Foundation preflight needs 2 CPUs and 2 GiB usable engine RAM; observed $cpu CPUs and $mem bytes. Experiment limits are separate." >&2; exit 1; }
}
load(){ local_context; export LAB_BASE; LAB_BASE=$(tr -d '\r\n' < .lab-state/base-image.txt); [[ "$LAB_BASE" =~ ^ubuntu@sha256:[a-f0-9]{64}$ ]]; }
export_evidence(){
  id=$(c ps -a -q smoke); [[ -n "$id" ]]
  dest="results/$(date -u +%Y%m%dT%H%M%S)-$$"
  mkdir "$dest"
  docker inspect "$id" > "$dest/container-inspect.json"
  docker version > "$dest/docker-version.txt"
  docker compose version > "$dest/compose-version.txt"
  docker info --format 'OS={{.OSType}} Arch={{.Architecture}} CPUs={{.NCPU}} Memory={{.MemTotal}} Kernel={{.KernelVersion}}' > "$dest/engine.txt"
  docker image inspect "$(docker inspect --format '{{.Image}}' "$id")" > "$dest/image-inspect.json"
  printf '%s\n' "$LAB_BASE" > "$dest/base-image.txt"
  git rev-parse HEAD > "$dest/research-revision.txt"
  git status --porcelain -- . > "$dest/lab-git-status.txt"
  docker logs "$id" > "$dest/container.log" 2>&1
  docker cp "$id:/evidence/." "$dest"
  (cd "$dest"; sha256sum -c SHA256SUMS; find . -maxdepth 1 -type f ! -name EXPORT-SHA256SUMS -print0 | sort -z | xargs -0 sha256sum > EXPORT-SHA256SUMS)
  echo "Evidence: $dest"; cat "$dest/smoke.json"
}
case "${1:-}" in
  check) check;;
  build) check
    if [[ ! -f .lab-state/base-image.txt ]]; then
      docker pull --platform linux/amd64 ubuntu:24.04
      docker image inspect ubuntu:24.04 --format '{{index .RepoDigests 0}}' > .lab-state/base-image.txt
    fi
    load; docker pull --platform linux/amd64 "$LAB_BASE"; c config --quiet; c build smoke
    docker image inspect yarp-research-lab-base:local --format '{{.Id}}' > .lab-state/built-image.txt;;
  run) check; load; [[ "$(docker image inspect yarp-research-lab-base:local --format '{{.Id}}')" == "$(tr -d '\r\n' < .lab-state/built-image.txt)" ]] || { echo 'Base image tag changed; rebuild and review provenance' >&2; exit 1; }; [[ -z "$(c ps -a -q smoke)" ]] || { echo 'Export and clean prior run first' >&2; exit 1; }
    rc=0; c up --no-build --abort-on-container-exit --exit-code-from smoke smoke || rc=$?
    export_evidence; exit "$rc";;
  status) load; c ps -a;;
  report) load; c logs --no-color smoke;;
  export) load; export_evidence;;
  stop) load; c stop smoke;;
  clean) load; c down;;
  *) echo 'Usage: bash lab.sh check|build|run|status|report|export|stop|clean' >&2; exit 2;;
esac

