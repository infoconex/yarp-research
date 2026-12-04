# Remaining activity dependencies

## Current experimental readiness — 8B closed; 8C not authorized

[8B formal closure](../research/08b-experiment-design/README.md) 4ee268fae42f3c2a08feafe8d9a926e879ae98f1; exact accepted assessment 1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a. All six predecessor activities 5, 6A–6C, 7A and 7B formally closed (see accepted 8B traceability). 25 groups: 18 core, six extended, one conditional. All 8C groups NOT RUN. Specification, thresholds, resource profiles and environment deltas accepted; **separate explicit implementation/qualification authorization per package and separate scientific go/no-go after successful qualification remain required**, followed by formal results acceptance. Extended groups and conditional R08 require separate amendment approvals; R08 also requires relevant accepted 8A.2 evidence. No automatic 8C launch.

[8A.2](../research/08a-upstream-validation/experiments/cluster-reassignment/README.md) remains OPEN, authorized, with four-lane initial qualification and intermediate unit compilation PASS; all unit/functional candidate methods authored, final build/runtime and case-specific qualification pending. All 17 cases / 44 case-lane combinations / 132 planned repetitions NOT RUN. Latest documented scoped cleanup succeeded, but not final package resource release. Preserve 8A.2 priority on the current owner engine until explicit recorded release; no fresh live host inspection by coordination. Full 8C profile 4 CPUs/8 GiB and >=40 GiB physical free; engine >=6 CPUs/12 GiB recommended plus host reserve. Last observed engine 8 CPUs/8168050688 bytes RAM (~7.61 GiB) is insufficient for full 8 GiB aggregate profile, even before reserve. No concurrent local lab work. Alternate independently approved engine or approved reduced subset only, after verification. See [resource and gate reconciliation](experiment-readiness.md).

Recommended serial order after 8A.2 release: 8C.1, 8C.2, 8C.3; scheduling preference, not scientific dependency. Core S01–S06, A01–A05, R01–R07 do not require 8A.2 scientific results. All gates and scope boundaries preserved. Earlier status/hold paragraphs are historical.

## Historical 8A.1 reconciliation

Community foundation and both environment amendments accepted at 93d06245b93ca56cc6db8d7001a519b7eb83c7db; sequential resumption authorization 63c6f545d8452bf6e2088bcc0b4655a7420fdc6a. **8A.1 CLOSED — owner accepted** at [af939a7fa44de62f4723119f01159439b9a89c57](../research/08a-upstream-validation/experiments/passive-health/closure.md); accepted scientific assessment 09c70d9ba7cff4ef277bfcd615855ea14b126398. 90/90 repetitions completed, 54 case passes and 36 case failures (prospective correctness assertions, not runner failures), all 18 upstream baseline control results passed. #3083 reproduced on both pinned baselines; controlled stale-callback behavior demonstrated. See [scientific review](../research/08a-upstream-validation/experiments/passive-health/execution/20261204T022400710Z-14120431/review.md). Upstream comment draft deferred, not authorized for posting; no fix authorized.

**8A.2 OPEN — already authorized to resume.** The 8A.1 closure records successful service stop and scoped Compose down, resources released, retained evidence/cache preserved. The documented sequential resource-release condition is met; verify live Docker engine has no running experiment containers and sufficient resources before using it. No additional resumption approval required. Actual 8A.2 package implementation, exact build/runner/control qualification and separate scientific results acceptance remain mandatory. No dependence on a successful scientific outcome from 8A.1. No experiments executed by coordination. Earlier hold records below are historical.


![Approved execution dependencies](assets/dependencies.svg)

