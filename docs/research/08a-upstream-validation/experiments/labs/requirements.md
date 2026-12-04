# Requirements traceability and environment contract

Sources: accepted planning f10f04cc715b5a4b0db77db598da924c522473db ([8A.1](https://github.com/infoconex/yarp-research/blob/f10f04cc715b5a4b0db77db598da924c522473db/docs/research/08a-upstream-validation/8a-1-passive-health.md), [common protocol](https://github.com/infoconex/yarp-research/blob/f10f04cc715b5a4b0db77db598da924c522473db/docs/research/08a-upstream-validation/baseline-and-method.md), [8A.2 handoff at d752135](https://github.com/infoconex/yarp-research/blob/d752135f6ead9f1d3b3e580ffd6535b52c70f594/docs/research/08a-upstream-validation/experiments/cluster-reassignment/docker-environment-handoff.md)). The handoff is a requirement, not an accepted amendment.

| Requirement | Foundation response | Remaining verification |
|---|---|---|
| Linux AMD64 Ubuntu, provenance | immutable locally resolved digest, Ubuntu 24.04, native engine guard, OS/kernel/image evidence | actual point release and Docker host kernel differ from VM; each amendment must explicitly approve |
| Four exact toolchains | versions.json, separate offline toolchain builds from checked archives | availability, official hashes, framework binding and dependencies pending; no fallback |
| Source and runners | no product source in shared image; future isolated detached scratch and test-only diff, pinned scripts VSTest/MTP | each package verifies original source/artifact and restore graph |
| Runtime isolation | non-root, cap-drop ALL, no-new-privileges, network none, no host ports, init, pids cap | smoke checks loopback and limits; exact test processes and per-case state in amendment |
| Resources | foundation engine floor 2 CPUs / 2 GiB; smoke 1 CPU / 512 MiB / no extra swap, free disk >=5 GiB, bounded smoke timeout and cgroup observations | original experiment 4 CPU / 8 GiB / 25 GiB free per package unchanged; limits not reservations, no filesystem quota; qualify configurable per-package allocation, enforce package wall and evidence caps via future runner; serial by default |
| Restore vs runtime | base build uses distro feeds; historical offline archive install; future restore-only isolated workspace then fresh network-none run | trusted NuGet/Arcade/Helix feed allowlist and capture/transfer procedure must be approved per amendment |
| Deterministic time/state | local ephemeral listeners, isolated processes supported | virtual time, barriers, seed 3083/1750, key rings, logs and control assertions remain package responsibilities |
| Evidence | export stopped container via docker cp, local ignored results, hashes and image/host evidence | experiment CSV/JSONL/TRX, traces, per-lane/case/run layout, redaction, evidence caps and failure capture must be designed/accepted separately |
| Security | no credentials, public ports, Docker socket, privileged mode or host mounts in smoke; offline lane installation | trusted downloads; archive provenance independently verified; separate restore egress and no real keys; review exact runtime invocation |

## Experiment environment amendment requirements (proposed, not accepted)
Each package owner must produce an amendment tied to accepted spec, accepted shared foundation revision and actual smoke evidence. Reconcile VM to container, exact Ubuntu point release and kernel/clock implications, native architecture, capacity and limits, lane image identities and archive checksums, trusted restore sources, offline run commands, clean per-scenario process/state, bounded execution and evidence export. Retain all original SDK/runtime/source refs, 4 CPU / 8 GiB / 25 GiB free per package and acceptance criteria; changes require explicit owner approval. The owner-approved foundation resource reduction does not amend either experiment. 8A.1 retains 90 min, 40/30/20 phases, 1000 requests/lane, 4 inflight, 200 MiB compressed evidence; 8A.2 retains 120 min, 40/40/40, 2000 requests/lane, 4 inflight (2 core accounting), 250 MiB evidence. Both 5s gate, 30s case, three fresh repetitions, one infrastructure retry. Do not alter historical preflight evidence.

Proposed workflow for later amendment: obtain verified archives and pinned source using approved trusted network; restore/build in lane-specific disposable non-root workspace with no production credentials, no exposed ports and explicit feed policy; capture exact dependency graph and hashes; transfer only validated workspace/artifacts to a fresh lane process with network none and same resource limits. Verify source tree/selected product DLL/runtime binding, no roll-forward, baseline controls; per-case fresh state and independent local key ring. Record monotonic/virtual clock separately from UTC, redacted evidence and exit status. Generic foundation does not implement this future experiment runner or prove enforcement of its caps. If restore isolation, exact binaries or artifacts cannot be demonstrated, stop.

## Engineering decisions
Compose only for generic infrastructure smoke; no long-lived services needed. Native AMD64 and network-none reduce confounders and external access. A container shares Docker VM kernel; not identical to a dedicated VM. Locally resolved immutable base digest avoids invented registry hashes; mutable apt resolution remains a reproducibility limitation until a qualified image is accepted and retained. Distinct lane images avoid mutable shared SDK directories. Offline archive overlay preserves unversioned SDK host files; full runner/runtime compatibility still needs preflight. No new upstream changes, CI workflows, production software or external infrastructure. Analytical multidisciplinary review only, not independent human verification.


## Foundation resource amendment — 2026-12-03

Owner approved separation of generic smoke and experiment resources after local preflight found 8 CPUs and 8,168,046,592 bytes (~7.61 GiB) of usable engine memory. No build or smoke had run. The old 8 GiB engine floor was an inappropriate carryover from experimental budgets, not a measured smoke requirement. The new smoke limit is 1 CPU / 512 MiB; the engine floor is 2 CPU / 2 GiB to allow small builds and overhead. The coordinator chose a 5 GiB smoke free-storage floor instead of the former 25 GiB experimental floor; actual image/build consumption and resource minima remain unmeasured. Record observed cgroup memory/CPU usage. Do not infer readiness for historical SDK builds or correctness experiments from this pass. Any lower experiment profile is a separately approvable amendment; measure and qualify before adopting, preserve all original criteria until accepted. Both experiments remain suspended.

## Accepted foundation disposition

The foundation passed local Windows Docker Desktop smoke and was formally accepted on 2026-12-03 at implementation revision d6d8009ea0df6bb2181803958daffc53ae691f5a. See [acceptance](acceptance.md) and [validation record](evidence/20261203T234115779Z.md). The old preflight stop above is historical. Owner authorized preparation only of 2 CPU / 4 GiB / 25 GiB sequential experiment profiles; original experiment limits remain controlling until the applicable amendment is explicitly accepted. No YARP execution authorized by this decision.

Both separate proposals are now prepared in [amendments/](amendments/README.md); the common qualification contract is included in each. Reduced profiles, toolchains and exact runners remain unqualified. Do not treat proposed settings as approved execution limits.

## Community reproducibility change

Owner direction [f6e369e](https://github.com/infoconex/yarp-research/commit/f6e369e4267b9fcc521d1955bf522bb63cf14d10): proposed [portable contract delta](amendments/community-contract.md) explicitly changes connected egress and generic OS BuildKit bootstrap enforcement; exact scientific requirements preserved. Prior contract acceptance/evidence is historical, not authorization for new workflow. Revised foundation local validation and exact owner acceptance pending.

## Current community acceptance

Owner accepted the revised foundation, common contract and both amendments at 93d06245b93ca56cc6db8d7001a519b7eb83c7db; [record](community/acceptance.md), [evidence](community/validation.md). Both explicit resumption authorizations recorded; 8A.2 conditional on 8A.1 releasing resources. Prior requirements remain historical except accepted explicit delta. No YARP assertions performed.
