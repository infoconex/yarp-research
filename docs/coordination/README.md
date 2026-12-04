# Research coordination

## Current 8A execution disposition — community foundation accepted

[Formal acceptance and explicit sequential resumption](../research/08a-upstream-validation/experiments/labs/community/acceptance.md); accepted baseline 93d06245b93ca56cc6db8d7001a519b7eb83c7db. Foundation closed, both amendments/common delta accepted. 8A.1 OPEN and authorized to resume now; 8A.2 OPEN and authorized after 8A.1 releases local resources (no dependency on 8A.1 result). Package-specific implementation and exact restore/build/control qualification remain required; no experiments executed in coordination. Historical execution holds below are superseded only to this extent.


Owner approved 2026-12-03: all recommended research plan refinements, repository structure, parallel execution strategy and autonomous research authorization. Separate explicit gates remain for experiments, implementation, architectural commitments, upstream submissions and formal acceptance. Launch each first-wave prompt to start its bounded work. Conditional prompts are not experimental authorization. No remaining activity has been executed by coordination.

- [Consolidation](consolidation.md)
- [Dependencies and execution waves](dependency-matrix.md)
- [Coordination rules](coordination-rules.md)
- [Validation register](validation-register.csv)
- [Dependency diagram](assets/dependencies.svg)

## Standalone prompts

| ID | Prompt | Wave | Prerequisite | Owned directory under docs/research |
|---|---|---|---|---|
| 5 | [Management interface feasibility](prompts/5.md) | 1 | A1–4 accepted; no future predecessor | `05-management-interface/` |
| 6A | [Protocols, routing and streaming](prompts/6a.md) | 1 | A1–4 accepted | `06a-protocols-routing-streaming/` |
| 6B | [Traffic management and admission](prompts/6b.md) | 1 | A1–4 accepted | `06b-traffic-management-admission/` |
| 6C | [Runtime configuration and operations](prompts/6c.md) | 1 | A1–4 accepted | `06c-runtime-configuration-operations/` |
| 7A | [Deployment foundations](prompts/7a.md) | 1 | A1–4 accepted; reconcile relevant 6A–6C accepted findings before final disposition; independent initial research | `07a-deployment-foundations/` |
| 7B | [Enterprise reliability and geographic architecture](prompts/7b.md) | 1 | Independent initial research; final assessment requires accepted 5, 6A, 6B, 6C, 7A | `07b-enterprise-reliability/` |
| 8A | [Upstream validation planning](prompts/8a.md) | 1 | A2–3 accepted; planning only; execution needs owner-approved specifications | `08a-upstream-validation/` |
| 8A.1 | [Passive health validation execution](prompts/8a-1.md) | 2 | Accepted 8A specification for 8A.1 AND accepted shared foundation + applicable Docker amendment + explicit owner resumption | `08a-upstream-validation/experiments/passive-health/` |
| 8A.2 | [Cluster reassignment validation execution](prompts/8a-2.md) | 2 | Accepted 8A specification for 8A.2 AND accepted shared foundation + applicable Docker amendment + explicit owner resumption | `08a-upstream-validation/experiments/cluster-reassignment/` |
| 8B | [Enterprise experiment design](prompts/8b.md) | 2 | Accepted 5, 6A–6C, 7A, 7B; independent upstream test outcomes optional unless directly required | `08b-experiment-design/` |
| 8C.1 | [Streaming and classification experiments](prompts/8c-1.md) | 3 | Accepted 8B specification for 8C.1 AND explicit owner execution approval; verify relevant 6A closure | `08c-experiment-execution/streaming/` |
| 8C.2 | [Admission and isolation experiments](prompts/8c-2.md) | 3 | Accepted 8B specification for 8C.2 AND explicit owner execution approval; verify relevant 6B/7A/7B closures | `08c-experiment-execution/admission/` |
| 8C.3 | [Configuration, health and recovery experiments](prompts/8c-3.md) | 3 | Accepted 8B specification for 8C.3 AND explicit owner execution approval; verify relevant 5/6C/7A/7B closures | `08c-experiment-execution/recovery/` |

Wave 2 includes independent 8A.1/8A.2 after their own approval and 8B after research acceptance; neither branch waits for the other unless a specific hypothesis requires it. Wave 3 is conditional. Parent activity completion requires coordination reconciliation of accepted child work. No automatic progression or assumed approval.

## Shared Docker research lab — execution hold (2026-12-03)

Owner accepted and formally closed the validated [shared foundation](../research/08a-upstream-validation/experiments/labs/README.md). 8A.1 and 8A.2 are OPEN and SUSPENDED pending each experiment-specific Docker amendment acceptance and explicit owner resumption; foundation acceptance is complete. Original planning acceptance and execution authorization are preserved subject to these gates. Foundation local smoke passed; owner authorized amendment preparation only. No YARP-specific experiments. Historical preflight records are unchanged. See [acceptance checklist](../research/08a-upstream-validation/experiments/labs/acceptance.md).

### Environment amendments prepared (2026-12-03)

[Foundation closure](https://github.com/infoconex/yarp-research/commit/09b1ffa0a622ae9c8f54a3e724685e0ec1537bbe) is verified. [Separate Docker proposals](../research/08a-upstream-validation/experiments/labs/amendments/README.md) are ready for owner acceptance; common contract applies to both. Both remain suspended. Recommend sequential 8A.1 then 8A.2 with no overlap; not a dependency on experimental outcome. No toolchain qualification, YARP build or test executed.

## Historical community-friendly lab revision (owner decision f6e369e)

[Portable foundation candidate](../research/08a-upstream-validation/experiments/labs/community/README.md) and [replacement amendment proposals](../research/08a-upstream-validation/experiments/labs/amendments/community-contract.md). 8A.1 paused following its earlier authorized qualification; 8A.2 remains suspended. Both require revised foundation validation/acceptance, individual amendment acceptance and explicit resumption. No YARP tests. Historical evidence unchanged.