| ID | Work | Wave | Completion prerequisite | Owned directory |
|---|---|---|---|---|
| 5 | [Management interface feasibility](prompts/5.md) | 1 | CLOSED — owner accepted | `05-management-interface/` |
| 6A | [Protocols, routing and streaming](prompts/6a.md) | 1 | CLOSED — owner accepted | `06a-protocols-routing-streaming/` |
| 6B | [Traffic management and admission](prompts/6b.md) | 1 | CLOSED — owner accepted | `06b-traffic-management-admission/` |
| 6C | [Runtime configuration and operations](prompts/6c.md) | 1 | CLOSED — owner accepted | `06c-runtime-configuration-operations/` |
| 7A | [Deployment foundations](prompts/7a.md) | 1 | CLOSED — owner accepted; predecessor reconciliation complete | `07a-deployment-foundations/` |
| 7B | [Enterprise reliability and geographic architecture](prompts/7b.md) | 1 | CLOSED — owner accepted; predecessor reconciliation complete | `07b-enterprise-reliability/` |
| 8A | [Upstream validation planning](prompts/8a.md) | 1 | CLOSED — planning only; execution integration open | `08a-upstream-validation/` |
| 8A.1 | [Passive health validation execution](prompts/8a-1.md) | 2 | CLOSED — owner accepted; resource release recorded | `08a-upstream-validation/experiments/passive-health/` |
| 8A.2 | [Cluster reassignment validation execution](prompts/8a-2.md) | 2 | OPEN — authorized; initial and unit-build qualification pass; final qualification pending; 132 repetitions NOT RUN | `08a-upstream-validation/experiments/cluster-reassignment/` |
| 8B | [Enterprise experiment design](prompts/8b.md) | 2 | CLOSED — owner accepted all three specifications, criteria and environment/resource deltas | `08b-experiment-design/` |
| 8C.1 | [Streaming and classification experiments](prompts/8c-1.md) | 3 | Specification accepted; implementation/qualification authorization pending; resource token and separate scientific go/no-go required | `08c-experiment-execution/streaming/` |
| 8C.2 | [Admission and isolation experiments](prompts/8c-2.md) | 3 | Specification accepted; implementation/qualification authorization pending; resource token and separate scientific go/no-go required | `08c-experiment-execution/admission/` |
| 8C.3 | [Configuration, health and recovery experiments](prompts/8c-3.md) | 3 | Specification accepted; implementation/qualification authorization pending; resource token and separate scientific go/no-go required; R08 conditional separately gated | `08c-experiment-execution/recovery/` |

Seven first-wave chats can start independently. 7A reconciles relevant 6 findings; 7B must consume accepted 5, 6A–C, 7A before final readiness. 8A planning is independent. Upstream test execution and enterprise design are independent branches, not a mandatory join. 8B needs accepted relevant 5–7; only relevant upstream results are prerequisites if a specific experiment depends on them. Each 8C execution requires accepted specification and explicit owner execution approval. 8C packages can run in parallel if approved environment isolation/resources allow; otherwise document schedule and prevent measurement interference. Parent 6 closes after all three children accepted and reconciled, parent 7 after both, parent 8 after approved package results and integration, or explicit owner deferral/disposition. 5 acceptance separate. No product selection, implementation or submission implied.

**Historical 2026-12-03 execution hold:** 8A.1 and 8A.2 remain open, all assertions NOT RUN. Shared Docker lab [formal acceptance](../research/08a-upstream-validation/experiments/labs/acceptance.md) is complete; accepted package-specific Docker amendments remain mandatory gates. Owner must explicitly resume each; no YARP-specific experiments under foundation authorization. 8B remains independent.

Foundation accepted at 09b1ffa0a622ae9c8f54a3e724685e0ec1537bbe. [8A.1 and 8A.2 amendments](../research/08a-upstream-validation/experiments/labs/amendments/README.md) prepared, pending individual acceptance and explicit resumption; sequential local execution only, unless new approved capacity plan. Exact preflight gates remain.

Community revision f6e369e: both 8A experiment packages require accepted revised portable foundation and package-specific replacement amendments, then explicit resumption and successful qualification. Prior foundation acceptance is historical; no parallel package execution on constrained owner engine.
