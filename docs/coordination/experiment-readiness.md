# Experimental readiness — 8A and 8B accepted; 8C gates pending

**As of reviewed snapshot 7803fb4407309d7eb01ca6e52b24122ee5fab307; December 4, 2026 Pacific.** 8A and 8B accepted; 8C.1 corrected compile NOT RUN, cumulative budget enforcement blocker verified; reservation suspended, repository-only remediation authorized. No new local or scientific execution authorized. [Central reservation](resource-reservations.md).

## Accepted research predecessors

| Activity | Accepted assessment | Formal closure |
|---|---|---|
| 5 | [6bae20f2ad622de32c90f89b0d5a70b72aca8bb5](https://github.com/infoconex/yarp-research/commit/6bae20f2ad622de32c90f89b0d5a70b72aca8bb5) | [b7fffb7b5fbfe6f28de7fbf825a38c88453d073c](https://github.com/infoconex/yarp-research/commit/b7fffb7b5fbfe6f28de7fbf825a38c88453d073c) |
| 6A | [bbdd81db7f1b683cc173a88121235e070a3e584d](https://github.com/infoconex/yarp-research/commit/bbdd81db7f1b683cc173a88121235e070a3e584d) | [7b0db6d96f16f28af84c9e0f3bd1451bae622e9c](https://github.com/infoconex/yarp-research/commit/7b0db6d96f16f28af84c9e0f3bd1451bae622e9c) |
| 6B | [cd6a0be1d1bca8f7f56a3b59f3502a3a1600f7f9](https://github.com/infoconex/yarp-research/commit/cd6a0be1d1bca8f7f56a3b59f3502a3a1600f7f9) | [ed0ec7576a5d84b1e5f6cde718eb33f60ea25f07](https://github.com/infoconex/yarp-research/commit/ed0ec7576a5d84b1e5f6cde718eb33f60ea25f07) |
| 6C | [6b02d78a286a7ebc32c7839f14fbfd5b505aa41d](https://github.com/infoconex/yarp-research/commit/6b02d78a286a7ebc32c7839f14fbfd5b505aa41d) | [a1272b552dd9bad6c421ab5b4f0aeb867d018e4b](https://github.com/infoconex/yarp-research/commit/a1272b552dd9bad6c421ab5b4f0aeb867d018e4b) |
| 7A | [36e5717664f91544875e9740db3207df19cd0efe](https://github.com/infoconex/yarp-research/commit/36e5717664f91544875e9740db3207df19cd0efe) | [8bb4de656cc495ad4c5913f8fbb374b1a956b425](https://github.com/infoconex/yarp-research/commit/8bb4de656cc495ad4c5913f8fbb374b1a956b425) |
| 7B | [88032326a9e9f1420a35376e16fba5da670689a0](https://github.com/infoconex/yarp-research/commit/88032326a9e9f1420a35376e16fba5da670689a0) | [2fdd92cc49bfdeb9857b4c1de1976843084a604b](https://github.com/infoconex/yarp-research/commit/2fdd92cc49bfdeb9857b4c1de1976843084a604b) |

Parent 6 and 7 research children accepted and centrally reconciled; no additional architecture/product approval inferred. 8A planning, both experimental packages accepted and centrally reconciled; parent 8A integration complete. 8B accepted and closed. Overall Activity 8 integration open.

## Accepted enterprise program

| Package | Core | Extended | Conditional | Wall ceiling | Traffic ceiling (both legs) | ZIP cap |
|---|---|---|---|---|---|---|
| 8C.1 | S01–S06 (6) | S07–S08 (2) | — | 630 min | 260 GiB | 200 MiB |
| 8C.2 | A01–A05 (5) | A06–A07 (2) | — | 270 min | 100 GiB | 250 MiB |
| 8C.3 | R01–R07 (7) | R09–R10 (2) | R08 (1) | 210 min | 40 GiB | 250 MiB |

Independently counted 25 matrix rows: 18 core, 6 extended, 1 conditional. Group count is not case or repetition count; complete subcase enumeration/variant feasibility must be qualified. Core serial ceiling 1110 min (18 h 30 min), 400 GiB traffic, 700 MiB compressed evidence, <=6 GiB raw evidence plus caches, excluding 8A.2. These are accepted upper bounds, not runtime predictions. See [matrix](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/data/experiment-matrix.csv), [resources](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/resources.md), [environment](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/environment.md), [evidence](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/evidence-standards.md). No external provider spending approved; optional infrastructure requires explicit scope/cost/teardown approval. No performance or production guarantees yet.

Both functional lanes pinned: released Yarp.ReverseProxy 2.3.0 net8 asset (4154b6d1eaa0712597e3482f817b400b55268cae) with SDK10.0.100, and unchanged development source 6ec4b30efe64088fc6861da0f27e5e69addc8221 with SDK12.0.100-alpha.1.26555.106; both net10.0 and exact Core/ASP.NET runtime10.0.15, System.IO.Hashing 8.0.0. Full transitive graph remains to be resolved and qualified. Accepted connected prepare/OS-only BuildKit exception and network-none where feasible or dedicated Compose internal:true bridge with no external connectivity, ports or privileges for separate-container scenarios. No relaxation of 8A.2 original isolation/limits.

8C.1 [accepted workload/budget amendment](../research/08c-experiment-execution/streaming/budget-acceptance.md) supersedes its former workload interpretations and time/traffic/request ceilings: 153 cells, 2028 variant/lane/repetition trials, 7632 planned science requests, 232926801408 reserved science traffic bytes (216.93 GiB); 260 GiB generated internal traffic, 9000 total attempts, 630 min overall wall, 550 min science, S01–S06 ceilings 30/70/110/215/100/25 min. Preparation 40 min, qualification 15 min (16 GiB/256 attempts within overall), export/cleanup/reserve 25 min; raw <=2 GiB / ZIP <=200 MiB; <=4 streams. The 2 CPU/4 GiB/256 PID preparation and 4 CPU/4 GiB/<=512 PID qualification/science profile, zero extra swap, >=40 GiB backing free and scientific requirements remain. 8C.2 and 8C.3 budgets unchanged. Revised combined serial ceilings 1110 min (18 h 30 min), 400 GiB traffic, 700 MiB ZIP; not measured runtimes or authorization.

## Recorded resource release and observed environment

**SUSPENDED — cumulative budget enforcement hold:** [8C1-QUAL-20261204-03](resource-reservations.md). Owner authorized suspension and repository-only remediation on 2026-12-04; [verified assessment](../research/08c-experiment-execution/streaming/cumulative-budget-hold.md) at 7803fb4407309d7eb01ca6e52b24122ee5fab307. Previous grant ed20bc08733dfddb19c821828eccf6f14f8af77b is historical and not executable authority. No new local preflight, preparation, qualification, resource acquisition or generated workload under this grant. Prior failed preparation remains INCONCLUSIVE, 278.9211778 s including cleanup; maximum remaining preparation 2121.0788222 s and overall package 37521.0788222 s, less any other chargeable consumption. No reset or cap transfer. Current controller starts a new 2400 s timer and propagates reset budget to roles; cleanup/inspection NoWatch paths bypass remaining-time checks. Shortening timer alone insufficient. Repository-only implementation and review of cumulative authority/receipt binding, work/cleanup deadlines, fail-closed lifecycle and synthetic regression checks authorized within owned scope. No workstation commands or Docker operations until reviewed revision and fresh exclusive grant; then fresh reviewed preflight and separate phase gates. All three old tokens suspended; no active reservation, no automatic transfer. Preserve accepted workload, pins, criteria, limits, evidence, caches, images and volumes. Corrected compile/qualification NOT RUN; science NOT RUN/not authorized. No new activity.

**Current owner-approved amendment:** [Constrained-resource execution](8c-constrained-resource-amendment.md). Owner approved the constrained-resource direction: keep the current workstation and Docker configuration, 2 CPUs/4 GiB preparation unchanged, 4 CPUs/4 GiB aggregate scientific target, one package at a time, >=40 GiB physical free. This supersedes the original 8 GiB aggregate target for initial local qualification only. All 18 core groups, both pinned baselines, workloads, repetitions, scientific controls, thresholds and existing budgets retained except the accepted 8C.1 budget amendment above. Actual feasibility NOT RUN; package-specific implementation/qualification authorization, live preflight and exclusive token, reviewed role allocation and resource evidence, separate scientific go/no-go, results acceptance still required. No hardware purchase, host/WSL configuration change, smaller scientific scope or extended/conditional execution approved.

[8A.2 closure](../research/08a-upstream-validation/experiments/cluster-reassignment/closure.md) 78f2bd4c0b954234ead080c1e938f8935d337e91; accepted assessment 50a192796847bdec0e285cc2d1be0f74cebdd802. All 132 repetitions across 44 case/lane combinations completed (54 PASS, 78 FAIL, 0 INCONCLUSIVE/NOT RUN); 24,834 assertions (24,456 PASS, 378 FAIL); 44/44 scenario baseline controls passed in each of two scientific runs. #1750 accounting/telemetry reproduced on both pinned baselines; independent passive-health threshold/availability/period and coupled RoundRobin effects demonstrated. Affinity/authorization/lifecycle are bounded contract characterizations, not blanket defects or security vulnerabilities. See [review](../research/08a-upstream-validation/experiments/cluster-reassignment/execution/20261204T042136569Z-5dc92506/review.md) and [upstream integration](upstream-validation-reconciliation.md).

8A.2 final scoped cleanup/resource release verified from closure (2026-12-04T04:29:30.8524355Z); prior evidence/cache preserved. Reservation released. Owner subsequently supplied an idle Docker check, 12 host logical CPUs, 15.70 GiB visible RAM, 4.85 GiB free, engine 8 CPUs/8168050688 bytes, 547.29 GiB backing-drive free; WSL processors=8 with no explicit memory override. No independent live inspection. Constrained profile approved for initial qualification, not proven viable. 8C.1 historical reservation suspended; new qualification reservation active. Earlier inventory is historical; refresh before execution.

| Measure | Latest owner observation | 8C constrained requirement | Disposition |
|---|---|---|---|
| CPU | 8 engine CPUs / 12 host logical processors | 4 aggregate science | Nominally fits; recheck |
| RAM | 7.61 GiB engine / 15.70 GiB host; 4.85 GiB free | 4 GiB aggregate science | Nominal engine fit; host reserve unqualified |
| Backing storage | 547.29 GiB free | >=40 GiB | Last observation sufficient; recheck |
| Preparation | 2 CPU/4 GiB prior reclaim pressure; no OOM | Same cap | Qualification required |
| Scientific profile | Not exercised | 4 CPU/4 GiB, <=512 PIDs, zero extra swap | NOT RUN |
| Running containers | None at recorded historical preflight | Fresh exclusive token and fresh check | No active reservation; local hold |

Before authorized local work follow the [amendment](8c-constrained-resource-amendment.md); verify actual live resources and host reserve, exclusive token, isolation, role allocations, evidence and exact schedule. If constrained profile cannot qualify, stop and obtain disposition; no silent scope/resource changes or host configuration change.

## Gate register

| Gate | 8C.1 | 8C.2 | 8C.3 |
|---|---|---|---|
| Accepted 8B specifications and constrained aggregate resource direction | Met; qualify amendment | Met; qualify amendment | Met; qualify amendment |
| Explicit owner implementation/qualification authorization | Granted at 6b01035ef876a3f4136ba995cf572f1a47773fa2 | Pending | Pending |
| Central token | SUSPENDED 8C1-QUAL-20261204-03; fresh grant required | Not granted | Not granted |
| Live resource check (before preparation/qualification) | Fresh reviewed preflight after new grant required; under-load reserve unverified | Pending | Pending |
| Exact harness/build/lock, controls, isolation and variant/budget qualification | Not run | Not run | Not run |
| Separate owner scientific go/no-go | Pending | Pending | Pending |
| Core scientific results and formal owner acceptance | Not run | Not run | Not run |
| Extended/conditional amendments | Not approved | Not approved | Not approved; R08 evidence prerequisite met, amendment pending |

The 18 core groups have no scientific dependency on other packages. R03 uses accepted 8A.1 as boundary input, not a timer rerun. R08 evidence prerequisite met; keep conditional amendment pending, exclude cluster-only reassignment from core. 8B remains accepted at 1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a, closure 4ee268fae42f3c2a08feafe8d9a926e879ae98f1. 8C.1 repository-only cumulative budget enforcement remediation authorized; all tokens suspended; local operations held until reviewed implementation and fresh grant/preflight. 8C.2/8C.3 remain separately unauthorized. Each requires verified live resources and exclusive token before local work, actual lock/build/control/isolation/schedule and budget qualification, separate scientific go/no-go, then formal results acceptance. R08's accepted 8A.2 evidence prerequisite is now met; exact amendment and separate authorization remain pending. Core avoids cluster reassignment; do not alter approved cases or thresholds. Extended six groups separately gated. Preferred serial order 8C.1 -> 8C.2 -> 8C.3; scheduling preference only. No fix, upstream submission, production adoption, optional experiments or automatic launch.

All findings repository-derived, not live tests or independent raw artifact review. No host modification or local run by coordination; fresh qualification-only token granted. Final overall Activity 8 closure requires accepted core results or explicit approved disposition, and explicit disposition of optional/conditional scope; 8A integration complete. Existing upstream #3083 draft deferred and #1750 recommendations not authorized for action.
