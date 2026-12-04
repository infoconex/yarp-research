# Experimental readiness — 8A and 8B accepted; 8C gates pending

**As of repository snapshot 78f2bd4c0b954234ead080c1e938f8935d337e91; 2026-12-03 Pacific. No new execution authorization or lab reservation granted.** 8A.2 accepted assessment 50a192796847bdec0e285cc2d1be0f74cebdd802 -> closure 78f2bd4c0b954234ead080c1e938f8935d337e91 verified; see [upstream integration](upstream-validation-reconciliation.md). 8B assessment 1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a -> closure 4ee268fae42f3c2a08feafe8d9a926e879ae98f1 previously verified, all six prerequisite closure pairs recorded in accepted 8B traceability. Historical proposed wording superseded only for accepted specifications; no implied execution.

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
| 8C.1 | S01–S06 (6) | S07–S08 (2) | — | 220 min | 80 GiB | 200 MiB |
| 8C.2 | A01–A05 (5) | A06–A07 (2) | — | 270 min | 100 GiB | 250 MiB |
| 8C.3 | R01–R07 (7) | R09–R10 (2) | R08 (1) | 210 min | 40 GiB | 250 MiB |

Independently counted 25 matrix rows: 18 core, 6 extended, 1 conditional. Group count is not case or repetition count; complete subcase enumeration/variant feasibility must be qualified. Core serial ceiling 700 min (11 h 40 min), 220 GiB traffic, 700 MiB compressed evidence, <=6 GiB raw evidence plus caches, excluding 8A.2. These are accepted upper bounds, not runtime predictions. See [matrix](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/data/experiment-matrix.csv), [resources](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/resources.md), [environment](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/environment.md), [evidence](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/evidence-standards.md). No external provider spending approved; optional infrastructure requires explicit scope/cost/teardown approval. No performance or production guarantees yet.

Both functional lanes pinned: released Yarp.ReverseProxy 2.3.0 net8 asset (4154b6d1eaa0712597e3482f817b400b55268cae) with SDK10.0.100, and unchanged development source 6ec4b30efe64088fc6861da0f27e5e69addc8221 with SDK12.0.100-alpha.1.26555.106; both net10.0 and exact Core/ASP.NET runtime10.0.15, System.IO.Hashing 8.0.0. Full transitive graph remains to be resolved and qualified. Accepted connected prepare/OS-only BuildKit exception and network-none where feasible or dedicated Compose internal:true bridge with no external connectivity, ports or privileges for separate-container scenarios. No relaxation of 8A.2 original isolation/limits.

## Recorded resource release and observed environment

[8A.2 closure](../research/08a-upstream-validation/experiments/cluster-reassignment/closure.md) 78f2bd4c0b954234ead080c1e938f8935d337e91; accepted assessment 50a192796847bdec0e285cc2d1be0f74cebdd802. All 132 repetitions across 44 case/lane combinations completed (54 PASS, 78 FAIL, 0 INCONCLUSIVE/NOT RUN); 24,834 assertions (24,456 PASS, 378 FAIL); 44/44 scenario baseline controls passed in each of two scientific runs. #1750 accounting/telemetry reproduced on both pinned baselines; independent passive-health threshold/availability/period and coupled RoundRobin effects demonstrated. Affinity/authorization/lifecycle are bounded contract characterizations, not blanket defects or security vulnerabilities. See [review](../research/08a-upstream-validation/experiments/cluster-reassignment/execution/20261204T042136569Z-5dc92506/review.md) and [upstream integration](upstream-validation-reconciliation.md).

