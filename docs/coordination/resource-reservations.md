# Central experimental resource reservations

**Current status: ACTIVE — 8C.1 qualification only.**

Authoritative central scheduling record for the existing owner workstation. Central coordination alone grants, suspends and releases reservations via non-force expected-HEAD commits. This token is administrative, not a distributed lock or live resource proof. Verify current main and active status before each local session. No competing experimental package on this engine.

| Reservation identifier | Activity | Resource | Status | Allowed scope |
|---|---|---|---|---|
| 8C1-QUAL-20261204-02 | 8C.1 | Existing owner workstation / Docker engine | ACTIVE | Preflight, preparation and qualification only |
| 8C1-QUAL-20261203-01 | 8C.1 | Existing owner workstation / Docker engine | SUSPENDED | None; historical grant, never reuse |

## Fresh grant — 8C1-QUAL-20261204-02

Owner request 2026-12-04 Pacific. Reviewed implementation: `01af8e7c72635326605b73d7744bf556cbb42002`. Grant parent and reviewed request snapshot: `0a6ab2bceee019e0c5a738ab0bf34395f4f48351`. Grant revision is the commit introducing this active row and section; use the exact verified commit in the coordinator handoff. [Fresh request](../research/08c-experiment-execution/streaming/reservation-request.md), [source review](https://github.com/infoconex/yarp-research/blob/01af8e7c72635326605b73d7744bf556cbb42002/docs/research/08c-experiment-execution/streaming/harness/static-review-04.md), [static audit](../research/08c-experiment-execution/streaming/harness/static-audit-04.json), [owner budget acceptance](../research/08c-experiment-execution/streaming/budget-acceptance.md). Review revision is an ancestor of main (behind_by=0); changes since review restricted to 4A and 8C.1 status/request documentation. Compared all five accepted data blob SHAs at e69c8e8f83779ade58f7f0d59a816c305fa53de2 against current tree; all unchanged. Formal budget acceptance 6b01035ef876a3f4136ba995cf572f1a47773fa2 remains controlling. Source-only review completed; no compilation, restore, measured qualification or science. No independent human review claimed.

### Availability and conditions

Complete current tree checked (not truncated), central reservation register showed only suspended historical grant and no active reservation; no sibling 8C execution directory files, and 8A.1/8A.2 documented release. No competing recorded reservation. Administrative exclusive scheduling grant only; actual live engine idleness, host memory reserve, paging, backing/guest storage, cache integrity and under-load feasibility must be freshly verified locally. Earlier preflight is historical. If competing resources or unsafe conditions appear, hold and do not stop unrelated services. No host modifications or additional owner spending.

| Item | Accepted limit |
|---|---|
| Preflight | Fresh read-only inventory and reviewed receipt, archive/backing/guest storage verification, host reserve and safety stop values before phase launch |
| Preparation | 2 CPU / 4 GiB / 256 PIDs / 40 min including cold bootstrap |
| Qualification | 4 CPU / 4 GiB aggregate / <=512 PIDs / 15 min / <=16 GiB traffic / <=256 attempts |
| Swap / backing storage | Zero extra container swap / >=40 GiB physical free |
| Concurrent packages / streams | 1 / <=4 |
| Evidence | <=2 GiB raw / <=200 MiB ZIP |
| Package ceilings (future science separately gated) | 260 GiB / 9000 attempts / 630 min overall, including 550 min science |

Preserve accepted per-role allocations, isolation, pinned source/runtime/graph, fixture/identity and marker controls, approved 18 qualification trials (116 slots, 11345428480 reserved bytes), one-second telemetry, bounded evidence and all original scientific criteria. Qualification allowance is inside package ceilings, not extra. Preserve historical 8A.1/8A.2 and 8C.1 evidence, caches, volumes and images. No prune, volume deletion, hardware/WSL/Docker reconfiguration, upstream action, unapproved implementation, science or other activity. Any source correction affecting granted implementation requires re-review and central binding update before execution; no automatic retries. Follow reviewed preflight receipt freshness and stop conditions. Clean scoped services/network without deleting volumes, export and verify evidence; request central release/suspension on blocker or completion. Exclusivity remains until central recorded disposition; no automatic transfer. Science is NOT authorized; successful qualification, exact owner go/no-go and fresh scientific grant mandatory. 

## Historical suspension — 8C1-QUAL-20261203-01

Owner instruction 2026-12-04 Pacific: suspend pending completion and review of the experimental harness. Verified evidence commit [94d631a3db6157efe4f1425043bb91813101d3c5](https://github.com/infoconex/yarp-research/commit/94d631a3db6157efe4f1425043bb91813101d3c5) on main; read [implementation status](../research/08c-experiment-execution/streaming/implementation-status.md), [qualification status](../research/08c-experiment-execution/streaming/qualification-status.md) and [preflight disposition](../research/08c-experiment-execution/streaming/preflight/readiness-disposition.md). No container/network/volume creation, SDK copy, build, payload traffic, scientific attempts or evidence ZIP. No scoped cleanup required for this activity; no local cleanup performed by coordinator. Retained volumes, images, caches and prior evidence preserved as recorded by owner. Coordinator has not independently inspected live engine. Static schedule and read-only preflight executed; host headroom under load not established. Harness incomplete, not a finding of scientific infeasibility. Suspension removes exclusive scheduling hold immediately; no active reservation. No transfer or grant to another activity.

Repository-only 8C.1 implementation and static review continue under existing owner authorization, within owned directory only. No additional owner-local command, preparation or qualification until complete harness reviewed and a fresh exclusive central reservation is issued with a new identifier; then refresh live preflight and verify reserve, storage and cache. Do not reuse this suspended token, even though the original grant commit remains in history. No science until successful qualification, separate explicit owner scientific approval and applicable science reservation. No change to accepted scope, resource/traffic/time limits, acceptance criteria or any other activity authorization. Record suspension at the commit introducing this section; exact revision supplied in handoff.

## Historical grant — 8C1-QUAL-20261203-01

Owner requested exclusive reservation after accepting 8C.1 workload and budgets. December 3, 2026 Pacific. Grant revision is the commit introducing this record (verified SHA in coordinator handoff); reviewed implementation and grant parent `19f2470741ad3bcfda4a2e70df3f22c1488d52b0`.

- Accepted proposal: [e69c8e8f83779ade58f7f0d59a816c305fa53de2](https://github.com/infoconex/yarp-research/blob/e69c8e8f83779ade58f7f0d59a816c305fa53de2/docs/research/08c-experiment-execution/streaming/budget-proposal.md).
- Formal owner acceptance: [6b01035ef876a3f4136ba995cf572f1a47773fa2](https://github.com/infoconex/yarp-research/commit/6b01035ef876a3f4136ba995cf572f1a47773fa2); [budget acceptance](../research/08c-experiment-execution/streaming/budget-acceptance.md).
- [Reservation request](../research/08c-experiment-execution/streaming/reservation-request.md), [implementation status](../research/08c-experiment-execution/streaming/implementation-status.md), [qualification plan](../research/08c-experiment-execution/streaming/qualification-plan.md), [constrained-resource amendment](8c-constrained-resource-amendment.md).
- Verified proposal -> acceptance -> implementation -> main ancestry, zero behind counts. Accepted group summary and qualification controls reviewed; planned 153 cells, 2028 trials, 7632 science requests, 232926801408 reserved bytes; representative qualification plan 116 attempts / 10.57 GiB. Not measurements. Accepted limits below control.

### Conflict check

Complete main tree at parent (not truncated), central readiness/index/dependencies and ownership rules, both upstream closures and 8C.1 request/status reviewed. No existing central reservation/token/grant record; readiness explicitly records no new token; no sibling 8C execution artifacts or authorization. 8A.1 [closed/released](../research/08a-upstream-validation/experiments/passive-health/closure.md), 8A.2 [closed/released](../research/08a-upstream-validation/experiments/cluster-reassignment/closure.md) with scoped cleanup and retained evidence. No competing recorded experimental reservation. Prior owner idle snapshot is historical. Live engine, unrelated projects/processes cannot be independently inspected by coordinator; fresh owner-local preflight required. If conflict appears hold; do not stop other packages.

### Historical authorized scope and limits (not current authority)

| Item | Limit |
|---|---|
| Initial preflight | Read-only; review actual local native AMD64 Linux engine/cgroup v2, idle containers, backing location/free space, cache integrity and host reserve/commit/paging before starting containers |
| Preparation | 2 CPU / 4 GiB / 256 PIDs / 40 min incl cold bootstrap |
| Full-profile qualification | 4 CPU / 4 GiB aggregate / <=512 PIDs / 15 min / <=16 GiB generated traffic / <=256 attempts |
| Simultaneous packages / streams | 1 / <=4 |
| Extra container swap / physical backing free | zero / >=40 GiB |
| Evidence | <=2 GiB raw / <=200 MiB ZIP |
| Overall accepted package ceilings (future science only after separate approval) | 630 min / 260 GiB / 9000 total attempts; not a qualification allowance |

Accepted per-role qualification allocation: generator .75 CPU/512 MiB/96 PIDs; proxy 2 CPU/2048 MiB/192 PIDs; sinks .75 CPU/1024 MiB/128 PIDs; controller .5 CPU/512 MiB/96 PIDs. Split sinks as accepted, no direct-comparator reallocation. All active roles count. Preserve approved isolation, exact pinned baselines, dependency locks, qualification-only controls, 1-second instrumentation and evidence caps. Reuse verified archives read-only; retain independent state, evidence and caches. No hardware/host/WSL/Docker settings changes, external spend, global prune, volume deletion, product fixes or upstream action.

### Historical stop, release and handoff

8C.1 OPEN, implementation partial, qualification NOT RUN. Initial scripts authored but not executed; no harness readiness claim. Clean fast-forward checkout containing grant; confirm active grant on main; run reviewed read-only inventory first. One local command at a time. Review actual host reserve/backing/cache before capped prepare. Execute only authorized qualification controls, no scientific perturbations/scoring/schedule execution. Stop on conflict, insufficient reserve, invalid controls, pressure invalidating measurement, OOM/kill, missing evidence or exceeded caps. No automatic retries or workload/criteria changes. Stop owned services, scoped Compose down without volume removal, export and verify evidence; request central release/suspension on blocker or qualification completion. Reservation stays exclusive until central release/suspension is committed; no automatic expiry or transfer. Return exact qualification revision, identity/control results, actual caps, measured feasibility, limitations and disposition. Separate explicit owner scientific go/no-go and applicable central science reservation required before science. All S01–S06 science NOT RUN; S07/S08, 8C.2/8C.3 and R08 not authorized. No results acceptance or closure.

## Prior resource dispositions

8A.1 and 8A.2 released as documented. 8C.2/8C.3 no reservation. Prior 8C.1 grant remains suspended; fresh grant 8C1-QUAL-20261204-02 is active for qualification only. Retain required evidence and acceptance references.
