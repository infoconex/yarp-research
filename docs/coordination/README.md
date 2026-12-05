# Research coordination

**Owner-approved [execution simplification](8c-execution-simplification.md) (2026-12-05):** independently restarted runs have fresh per-run bounds; no historical debits. Routine diagnosed corrections and restarts within standing authorization require no repeated owner or coordinator approval. Preserve exact binding, safety, evidence, and separate science authorization. 8C.1 8C1-QUAL-20261205-06 active for preparation/qualification only; 8C.2/8C.3 remain unauthorized.

**Owner-approved [preparation memory reduction](8c-preparation-memory-amendment.md) (2026-12-04):** 2 CPU/2 GiB/256 PID preparation, no extra swap, for all 8C packages; 4 CPU/4 GiB qualification/science unchanged. 8C.1 2 GiB preparation succeeded; partial qualification inconclusive; 8C1-QUAL-20261205-06 standing preparation/qualification authorized. Science unauthorized.

**Owner-approved [operational timing amendment](8c-operational-timing-amendment.md) (2026-12-04):** operational phase/group/package durations are planning estimates only; cumulative time enforcement removed. Scientific timing criteria, non-time resource limits, safety controls and separate authorization gates remain. Five former 8C.1 tokens retired; 8C1-QUAL-20261205-06 active for preparation/qualification only.

## Project-wide continuous improvement