8A.2 final scoped cleanup/resource release verified from closure (2026-12-04T04:29:30.8524355Z); historical ZIPs, volumes, caches, locks, consumed continuation marker and images retained. Shared engine scheduling reservation released; no fresh live engine inspection, no new reservation or execution authorization. Last observed 8 CPUs / 8168050688 bytes (~7.61 GiB), physical backing free 587690541056 bytes (~547.33 GiB). Full 8C aggregate profile 4 CPU/8 GiB and >=40 GiB physical free; recommended engine >=6 CPU/12 GiB plus host reserve. Last RAM allocation insufficient even before reserve. Recheck actual idle engine, storage and host reserve; owner-approved allocation/alternate host or separately approved bounded small correctness subset if insufficient. No competing experiments on one engine.

| Measure | Last recorded (8A.2 continuation) | 8C full requirement | Disposition |
|---|---|---|---|
| CPU | 8 engine CPUs | 4 aggregate; >=6 engine CPUs recommended | Nominally meets; live reserve unknown |
| RAM | 8168050688 bytes (~7.61 GiB) | 8 GiB aggregate; >=12 GiB engine recommended plus host reserve | **Insufficient at last observed allocation** |
| Physical backing storage | 587690541056 bytes (~547.33 GiB) | >=40 GiB | Last observation sufficient; recheck |
| Prepare | 2 CPUs/4 GiB; 16787 memory.max events, no OOM/kill, 377 throttled periods | Same prepare cap; 40 min incl cold bootstrap | Substantial reclaim pressure; no automatic feasibility |
| Full scientific profile | Not exercised | 4 CPUs/8 GiB, <=512 aggregate PIDs, no extra swap | Not qualified |

Before authorized local work check Compose inventory and running containers, actual engine CPU/RAM/cgroup and host reserve, Docker disk-image location/free physical space, container free storage, retained verified archives, and coordination resource token. Upgrade/resize allocation or use a separately approved suitable engine only after owner confirms host reserve. If full profile insufficient, hold full science and request separate approval of bounded small-correctness subset (2 CPUs/4 GiB, 256 PIDs, >=40 GiB); never extrapolate to full performance or silently shrink core. No host modification performed or approved here.

## Gate register

| Gate | 8C.1 | 8C.2 | 8C.3 |
|---|---|---|---|
| Accepted 8B specification, thresholds, environment and resource profile | Met | Met | Met |
| Explicit owner implementation/qualification authorization | Pending | Pending | Pending |
| Live resource check and coordination token (before local operation) | Pending | Pending | Pending |
| Exact harness/build/lock, controls, isolation and variant/budget qualification | Not run | Not run | Not run |
| Separate owner scientific go/no-go | Pending | Pending | Pending |
| Core scientific results and formal owner acceptance | Not run | Not run | Not run |
| Extended/conditional amendments | Not approved | Not approved | Not approved; R08 evidence prerequisite met, amendment pending |

The 18 core groups have no scientific dependency on other packages. R03 uses accepted 8A.1 as boundary input, not a timer rerun. R08 evidence prerequisite met; keep conditional amendment pending, exclude cluster-only reassignment from core. 8B remains accepted at 1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a, closure 4ee268fae42f3c2a08feafe8d9a926e879ae98f1. 18 core groups S01–S06/A01–A05/R01–R07 eligible for separate implementation/qualification authorization; not authorized by this reconciliation. Each requires verified live resources and exclusive token before local work, actual lock/build/control/isolation/schedule and budget qualification, separate scientific go/no-go, then formal results acceptance. R08's accepted 8A.2 evidence prerequisite is now met; exact amendment and separate authorization remain pending. Core avoids cluster reassignment; do not alter approved cases or thresholds. Extended six groups separately gated. Preferred serial order 8C.1 -> 8C.2 -> 8C.3; scheduling preference only. No fix, upstream submission, production adoption, optional experiments or automatic launch.

All findings repository-derived, not live tests or independent raw artifact review. No host modification, new token or package launched. Final overall Activity 8 closure requires accepted core results or explicit approved disposition, and explicit disposition of optional/conditional scope; 8A integration complete. Existing upstream #3083 draft deferred and #1750 recommendations not authorized for action.
