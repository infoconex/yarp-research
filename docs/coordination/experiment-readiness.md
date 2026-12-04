# Experimental readiness — 8B acceptance reconciliation

**As of repository snapshot 4cb2ccb9e4736bdd4151732273757f0fca80ee42; 2026-12-03 Pacific. No new execution authorization or lab reservation granted.** Verified 8B assessment 1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a -> closure 4ee268fae42f3c2a08feafe8d9a926e879ae98f1 -> snapshot ancestry (compare: behind_by=0), and controlling README/acceptance diff. Closure changes only README and acceptance checklist; exact accepted specification content at pinned assessment is controlling. All six predecessor acceptance/closure pairs already verified in [accepted 8B traceability](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/traceability.md); individual owner closure records are authoritative. Historical pending/proposed wording is superseded only for accepted specifications, not execution.

## Accepted research predecessors

| Activity | Accepted assessment | Formal closure |
|---|---|---|
| 5 | [6bae20f2ad622de32c90f89b0d5a70b72aca8bb5](https://github.com/infoconex/yarp-research/commit/6bae20f2ad622de32c90f89b0d5a70b72aca8bb5) | [b7fffb7b5fbfe6f28de7fbf825a38c88453d073c](https://github.com/infoconex/yarp-research/commit/b7fffb7b5fbfe6f28de7fbf825a38c88453d073c) |
| 6A | [bbdd81db7f1b683cc173a88121235e070a3e584d](https://github.com/infoconex/yarp-research/commit/bbdd81db7f1b683cc173a88121235e070a3e584d) | [7b0db6d96f16f28af84c9e0f3bd1451bae622e9c](https://github.com/infoconex/yarp-research/commit/7b0db6d96f16f28af84c9e0f3bd1451bae622e9c) |
| 6B | [cd6a0be1d1bca8f7f56a3b59f3502a3a1600f7f9](https://github.com/infoconex/yarp-research/commit/cd6a0be1d1bca8f7f56a3b59f3502a3a1600f7f9) | [ed0ec7576a5d84b1e5f6cde718eb33f60ea25f07](https://github.com/infoconex/yarp-research/commit/ed0ec7576a5d84b1e5f6cde718eb33f60ea25f07) |
| 6C | [6b02d78a286a7ebc32c7839f14fbfd5b505aa41d](https://github.com/infoconex/yarp-research/commit/6b02d78a286a7ebc32c7839f14fbfd5b505aa41d) | [a1272b552dd9bad6c421ab5b4f0aeb867d018e4b](https://github.com/infoconex/yarp-research/commit/a1272b552dd9bad6c421ab5b4f0aeb867d018e4b) |
| 7A | [36e5717664f91544875e9740db3207df19cd0efe](https://github.com/infoconex/yarp-research/commit/36e5717664f91544875e9740db3207df19cd0efe) | [8bb4de656cc495ad4c5913f8fbb374b1a956b425](https://github.com/infoconex/yarp-research/commit/8bb4de656cc495ad4c5913f8fbb374b1a956b425) |
| 7B | [88032326a9e9f1420a35376e16fba5da670689a0](https://github.com/infoconex/yarp-research/commit/88032326a9e9f1420a35376e16fba5da670689a0) | [2fdd92cc49bfdeb9857b4c1de1976843084a604b](https://github.com/infoconex/yarp-research/commit/2fdd92cc49bfdeb9857b4c1de1976843084a604b) |

Parent 6 and 7 research children accepted and centrally reconciled; no additional architecture/product approval inferred. 8A planning and 8A.1 accepted; 8A experimental integration still open pending 8A.2 disposition. 8B accepted and closed. Overall Activity 8 integration open.

## Accepted enterprise program

| Package | Core | Extended | Conditional | Wall ceiling | Traffic ceiling (both legs) | ZIP cap |
|---|---|---|---|---|---|---|
| 8C.1 | S01–S06 (6) | S07–S08 (2) | — | 220 min | 80 GiB | 200 MiB |
| 8C.2 | A01–A05 (5) | A06–A07 (2) | — | 270 min | 100 GiB | 250 MiB |
| 8C.3 | R01–R07 (7) | R09–R10 (2) | R08 (1) | 210 min | 40 GiB | 250 MiB |

Independently counted 25 matrix rows: 18 core, 6 extended, 1 conditional. Group count is not case or repetition count; complete subcase enumeration/variant feasibility must be qualified. Core serial ceiling 700 min (11 h 40 min), 220 GiB traffic, 700 MiB compressed evidence, <=6 GiB raw evidence plus caches, excluding 8A.2. These are accepted upper bounds, not runtime predictions. See [matrix](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/data/experiment-matrix.csv), [resources](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/resources.md), [environment](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/environment.md), [evidence](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/evidence-standards.md). No external provider spending approved; optional infrastructure requires explicit scope/cost/teardown approval. No performance or production guarantees yet.

Both functional lanes pinned: released Yarp.ReverseProxy 2.3.0 net8 asset (4154b6d1eaa0712597e3482f817b400b55268cae) with SDK10.0.100, and unchanged development source 6ec4b30efe64088fc6861da0f27e5e69addc8221 with SDK12.0.100-alpha.1.26555.106; both net10.0 and exact Core/ASP.NET runtime10.0.15, System.IO.Hashing 8.0.0. Full transitive graph remains to be resolved and qualified. Accepted connected prepare/OS-only BuildKit exception and network-none where feasible or dedicated Compose internal:true bridge with no external connectivity, ports or privileges for separate-container scenarios. No relaxation of 8A.2 original isolation/limits.

## Current 8A.2 reservation and observed environment

At snapshot 4cb2ccb9e4736bdd4151732273757f0fca80ee42, [8A.2 README](../research/08a-upstream-validation/experiments/cluster-reassignment/README.md) records OPEN, all unit and functional candidate methods authored; initial exact four-lane builds/identities and native controls PASS, unit candidate compilation PASS on both versions, final build/runtime and case-specific controls pending. 17 cases, 44 applicable case/lane combinations, 132 planned repetitions NOT RUN. No #1750 result or scientific acceptance. [Initial qualification](../research/08a-upstream-validation/experiments/cluster-reassignment/qualification/initial-20261204T025605920Z-1a758db7.md) and [latest unit build qualification](../research/08a-upstream-validation/experiments/cluster-reassignment/qualification/unit-build-20261204T031213358Z-2535da77.md): verified archive reuse, exact graph at intermediate build, 10 named native controls pass, two native identities pass; latest scoped down exit 0 removed both service containers and project network, preserved state/cache/evidence. That is **interim cleanup**, not final resource release or current live engine availability. Coordination cannot inspect owner engine. Keep current local experiment scheduling reservation with 8A.2 until it records resource release. Do not stop it or prune volumes. No other local lab may start on the same engine; if separately approved independent engine, verify resources and lack of shared measurement interference.

| Measure | Last recorded (8A.2 unit-build qualification) | 8C full requirement | Disposition |
|---|---|---|---|
| CPU | 8 engine CPUs | 4 aggregate; >=6 engine CPUs recommended | Nominally meets; live reserve unknown |
| RAM | 8168050688 bytes (~7.61 GiB) | 8 GiB aggregate; >=12 GiB engine recommended plus host reserve | **Insufficient at last observed allocation** |
| Physical backing storage | 589356822528 bytes (~548.91 GiB) | >=40 GiB | Last observation sufficient; recheck |
| Prepare | 2 CPUs/4 GiB; 17146 memory.max events, no OOM/kill, 199 throttled periods | Same prepare cap; 40 min incl cold bootstrap | Feasibility not automatically inherited |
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
| Extended/conditional amendments | Not approved | Not approved | Not approved; R08 also needs accepted relevant 8A.2 results |

The 18 core groups have no scientific dependency on 8A.2 or other 8C packages. R03 uses accepted 8A.1 counterexample as input to independent eligibility, not timer reproduction or fix. R08 only needs relevant accepted 8A.2 findings and separate amendment; if findings are ambiguous or unsupported, exclude reassignment. Preserve R08 hold without blocking unrelated core. Recommended sequence on one engine after recorded 8A.2 release: 8C.1 -> 8C.2 -> 8C.3, subject to independent authorization, actual capacity and separate qualification/go-no-go/acceptance. Separate engine option requires separate resource approval. Implementation can be separately authorized before engine release for bounded non-local work only if owner explicitly authorizes that split; current request does not authorize it. No package launched. No changes to accepted specifications, thresholds, experiment cases, or owner gates.

All findings are repository-derived, not live tests or independent artifact reruns. Existing upstream #3083 comment remains deferred; no fix, production commitment or upstream action. Final 8A integration and overall 8 closure require accepted results or explicit approved disposition.