Owner approved 2026-12-04: [continuous improvement and correction](coordination-rules.md#continuous-improvement-and-correction) applies to all current, previously accepted and future activities. Correct and consolidate canonical research artifacts autonomously within assigned ownership and authorized scope, using Git history rather than redundant versions or routine correction registers. Preserve necessary original scientific evidence; material changes to accepted conclusions, scientific criteria or architectural decisions require owner review and renewed acceptance. The current policy supersedes earlier general routine-preservation instructions, not ownership, specific approvals, scientific specifications, security requirements or execution/resource gates. Read it before resuming any activity or starting a new one.

## Supplementary Activity 4A — closed and integrated 2026-12-04

Activity 4A is CLOSED — owner accepted and centrally integrated. Accepted [assessment 0a6ab2bceee019e0c5a738ab0bf34395f4f48351](https://github.com/infoconex/yarp-research/commit/0a6ab2bceee019e0c5a738ab0bf34395f4f48351); verified [closure 39fda256f78fb5d13093974f49a8edec139f19b8](../research/04a-community-discussions/README.md). All five API-visible categories, 352 discussions, 530 comments and 780 replies, 337 marked answers, 352/352 narrative dispositions. Reconciled with 13 accepted predecessor assessments; no verified contradiction or supersession of accepted findings. See [integrated findings](consolidation.md#activity-4a--accepted-community-discussions-integration). No experiment dependency, new execution authority or resource change.

## Current experimental readiness — 8C.1 standing qualification

**ACTIVE — 8C1-QUAL-20261205-06:** runtime identity remediation reviewed; previous 2 GiB preparation succeeded, stable 9/9 PASS, development startup failure; overall qualification INCONCLUSIVE. Standing preparation/qualification authority; five previous tokens retired. Actual C# compilation and loaded identity probes outstanding. Science NO-GO pending full qualification. See [current reservation](resource-reservations.md).

8C.1 accepted workload remains 153 cells, 2028 variant/lane/repetition trials, 7632 planned science requests, 232926801408 reserved science traffic bytes (216.93 GiB); 260 GiB generated internal traffic, 9000 total attempts, qualification 16 GiB/256 attempts within overall caps, raw <=2 GiB / ZIP <=200 MiB, <=4 streams. Preparation 2 CPU/2 GiB/256 PIDs, qualification/science 4 CPU/4 GiB/<=512 PIDs, zero extra swap, >=40 GiB backing free. Prior duration allocations (630 min overall, 550 min science, S01–S06 30/70/110/215/100/25 min, prepare 40, qualify 15, export/cleanup 25) are planning estimates only; not ceilings or measured runtimes. 8C.2/8C.3 non-time limits unchanged except the preparation memory reduction. Combined former serial allocation 1110 min (18 h 30 min) is planning guidance; 400 GiB traffic and 700 MiB ZIP are sums of independent per-run caps, not lifetime bounds. See [timing amendment](8c-operational-timing-amendment.md).

[8A.2 closure](../research/08a-upstream-validation/experiments/cluster-reassignment/closure.md) 78f2bd4c0b954234ead080c1e938f8935d337e91; accepted assessment 50a192796847bdec0e285cc2d1be0f74cebdd802. All 132 repetitions across 44 case/lane combinations completed (54 PASS, 78 FAIL, 0 INCONCLUSIVE/NOT RUN); 24,834 assertions (24,456 PASS, 378 FAIL); 44/44 scenario baseline controls passed in each of two scientific runs. #1750 accounting/telemetry reproduced on both pinned baselines; independent passive-health threshold/availability/period and coupled RoundRobin effects demonstrated. Affinity/authorization/lifecycle are bounded contract characterizations, not blanket defects or security vulnerabilities. See [review](../research/08a-upstream-validation/experiments/cluster-reassignment/execution/20261204T042136569Z-5dc92506/review.md) and [upstream integration](upstream-validation-reconciliation.md).

8A.2 final resource release recorded; retained evidence/cache. Owner's subsequent host observations show 8 engine CPUs/7.61 GiB, 15.70 GiB physical RAM, 4.85 GiB free, no running containers and 547.29 GiB backing storage free. Owner approved the constrained-resource direction: keep the current workstation and Docker configuration, 2 CPUs/2 GiB preparation (subsequent owner-approved reduction), 4 CPUs/4 GiB aggregate scientific target, one package at a time, >=40 GiB physical free. This supersedes the original 8 GiB aggregate target for initial local qualification only. All 18 core groups, both pinned baselines, workloads, repetitions, scientific controls, thresholds and existing budgets retained except the accepted 8C.1 amendment above. Full feasibility INCONCLUSIVE for 8C.1; 8C.2/8C.3 NOT RUN; 8C.1 reduced-memory preparation succeeded; partial qualification inconclusive; runtime identity remediation reviewed; standing qualification authorization and fresh reviewed preflight required; scientific go/no-go and results acceptance remain separate. Sibling authorization/token pending. No hardware purchase, host/WSL configuration change, smaller scientific scope or extended/conditional execution approved. See [constrained-resource amendment](8c-constrained-resource-amendment.md).

8B remains accepted at 1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a, closure 4ee268fae42f3c2a08feafe8d9a926e879ae98f1. 8C.1 8C1-QUAL-20261205-06 active for standing preparation/qualification; 8C.2/8C.3 separate approval and reservation pending. Each requires verified live resources and exclusive token before local work, actual lock/build/control/isolation/schedule and budget qualification, separate scientific go/no-go, then formal results acceptance. R08's accepted 8A.2 evidence prerequisite is now met; exact amendment and separate authorization remain pending. Core avoids cluster reassignment; do not alter approved cases or thresholds. Extended six groups separately gated. Preferred serial order 8C.1 -> 8C.2 -> 8C.3; scheduling preference only. No fix, upstream submission, production adoption, optional experiments or automatic launch.

See [readiness](experiment-readiness.md). Historical snapshots below do not override this status.

## Historical 8A.1 reconciliation

Community foundation and both environment amendments accepted at 93d06245b93ca56cc6db8d7001a519b7eb83c7db; sequential resumption authorization 63c6f545d8452bf6e2088bcc0b4655a7420fdc6a. **8A.1 CLOSED — owner accepted** at [af939a7fa44de62f4723119f01159439b9a89c57](../research/08a-upstream-validation/experiments/passive-health/closure.md); accepted scientific assessment 09c70d9ba7cff4ef277bfcd615855ea14b126398. 90/90 repetitions completed, 54 case passes and 36 case failures (prospective correctness assertions, not runner failures), all 18 upstream baseline control results passed. #3083 reproduced on both pinned baselines; controlled stale-callback behavior demonstrated. See [scientific review](../research/08a-upstream-validation/experiments/passive-health/execution/20261204T022400710Z-14120431/review.md). Upstream comment draft deferred, not authorized for posting; no fix authorized.

**8A.2 OPEN — already authorized to resume.** The 8A.1 closure records successful service stop and scoped Compose down, resources released, retained evidence/cache preserved. The documented sequential resource-release condition is met; verify live Docker engine has no running experiment containers and sufficient resources before using it. No additional resumption approval required. Actual 8A.2 package implementation, exact build/runner/control qualification and separate scientific results acceptance remain mandatory. No dependence on a successful scientific outcome from 8A.1. No experiments executed by coordination. Earlier hold records below are historical.


Owner approved 2026-12-03: all recommended research plan refinements, repository structure, parallel execution strategy and autonomous research authorization. Separate explicit gates remain for experiments, implementation, architectural commitments, upstream submissions and formal acceptance. Launch each first-wave prompt to start its bounded work. Conditional prompts are not experimental authorization. No remaining activity has been executed by coordination.

- [Consolidation](consolidation.md)
- [Dependencies and execution waves](dependency-matrix.md)
- [Coordination rules](coordination-rules.md)
- [Validation register](validation-register.csv)
- [Dependency diagram](assets/dependencies.svg)

## Standalone prompts

| ID | Prompt | Wave | Prerequisite | Owned directory under docs/research |
|---|---|---|---|---|
| 4A | [GitHub Community Discussions Assessment](prompts/4a.md) | Independent | CLOSED — owner accepted and centrally integrated | `04a-community-discussions/` |
| 5 | [Management interface feasibility](prompts/5.md) | 1 | CLOSED — owner accepted | `05-management-interface/` |
| 6A | [Protocols, routing and streaming](prompts/6a.md) | 1 | CLOSED — owner accepted | `06a-protocols-routing-streaming/` |
| 6B | [Traffic management and admission](prompts/6b.md) | 1 | CLOSED — owner accepted | `06b-traffic-management-admission/` |
| 6C | [Runtime configuration and operations](prompts/6c.md) | 1 | CLOSED — owner accepted | `06c-runtime-configuration-operations/` |
| 7A | [Deployment foundations](prompts/7a.md) | 1 | CLOSED — owner accepted; predecessor reconciliation complete | `07a-deployment-foundations/` |
| 7B | [Enterprise reliability and geographic architecture](prompts/7b.md) | 1 | CLOSED — owner accepted; predecessor reconciliation complete | `07b-enterprise-reliability/` |
| 8A | [Upstream validation planning](prompts/8a.md) | 1 | CLOSED — planning and both accepted packages integrated | `08a-upstream-validation/` |
| 8A.1 | [Passive health validation execution](prompts/8a-1.md) | 2 | CLOSED — owner accepted; resource release recorded | `08a-upstream-validation/experiments/passive-health/` |
| 8A.2 | [Cluster reassignment validation execution](prompts/8a-2.md) | 2 | CLOSED — owner accepted; 132/132 completed; final resource release recorded | `08a-upstream-validation/experiments/cluster-reassignment/` |
| 8B | [Enterprise experiment design](prompts/8b.md) | 2 | CLOSED — owner accepted all three specifications, criteria and environment/resource deltas | `08b-experiment-design/` |
| 8C.1 | [Streaming and classification experiments](prompts/8c-1.md) | 3 | OPEN — timing simplification reviewed; 8C1-QUAL-20261205-06 ACTIVE; full qualification pending; science NOT RUN/not authorized | `08c-experiment-execution/streaming/` |
| 8C.2 | [Admission and isolation experiments](prompts/8c-2.md) | 3 | Specification accepted; implementation/qualification authorization pending; resource token and separate scientific go/no-go required | `08c-experiment-execution/admission/` |
| 8C.3 | [Configuration, health and recovery experiments](prompts/8c-3.md) | 3 | Specification accepted; implementation/qualification authorization pending; resource token and separate scientific go/no-go required; R08 evidence prerequisite met; amendment separately gated | `08c-experiment-execution/recovery/` |

Wave 2 includes independent 8A.1/8A.2 after their own approval and 8B after research acceptance; neither branch waits for the other unless a specific hypothesis requires it. Wave 3 is conditional. Parent activity completion requires coordination reconciliation of accepted child work. No automatic progression or assumed approval.

## Historical shared Docker research lab — execution hold (2026-12-03)

Owner accepted and formally closed the validated [shared foundation](../research/08a-upstream-validation/experiments/labs/README.md). 8A.1 and 8A.2 are OPEN and SUSPENDED pending each experiment-specific Docker amendment acceptance and explicit owner resumption; foundation acceptance is complete. Original planning acceptance and execution authorization are preserved subject to these gates. Foundation local smoke passed; owner authorized amendment preparation only. No YARP-specific experiments. Historical preflight records are unchanged. See [acceptance checklist](../research/08a-upstream-validation/experiments/labs/acceptance.md).

### Environment amendments prepared (2026-12-03)

[Foundation closure](https://github.com/infoconex/yarp-research/commit/09b1ffa0a622ae9c8f54a3e724685e0ec1537bbe) is verified. [Separate Docker proposals](../research/08a-upstream-validation/experiments/labs/amendments/README.md) are ready for owner acceptance; common contract applies to both. Both remain suspended. Recommend sequential 8A.1 then 8A.2 with no overlap; not a dependency on experimental outcome. No toolchain qualification, YARP build or test executed.

## Historical community-friendly lab revision (owner decision f6e369e)

[Portable foundation candidate](../research/08a-upstream-validation/experiments/labs/community/README.md) and [replacement amendment proposals](../research/08a-upstream-validation/experiments/labs/amendments/community-contract.md). 8A.1 paused following its earlier authorized qualification; 8A.2 remains suspended. Both require revised foundation validation/acceptance, individual amendment acceptance and explicit resumption. No YARP tests. Historical evidence unchanged.
