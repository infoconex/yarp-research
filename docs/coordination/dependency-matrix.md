# Remaining activity dependencies

## Current 8A execution disposition — community foundation accepted

[Formal acceptance and explicit sequential resumption](../research/08a-upstream-validation/experiments/labs/community/acceptance.md); accepted baseline 93d06245b93ca56cc6db8d7001a519b7eb83c7db. Foundation closed, both amendments/common delta accepted. 8A.1 OPEN and authorized to resume now; 8A.2 OPEN and authorized after 8A.1 releases local resources (no dependency on 8A.1 result). Package-specific implementation and exact restore/build/control qualification remain required; no experiments executed in coordination. Historical execution holds below are superseded only to this extent.


![Approved execution dependencies](assets/dependencies.svg)

| ID | Work | Wave | Completion prerequisite | Owned directory |
|---|---|---|---|---|
| 5 | [Management interface feasibility](prompts/5.md) | 1 | A1–4 accepted; no future predecessor | `05-management-interface/` |
| 6A | [Protocols, routing and streaming](prompts/6a.md) | 1 | A1–4 accepted | `06a-protocols-routing-streaming/` |
| 6B | [Traffic management and admission](prompts/6b.md) | 1 | A1–4 accepted | `06b-traffic-management-admission/` |
| 6C | [Runtime configuration and operations](prompts/6c.md) | 1 | A1–4 accepted | `06c-runtime-configuration-operations/` |
| 7A | [Deployment foundations](prompts/7a.md) | 1 | A1–4 accepted; reconcile relevant 6A–6C accepted findings before final disposition; independent initial research | `07a-deployment-foundations/` |
| 7B | [Enterprise reliability and geographic architecture](prompts/7b.md) | 1 | Independent initial research; final assessment requires accepted 5, 6A, 6B, 6C, 7A | `07b-enterprise-reliability/` |
| 8A | [Upstream validation planning](prompts/8a.md) | 1 | A2–3 accepted; planning only; execution needs owner-approved specifications | `08a-upstream-validation/` |
| 8A.1 | [Passive health validation execution](prompts/8a-1.md) | 2 | Accepted specification and community amendment; resumption authorized; successful package qualification before tests | `08a-upstream-validation/experiments/passive-health/` |
| 8A.2 | [Cluster reassignment validation execution](prompts/8a-2.md) | 2 | Accepted specification and community amendment; resumption authorized after 8A.1 resource release; successful package qualification before tests | `08a-upstream-validation/experiments/cluster-reassignment/` |
| 8B | [Enterprise experiment design](prompts/8b.md) | 2 | Accepted 5, 6A–6C, 7A, 7B; independent upstream test outcomes optional unless directly required | `08b-experiment-design/` |
| 8C.1 | [Streaming and classification experiments](prompts/8c-1.md) | 3 | Accepted 8B specification for 8C.1 AND explicit owner execution approval; verify relevant 6A closure | `08c-experiment-execution/streaming/` |
| 8C.2 | [Admission and isolation experiments](prompts/8c-2.md) | 3 | Accepted 8B specification for 8C.2 AND explicit owner execution approval; verify relevant 6B/7A/7B closures | `08c-experiment-execution/admission/` |
| 8C.3 | [Configuration, health and recovery experiments](prompts/8c-3.md) | 3 | Accepted 8B specification for 8C.3 AND explicit owner execution approval; verify relevant 5/6C/7A/7B closures | `08c-experiment-execution/recovery/` |

Seven first-wave chats can start independently. 7A reconciles relevant 6 findings; 7B must consume accepted 5, 6A–C, 7A before final readiness. 8A planning is independent. Upstream test execution and enterprise design are independent branches, not a mandatory join. 8B needs accepted relevant 5–7; only relevant upstream results are prerequisites if a specific experiment depends on them. Each 8C execution requires accepted specification and explicit owner execution approval. 8C packages can run in parallel if approved environment isolation/resources allow; otherwise document schedule and prevent measurement interference. Parent 6 closes after all three children accepted and reconciled, parent 7 after both, parent 8 after approved package results and integration, or explicit owner deferral/disposition. 5 acceptance separate. No product selection, implementation or submission implied.

**2026-12-03 execution hold:** 8A.1 and 8A.2 remain open, all assertions NOT RUN. Shared Docker lab [formal acceptance](../research/08a-upstream-validation/experiments/labs/acceptance.md) is complete; accepted package-specific Docker amendments remain mandatory gates. Owner must explicitly resume each; no YARP-specific experiments under foundation authorization. 8B remains independent.

Foundation accepted at 09b1ffa0a622ae9c8f54a3e724685e0ec1537bbe. [8A.1 and 8A.2 amendments](../research/08a-upstream-validation/experiments/labs/amendments/README.md) prepared, pending individual acceptance and explicit resumption; sequential local execution only, unless new approved capacity plan. Exact preflight gates remain.

Community revision f6e369e: both 8A experiment packages require accepted revised portable foundation and package-specific replacement amendments, then explicit resumption and successful qualification. Prior foundation acceptance is historical; no parallel package execution on constrained owner engine.
