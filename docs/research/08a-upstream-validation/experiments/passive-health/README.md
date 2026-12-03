# 8A.1 — Passive health reactivation execution preflight

**Status: BLOCKED — all experimental assertions NOT RUN.** Authorization verified; not an experimental result, formal closure or acceptance. Assessment date 2026-12-03.

## Authority and scope
- [Accepted planning revision](https://github.com/infoconex/yarp-research/commit/f10f04cc715b5a4b0db77db598da924c522473db); [owner acceptance and explicit separate execution authorization](https://github.com/infoconex/yarp-research/blob/88032326a9e9f1420a35376e16fba5da670689a0/docs/research/08a-upstream-validation/README.md). GitHub compare verified accepted revision ancestor of inspected main. Approved spec blob 6ef9b32203632d3bf9f4a61d4bcb6a6164dd5a6f.
- [Exact passive-health specification](https://github.com/infoconex/yarp-research/blob/f10f04cc715b5a4b0db77db598da924c522473db/docs/research/08a-upstream-validation/8a-1-passive-health.md) and [common protocol](https://github.com/infoconex/yarp-research/blob/f10f04cc715b5a4b0db77db598da924c522473db/docs/research/08a-upstream-validation/baseline-and-method.md). A3-V1 / A2-V6; [issue #3083](https://github.com/dotnet/yarp/issues/3083).
- Stable tag v2.3.0 resolves to 4154b6d1eaa0712597e3482f817b400b55268cae; development main resolves to 6ec4b30efe64088fc6861da0f27e5e69addc8221. Both match approved refs. Issue #3083 open; PR #3040 remains open draft at unchanged head 71d1ad10bd06d64132795a79ca6eee4afe8f04b3. This is a limited status refresh, not an exhaustive overlap search.

## Blocking preflight
| Requirement | Approved | Observed |
|---|---|---|
| Isolation / OS | Dedicated disposable Ubuntu 24.04.3 LTS VM | Debian 13.3 container |
| RAM | 8 GiB | 4 GiB cgroup ceiling |
| CPU | 4 vCPU | 4 CPU quota |
| Architecture / timezone | x86-64 / UTC | x86-64 / UTC |
| Disk | 25 GiB free | 30G displayed free; exact image not verified |
| SDK | 10.0.100-preview.3.25125.5; 12.0.100-alpha.1.26555.106; 10.0.100 GA | dotnet not found |

Common protocol requires stop if exact environment unavailable; no silent substitution. No approved VM accessible through the current execution session. Docker not on PATH; no remote execution attempted. No SDK installation, restore, build, source modifications, harness creation, test execution, synthetic requests, or upstream contact. No fix designed or implemented.

## Evidence and disposition
- [Preflight observations](preflight.txt) and [manifest](manifest.json).
- [Results inventory](results.csv): 15 scenario groups × two planned lanes × three repetitions = 90 NOT RUN entries; grouped prospective assertions copied from approved traceability, not individual observed results. PH07 unit rows are planned with functional fallback if needed. All four lanes BLOCKED. No pass, fail, reproduction, refutation or inconclusive runtime outcome. Observed fields blank deliberately.
- H1–H5 remain unvalidated; source and reporter evidence in accepted spec are not runtime observations. [Planning timeline SVG](../../assets/passive-sequence.svg) is hypothetical; no measured timeline or raw test logs exist. No harness/config or SHA256SUMS for experimental evidence because execution stopped before creation. Preflight is transcribed command output, not a test log.

## Recovery and handoff
Resume only in the already approved Ubuntu 24.04.3 LTS dedicated disposable VM with 4 vCPU, 8 GiB RAM and 25 GiB free, or obtain explicit owner approval for a changed environment. Verify exact SDKs/runtimes, hashes and restore graph, pinned source, overlap and controls before writing/running test-only harness; preserve approved 90-minute/resource caps and deterministic protocol. If exact versions unavailable, stop affected lanes, do not roll forward. Follow the approved common protocol for results and raw logs. Do not initiate any fix, upstream submission, production work or other experiment.

Multidisciplinary disposition: engineering correctness, routing/availability, SRE reliability, performance, security, infrastructure and maintenance conclusions remain bounded to planning; no independent human review or runtime evidence. No additional scope, thresholds or architectures selected. Only blocker evidence format chosen autonomously. Predecessor source/test evidence inherited through accepted planning; not all predecessor documents reread after stop.

Acceptance requested only for the blocked preflight record, not for successful experimental completion. Keep 8A.1 open/blocked until actual authorized validation or explicit owner disposition. Central coordination owns shared status.
