# Reuse versus build disposition

| Alternative | Benefits | Costs/risks | Research disposition |
|---|---|---|---|
| Existing embedded editor | Rapid local CRUD | Shared host, file ownership, fleet lifecycle | YA-RP-UI extension first; YarpAdmin comparator |
| Extend Store preview | Durable revision, CAS, rollback, roles | Preview churn, DB/Redis, cold boot, effective receipt gap | Highest-value lifecycle candidate; not selected |
| Extend Sail | Separate executables, policy transport | .NET 9, split streams, MongoDB, auth/maintenance unknown | Direct architectural comparator |
| Extend full gateway | Existing policies, certs, worker sync | Replatforming, attack surface, coupled runtime | Learn narrowly from ByProxy/FastGateway/Aneiang |
| Compose editor + lifecycle + runtime adapter | Preserve custom YARP hosts | Adapter/schema fidelity, two sources of truth, cross-project upgrades | Preferred research direction, not specific code combination |
| Narrow independent contract/UI | Potential gap in safe lifecycle and visibility | New security and long-term maintenance burden, demand unknown | Only if reuse fails mandatory gates |
| No build: GitOps + external dashboard | Lower new product burden, existing review/deploy tools | Drift and actual receipt still needed, less interactive | Baseline to beat; may suffice |

Qualitative complexity: local editor low, GitOps low-medium with existing platform, RP/Sail medium-high additional services, full gateway/new fleet UI high; context-dependent, not measured. No invented numeric weighting/cost. License screens not legal clearance; review actual license/NOTICE, transitive and frontend obligations, package provenance and premium boundary.

## Multidisciplinary review

Architecture/.NET: extension first, public providers/listeners/runtime DTOs; preserve unknown extensions; effective activation and stable size-only reload must be validated. Networking/security: destination and transform authority, egress, peer identity, replay, credentials, role separation, browser assets; listener alone not isolation. Platform/Kubernetes: single authority, drift reconciliation, resource isolation, avoid mandating orchestrator for small hosts. SRE/ops: cold vs warm, stale/unknown, canary and rollback, explicit drain, separate dependency failures. Performance: no synchronous management dependency per request; bounded diagnostics/queues; large payload and in-flight semantics remain other workstream questions. Maintenance/product: support ownership, runtime versions, dependencies, community demand not measured. These are analytical perspectives, not independent human review.

## Handoffs

6C runtime effective receipt and validation (A2-V3/V4/V5/V6/V7/V10/V11/V13), strict health/reload. 6B R12/R17 and local/global admission. 7A plane/resource isolation, GitOps authority, identity/egress. 7B consumes accepted Activity 5; geographic authority, partitions and recovery. 8B and 8C.3 consider invalid revisions, lost/out-of-order notifications, competing edits, persistence failure, DB/Redis/master loss cold/warm, stale worker, mixed revisions, drain, rollback and security negative cases; require separately approved specs and execution. A3-V1/V2 source-derived, distinct from A2-V1 streaming. No product adoption, architecture, technology selection, experiments, implementation, upstream contact, new repository or other activity authorized.

Owner acceptance requested for bounded assessment and explicit limitations only.