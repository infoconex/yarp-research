# 8C — Constrained-resource execution amendment

**Subsequent 8C.1-only owner amendment:** [budget acceptance](../research/08c-experiment-execution/streaming/budget-acceptance.md) at 6b01035ef876a3f4136ba995cf572f1a47773fa2 replaces the 8C.1 workload interpretations and time/traffic/request ceilings documented historically below. [Historical reservation](resource-reservations.md) 8C1-QUAL-20261203-01 was granted at a8e5f0c7527a20ed650e75363e39d12738cffe29 and suspended at a63d9b3383ac73c24e04f27ace0f858ed8ac3b64 pending harness completion and review. Historical 8C1-QUAL-20261204-02 granted at c4678baaa37e82a6c4ea8893a9dea7c5ca7fe12a suspended after failed preparation; corrected implementation 4ea65cb0b6f7d4b433b33e956546d9447c39b5ec and replacement 8C1-QUAL-20261204-03 recorded in [central reservations](resource-reservations.md). Replacement 8C1-QUAL-20261204-03 now suspended per [cumulative budget hold](../research/08c-experiment-execution/streaming/cumulative-budget-hold.md) at 7803fb4407309d7eb01ca6e52b24122ee5fab307. Repository-only enforcement remediation authorized. Prior consumption 278.9211778 s preserved; fresh reviewed revision, new grant and preflight required; no change to aggregate or phase caps. No science authorization. Aggregate resource constraints and scientific requirements preserved; no science or sibling authorization. Exact original amendment remains at b355f9446c86376ee441e87679415c70fea61a53.

**Owner-approved resource direction and aggregate profile; qualification pending. No package implementation or scientific execution authorized.** December 3, 2026 Pacific. Prepared against repository HEAD 5e06235c1efed791460e9e40840e55ad6d6826f8.

## Owner decision and applicability

Owner: "I think we need to just deal with resources available." After proposal to retain current workstation/Docker configuration, prepare a common amendment, retain all 18 core groups and qualify a 4 GiB scientific profile initially, owner replied: "I approve".

The approved direction is to adapt to existing resources instead of requiring a hardware upgrade, other host, or WSL configuration change. Apply the aggregate profile below to initial local qualification of 8C.1, 8C.2 and 8C.3. The role allocation is a concrete initial engineering proposal within the approved envelope, subject to qualification and review; it is not a claim of feasibility or a separately accepted detailed topology. No implied package launch. This document is a central coordination overlay; the immutable accepted 8B assessment 1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a, closure 4ee268fae42f3c2a08feafe8d9a926e879ae98f1, original specifications, matrix, resources, environment, evidence and prior 8A records remain unchanged. Where resource figures differ, the constrained aggregate envelope controls initial local qualification. The original larger profile remains a historical comparison, not the target to require of this host. Any increase or further scope/criteria/budget change requires owner disposition.

## Reference host — owner-reported observations

| Measure | Observed |
|---|---|
| Host logical processors | 12 |
| Physical visible memory | 15.70 GiB |
| Free physical memory at idle-container check | 4.85 GiB |
| Docker engine CPUs | 8 |
| Docker engine reported RAM | 8168050688 bytes (~7.61 GiB) |
| Running containers | None at check |
| Physical backing disk free | 547.29 GiB reported on backing drive |
| WSL configuration | processors=8; no explicit memory override |
| Installed memory | 2 x 8 GiB DDR4-3200; two occupied slots |

Owner-local PowerShell and Docker output supplied in conversation; no independent live inspection. No machine name, serial number, user paths or personal identifiers retained. The process working-set snapshot (including low reported WSL working set) does not measure complete host or VM memory residency; free memory is time-varying. The idle snapshot is not proof that 4 GiB of sustained workload plus overhead can fit without paging or interference. Earlier 8A.2 release verified; earlier preparation experienced substantial cgroup reclaim pressure without OOM. Revalidate at every authorized run.

## Approved constrained aggregate envelope

| Phase | CPU cap | RAM cap | PIDs | Extra container swap | Physical free |
|---|---:|---:|---:|---|---:|
| Connected preparation | 2 | 4 GiB | 256 | 0 | >=40 GiB |
| Core scientific / corresponding full-profile qualification | 4 | 4 GiB | <=512 aggregate | 0 | >=40 GiB |

Only one package on the engine at a time, with one active experimental lane/case/comparison variant at a time, except the simultaneous roles/requests and topology required by the accepted case. No change to within-case concurrency, offered demand, time windows or required replica overlap. All roles including generator, proxies, sinks, controller/collector and any extra experimental service count against aggregate caps. No parallel SDK restore/build and scientific runner. Preserve OS-only BuildKit exception and 40-minute preparation budget; no SDK/restore/build outside capped prepare. Original small-correctness subset profile (2 CPUs/4 GiB, 256 PIDs) remains separately gated, not a substitute for the core profile.

### Candidate per-role allocation (qualify before scientific authorization)

| Role | CPUs | Memory |
|---|---:|---:|
| Generator | 0.75 | 512 MiB |
| Proxy pool aggregate | 2.00 | 2048 MiB |
| Sink pool aggregate | 0.75 | 1024 MiB |
| Controller/collector aggregate | 0.50 | 512 MiB |
| Total | 4.00 | 4096 MiB |

