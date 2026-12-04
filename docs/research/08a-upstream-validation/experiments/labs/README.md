# Shared Docker Research Lab Foundation

**Current direction:** [community Compose replacement](community/README.md) is locally validated and formally accepted as an infrastructure-only foundation. [Current acceptance and sequential resumption](community/acceptance.md). [Accepted portable amendments at recorded revision](amendments/community-contract.md). The historical accepted foundation below remains preserved; do not use it to resume either experiment under the replacement workflow.

**Foundation complete — locally validated and formally owner-accepted 2026-12-03 at implementation revision d6d8009ea0df6bb2181803958daffc53ae691f5a.** See [formal acceptance](acceptance.md) and [sanitized validation record](evidence/20261203T234115779Z.md). Both 8A.1 and 8A.2 are suspended, open, and all experimental assertions remain NOT RUN. This directory is centrally owned; it is not an experiment harness. The approved planning revision f10f04cc715b5a4b0db77db598da924c522473db and both experiment directories remain unchanged. See [requirements and amendment gates](requirements.md).

## Local smoke — Windows Docker Desktop (PowerShell)

Use Linux containers on a native AMD64 host and a local Docker Desktop context. The foundation check requires at least 2 CPUs and 2 GiB usable engine memory for the small image build and smoke; allow additional host overhead. The smoke itself is limited to 1 CPU and 512 MiB with no additional swap, and checks at least 5 GiB free Docker storage. These are conservative proposed foundation settings, not measured minima. Build and SDK provisioning are not capped by the smoke container limits. The previously approved experiment budgets (4 CPU, 8 GiB and 25 GiB free per package) are unchanged and require separate qualification/approval before resumption. Run one experiment package at a time unless independent capacity is verified. From the research repository root with a clean working tree:
```powershell
git pull --ff-only
Set-Location docs/research/08a-upstream-validation/experiments/labs
powershell -NoProfile -ExecutionPolicy Bypass -File .\lab.ps1 check
powershell -NoProfile -ExecutionPolicy Bypass -File .\lab.ps1 build
powershell -NoProfile -ExecutionPolicy Bypass -File .\lab.ps1 run
```
Stop if any command fails. Bypass applies to that process only; inspect scripts before running. Build pulls Ubuntu 24.04 AMD64, records immutable repository digest in ignored .lab-state/base-image.txt, and installs distro dependencies using Ubuntu package repositories. Build records the resulting image ID and run refuses a changed image tag. Rebuild reuses the recorded base digest; apt package resolution can vary, so capture resulting image ID and package inventory; this is not bit-for-bit reproducible yet. Do not delete the digest lock to silently change environment. Docker Desktop resources are limits, not dedicated reservations. Disk check is free space, not quota. For the smoke, no .NET download or YARP checkout/build/restore/test is performed.

Expected: exit 0 and smoke.json status PASS, 15 named checks including OS/architecture, user, capabilities, no-new-privileges, UTC, CPU/memory/swap, free storage, loopback-only interface, no IPv4 default route, local ephemeral HTTP, completion and durable evidence (actual checklist in script). No outbound runtime connection, public port, Docker socket or bind mount. The JSON also records available cgroup memory peak/current, memory events and CPU statistics as observations, not acceptance thresholds or evidence of experiment capacity. A failed or timed-out run must remain failed; evidence is exported before cleanup when available. Do not claim a pass based on container creation alone.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\lab.ps1 status
powershell -NoProfile -ExecutionPolicy Bypass -File .\lab.ps1 report
# Optional: export again to a new results directory.
powershell -NoProfile -ExecutionPolicy Bypass -File .\lab.ps1 export
# After evidence is reviewed and preserved:
powershell -NoProfile -ExecutionPolicy Bypass -File .\lab.ps1 clean
```
Return the results/<UTC-run>/smoke.json, engine.txt, base-image.txt, research-revision.txt, container-inspect.json, image-inspect.json, container.log and both checksum files (or zip the complete run directory locally). Review before sharing. No automatic commit. Clean only removes the fixed smoke Compose project's containers; no global prune, volumes or other labs touched. Stop is available for interruption. If run/export fails, use status/report and preserve available artifacts before clean. Native Linux Bash equivalent: bash lab.sh check, build, run, status, report, export, stop, clean (one invocation per command; requires GNU coreutils, Git and Compose). Bash on Windows not qualified.

## Future lane qualification (not part of smoke; only after accepted environment amendment and authorization)

[versions.json](versions.json) separates the smoke profile from all four exact lanes and unchanged experiment budgets. Future package runners must consume an explicitly accepted per-package environment profile; reduced experiment allocations (such as 2–4 GiB) are proposals only, not authorization. [Toolchain inputs](toolchains/README.md) documents separately acquired hash-verified archives. Offline toolchain build example from this directory, only after acceptance:
```powershell
docker build --network none --platform linux/amd64 --build-context artifacts=./toolchains/S-unit --build-arg LANE=S-unit -f Dockerfile.toolchain -t yarp-research-lab-s-unit:local .
```
Use separate lane tags, input locks and clean containers for all four lanes. Record exact foundation image ID and verify the local base tag has not changed before building; retain the lane image ID. Historical archive availability, actual SDK execution, framework binding, Arcade/Helix and restore dependencies remain unverified. Do not substitute. No YARP-related harness is provided or executed by the foundation.

## Acceptance

Foundation implementation -> local smoke evidence -> owner acceptance -> separate experiment-specific Docker environment amendments (accepted by owner) -> explicit owner resumption -> full exact lane preflight -> authorized experiment. No gate bypass. [Requirements](requirements.md) and [acceptance checklist](acceptance.md) control the handoff.


## Proposed experiment amendments

Owner authorized preparation only. See [amendment index](amendments/README.md), [8A.1](amendments/8a-1.md), [8A.2](amendments/8a-2.md) and [common contract](amendments/common-contract.md). Both await separate acceptance; no experiment work authorized by this preparation.

**Current disposition:** community foundation closed; 8A.1 authorized to resume, 8A.2 authorized after resource release; YARP package qualification and result acceptance remain outstanding. Historical acceptance and proposed text below do not override this record.
