# Community Docker lab (accepted infrastructure foundation)

This is the replacement foundation proposed under [owner decision f6e369e](https://github.com/infoconex/yarp-research/commit/f6e369e4267b9fcc521d1955bf522bb63cf14d10). It does not implement or run YARP experimental cases. Foundation and both amendments accepted at exact revision 93d06245b93ca56cc6db8d7001a519b7eb83c7db; 8A.1 authorized now and 8A.2 authorized after 8A.1 releases resources. See [formal acceptance](acceptance.md). The historical foundation and qualification files remain intact.

## Run from a clean checkout

Requires native AMD64 Linux containers, Docker Engine 24+ / Compose v2.24+ (proposed minimum, not tested across matrix), cgroup v2, 2 CPU and 4 GiB service capacity plus engine overhead (recommend >=6 GiB engine RAM), >=25 GiB real free Docker backing storage and container storage, public HTTPS access to Ubuntu/Microsoft. Windows Docker Desktop, Linux Docker are candidates; ARM emulation is not qualified. Check actual engine architecture and physical backing storage; container filesystem free is not proof of physical free space. No host .NET or pre-existing lab image.

From this directory run:
```sh
docker compose up --build --force-recreate --exit-code-from prepare prepare
docker compose up --no-build --force-recreate --exit-code-from runner runner
docker compose cp runner:/evidence/. ./results/
```
Stop after any failed phase. The two commands are intentional: no accidental concurrent connected and offline processes; selected service exit status propagates. Both services use same built image and project-scoped named volumes. Runner profile prevents plain up from executing offline stage concurrently. Only successful preparation yields a one-use marker. Logs, JSON and SHA256SUMS are automatically persisted in the evidence volume even without export; cp makes a local copy for review. Named volumes avoid host UID/ACL setup. On preparation failure copy from prepare instead; on forced kill/daemon loss partial logs may exist without final manifest, never PASS. Do not use down -v before export; normal down retains volumes.

## Clean-checkout validation (no YARP)

Use a new checkout and unused project name; run `docker compose -p yarp-community-cold build --no-cache prepare`, then both commands above with `-p yarp-community-cold` before up (omit --build on the first up for the explicitly built image). This prevents reuse of lab layers and lab cache volumes; Docker may already have the pinned public base blob, which is fine. Never globally prune. Capture terminal build time/output, `docker version`, `docker compose version`, `docker info --format '{{.OSType}} {{.Architecture}} {{.NCPU}} {{.MemTotal}}'`, and `docker compose -p yarp-community-cold ps -a`; inspect actual prepare/runner IDs with `docker inspect` and their image with `docker image inspect`. No Docker socket is mounted; host metadata is not available from container. Export with same project name. Verify SHA256SUMS using sha256sum or Get-FileHash. Verify actual image ID, resource caps, no host mounts except project volumes, network none for runner, no OOM/timeout and all four actual framework paths. Confirm physical storage on Docker backing drive.

Warm: repeat prepare and runner in same project, expect five CACHE VERIFIED records, four matching bindings, a new run directory. Cold download uses all five exact Microsoft archives; each cached archive is rehashed before use. Optional local import is not required; copy archives into a stopped project's cache volume only if desired, rehash automatically; no manual import workflow needed. Negative: run prepare again, then `docker compose -p yarp-community-cold run --rm runner fail`; expect nonzero and fail.json plus checksums in shared volume; copy from stopped prepare service. No marker remains for another runner. Also try runner without preparation (nonzero). Export evidence before `docker compose -p yarp-community-cold down`; verify local copies survive. Do not remove volumes unless explicitly discarding that project's cache/evidence. No concurrent projects on the same limited engine.

## Design and limits

Pinned Ubuntu digest; connected OS bootstrap in BuildKit installs distro tools, records inventory, **not constrained by service limits**. This is a proposed explicit exception for base OS image construction only, not SDK/source/package build. Capture bootstrap wall time; for official experimental accounting include cold bootstrap time in existing restore/build and aggregate budget (no hidden setup). All SDK acquisition/extraction and generic probes run inside 2 CPU/4 GiB/no extra swap/256 pid services. Cache is a named volume of SHA-512 verified archives; fresh extracted lane workspace each preparation. SDK inventory and actual runtime paths checked offline with tiny non-YARP compiler probe, no NuGet required. SDKs are historical, use only for research. No credentials, host source mounts, public ports, Docker socket or privilege.

Connected preparation has ordinary Docker egress, not an allowlist; fixed HTTPS URLs and expected hashes constrain accepted bytes but not outbound destinations. Explicit owner acceptance of this changed risk boundary is required. APT resolution can change; derived image identity and package inventory are evidence, not bit-identical guarantee. The shared source_inputs.py helper can acquire exact detached source and record actual dependency graph hashes after a package-specific restore; it is not invoked during smoke and has not been executed here. No automated upstream dependency restore yet: package chats must add their own pinned source retrieval/restore/build and test harness after approval, using the same capped preparation and offline runner separation; full dependency graph and hashes must be preserved. This infrastructure-only smoke must never be described as an experiment result.

Status: local cold/warm/negative qualification complete, owner accepted; see [validation](validation.md). Docker unavailable to coordinator; owner ran locally. See [portable amendment](../amendments/community-contract.md).


Package directories include this infrastructure-only Compose definition; their community-run.md explains the current boundary. A package owner replaces the phase commands when its approved experimental harness exists. No dependency graph lock is invented in advance.

The accepted executable foundation remains at the validated revision. Do not repeat generic qualification unnecessarily. Retain the historical cache/evidence; actual package harness and qualification still required.