Use standard Compose and hard per-container CPU, memory and memory+swap caps; verify actual effective cgroup limits and inspect records. The single proxy comparison initially receives 2 CPU/2048 MiB; two split proxy containers 1 CPU/1024 MiB each, equal aggregate; preserve equal proxy CPU/memory budgets for paired shared/split comparisons. Subdivide sink/controller roles as needed within aggregate, including overlapping generations. Sum configured limits over all concurrently live experimental containers (including restart/surge/drain overlap) rather than relying on mean usage. Cap PIDs with explicit per-role sum <=512. If a scenario cannot fit the candidate split, propose a justified reallocation inside aggregate envelope before science, retain same budget for paired comparators and both product lanes, and document exact effective settings for go/no-go. Do not co-locate roles or remove container isolation/replicas merely to fit if this changes the hypothesis. No unbounded sidecar, host generator, or external process bypass of resource accounting. No swap relaxation.

## Efficiency and measurement discipline

Use incremental deterministic payload generation, bounded prefix/replay buffers, streaming sink hashes and evidence, bounded telemetry queues, lightweight .NET processes, no payload files/spooling for no-spool comparisons, independent reusable verified archives/locked dependencies. Dispose per-case state/streams, use fresh process/state repetitions and accepted seeded order, serialize lane/variant runs; maintain mandatory simultaneous C1/C4, heavy/light, fairness, coordinated rights, fault interleaving and multi-instance workloads as specified. Keep the exact stable and development pins, SDK/runtime, direct dependency versions and approved isolation/security settings. Dedicated internal Compose bridge only where accepted, no external egress during tests, no published ports, credentials, privileged access or host sockets. Use identical instrumentation and allocations for paired controls/candidates; freeze configuration, GC/runtime settings, role caps, workload enumeration and seeds before scientific execution. If tuning changes comparability or a scientific mechanism, request separate approval rather than changing it silently.

## Preflight and qualification

1. Obtain separate explicit package implementation/qualification authorization. Verify current main, accepted revision/closure, this amendment and predecessor records; restrict writes to owned directory. 8C.1 is the initial preferred package; 8C.2/8C.3 independently qualify even if infrastructure reused.
2. Before any local operation obtain exclusive central resource reservation and verify actual native AMD64 Linux engine, versions/cgroup v2, available physical backing and container space, no competing experimental containers/projects, cache integrity, actual host free/available memory and existing configuration. Record host pressure baseline and reserve rationale; avoid exposing personal process names/paths in public evidence. User-reported idle snapshot alone is insufficient. If reserve cannot be demonstrated, hold local work; no host configuration change, shutdown of other applications or infrastructure purchase implied.
3. Qualify exact image, source, loaded runtime, full graph/locks and approved controls; cold/warm, marker negative and isolation checks as specified. Validate actual concurrent aggregate caps, no extra container swap, PID/cpu limits, per-role memory headroom and controls under representative authorized qualification load, including worst required active topology and transfer/concurrency window. Qualification controls are not scientific repetitions; do not execute scientific perturbations or score scientific results before separate go/no-go. Freeze exact full variant schedule, traffic/request counts, phase/wall/evidence budgets and pairwise resource allocations. Demonstrate that prescribed arrivals can actually be generated without invalid generator starvation, telemetry loss or timing/control artifacts.
4. Monitor per-container memory.current/peak/events (incl OOM/kill and max), swap, CPU throttling, pressure where available, proxy RSS/GC, active streams/queues and generator lag, engine resource headroom and host available memory, commit pressure and paging (owner-local Windows counters or equivalent). Use monotonic timestamps and accepted 1-second sampling plus event invariants; establish bounded host pressure guardrails in qualification report before science. A cgroup max event or throttling alone is not proof of invalid measurement; assess sustained reclaim, paging, control validity and interference with workload/timing. Stop on OOM/kill, loss of evidence, uncontrolled external pressure or invalid controls, inability to maintain accepted offered demand, or exceeded resource/phase/traffic caps. Preserve minimum counterexample, distinguish candidate correctness/performance failure under valid controls from infrastructure-inconclusive conditions. Do not quietly retry, exclude samples, relax thresholds or shrink load. Stop and request disposition if constraints cannot be met.
5. Present qualification evidence, role split/actual caps, complete scenario feasibility, host reserve, measurement boundaries and unresolved blockers for separate owner scientific go/no-go. This amendment does not qualify the profile by itself. Results under 4 GiB are specific to that environment; cannot be represented as results under original 8 GiB profile or production capacity.
6. When science separately authorized, run only approved core groups, preserve exact criteria and repeat counts, export/checksum evidence and scope down without deleting volumes. Release token; retain prior evidence/cache, no global prune. Request formal results acceptance.

## Unchanged scientific and governance limits

S01–S06, A01–A05, R01–R07 (18 core); both exact pinned functional lanes; three fresh repetitions per case/variant/lane as accepted, including required 100 MB/100 MiB/150 MiB transfer cells and offered concurrency/windows, all baseline/negative controls, fixed numeric pass criteria (including latency, throughput ratios, RSS slope, admission/recovery/safety). Existing core time/traffic/request/evidence limits remain: 8C.1 220 min/80 GiB/4000 requests/200 MiB ZIP; 8C.2 270 min/100 GiB/250000 requests/250 MiB ZIP; 8C.3 210 min/40 GiB/120000 requests/250 MiB ZIP; raw evidence <=2 GiB each, all original case/phase ceilings including 40 min prepare and 15 min qualification. No new time, traffic, cost, repetition or failure-injection budget approved. If exact enumeration or representative controls cannot fit accepted budgets, report blocker; no scientific claim of infeasible cells. Extended S07–S08, A06–A07, R09–R10 and conditional R08 remain excluded. 8A.1/8A.2 closed, do not rerun; no fix, upstream action or product/architecture decision. No package launch, token, or scientific approval by this amendment. Qualification required, not performed by coordination.
