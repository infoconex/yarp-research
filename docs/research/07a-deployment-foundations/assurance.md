# Risks, validation, review and handoffs

[Risk register](data/risks.csv) is qualitative, not measured probability. High means potential breach of isolation, support or service SLO; medium means material operational/cost concern. Residual risk remains until evidence and approved validation; no risk accepted on owner behalf.

## Candidate validation requirements (planning only)

| ID | Question | Proposed observable acceptance evidence | Handoff |
|---|---|---|---|
| 7A-V1 | Runtime and OS compatibility | exact digest/TFM/OS/SKU, successful restore/build and cross-OS smoke/regression including auth, TLS and diagnostics; no unsupported dependency | A2-V11, 8B |
| 7A-V2 | Isolation under overload | saturate one class; unaffected class within agreed latency/error envelope; bounded RSS, queues and admissions; compare A/B/C | A2-V8, 6B, 8C.2 |
| 7A-V3 | Large streamed requests | synthetic 100 MB+ slow/fast uploads and responses, no truncation, bounded buffering, cancellation releases resources; per-hop limits recorded | A2-V1/V2/V9, 6A, 8C.1 |
| 7A-V4 | Graceful shutdown | per-protocol requests complete within declared budget; after deadline explicit abort accounting; measure readiness/LB propagation and no duplicate side effects | 6A/6C, 8C.3 |
| 7A-V5 | Node and physical failure | verify real placement; remove one domain in approved lab, measure detection/recovery, survivor budgets and protected class; distinguish crash from planned drain | 7B, 8C.2/3 |
| 7A-V6 | Elasticity and finite capacity | varying workload/replica count, HPA lag and backend saturation, pending pods, no oversubscription of aggregate quota, scale-down drain | 6B/7B, 8C.2 |
| 7A-V7 | Rollout/revision/rollback | invalid config, partial rollout, mixed revision, stale ACK, rollback and rotation; demonstrate loaded vs applied vs healthy revisions and safe policy behavior | A2-V3/V4/V5/V10, 6C, 8C.3 |
| 7A-V8 | Discovery/network | DNS changes, endpoint churn, API watch expiry, CNI policy, source IP, TLS, NAT/socket exhaustion and recovery across OS | A3-V11, 6C, 8B |
| 7A-V9 | Azure Local dependencies | short cloud/registry disconnect, local operation, policy/telemetry/reconciliation limits, documented restoration and current support matrix; no extended unsupported operation | 7B, 8B |
| 7A-V10 | Security/operations | denied access, secret rotation, provenance, no sensitive payload logging, patch/rollback and runbook rehearsals | 6C/8B |

All require owner-approved experimental specifications, workload, versions, budget and thresholds before execution. No tests, builds, deployments, benchmarks, failure injection or installation executed. Numerical examples are synthetic, not results. Evidence from A2/A3 source review is not defect reproduction.

## Multidisciplinary analytical review

- Architecture: compare boundaries before adding distributed control; preserve independent deployment and simpler VM alternative.
- .NET: prefer serviced runtime and explicit package pairing; validate GC, shutdown, framework reflection and version transitions.
- Networking: verify physical topology and LB/CNI/DNS/connection behavior; no implicit per-pod health through Service VIP.
- Infrastructure/Kubernetes: control-plane quorum, finite capacity, node placement, OS features, maintenance and surge.
- SRE: overload is distinct from health; SLO-driven reserve and failure recovery, bounded drain and ambiguity handling.
- Security: separate management, least privilege, certificate rotation and image provenance; verify Windows restrictions.
- Performance: measure resource budgets at tails, streams and cancellation; avoid equating connections, requests and bytes.
- Maintenance/operations: include runtime and OS patch responsibility, Azure Local lifecycle, local dependency and cost of duplicated cells.

These are analytical perspectives, not independent human reviews. No human specialist, vendor case or real environment inspected.

## Integration gate

At pre-write HEAD cd6a0be1d1bca8f7f56a3b59f3502a3a1600f7f9, 6A–6C README paths docs/research/06a-protocols-routing-streaming/README.md, docs/research/06b-traffic-management-admission/README.md. Accepted closures not established. Before final disposition pin each accepted closure and reconcile:
- 6A: classification boundary and early limits, body replay/cancellation, per-hop request size/timeouts, HTTP protocol and draining contracts.
- 6B: policy scope, permits before expensive work, queue limits, backend capacity, replica scaling and distributed quota behavior under overload.
- 6C: local readiness, desired/loaded/applied/healthy revision, strict destination health, discovery, telemetry, TLS and rollback. Revisit stable size-only reload omission and source-derived #3083/#1750 hypotheses as relevant.
- 7B: independent cells, physical vs logical failure boundaries, shared edge/identity/registry/config dependencies, global quota and geographic routing; do not prescribe geo topology.
- 8B: refine test conditions and acceptance thresholds; no implied execution approval.

## Acceptance checklist

- [x] Accepted A1–A4 closure ancestry verified and required detailed predecessor records retrieved.
- [x] Stable/main baselines and latest upstream release refreshed.
- [x] Official documentation assessed for platform/runtime/lifecycle, deployment alternatives, security, normal/overload/failure/maintenance/recovery.
- [x] Reports, CSV datasets, conceptual SVGs, limitations and validation proposals prepared.
- [ ] Reconcile accepted 6A–6C findings and record exact closure revisions.
- [ ] Verify actual release-specific cluster/image/CNI compatibility in later authorized validation; no production readiness claim.
- [ ] Owner formal acceptance after integration; no closure now.

Limitations: rolling live docs are date-stamped but not all archived; contradictory runtime patch and older platform tables noted; exact registry manifests, actual runtime support pairing, node SKU and CNI combination, cost rates, physical hardware and workload distributions not verified. Source links selected not exhaustive ABI or security review. SVG construction checked for explicit colors, bounds and self-contained labels; no visual rendering or external link crawler available in this connector workflow. Shared documents untouched. No architecture, software, experiment or upstream submission approved by this assessment.

Dependency status rechecked at 6bae20f2ad622de32c90f89b0d5a70b72aca8bb5; see README for exact snapshot and blobs. No accepted 6A–6C closure established. No preliminary results adopted as binding requirements.
