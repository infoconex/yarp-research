# Architecture options

All alternatives are synthetic and vendor-neutral. Regional proxy eligibility does not prove downstream data readiness.

## A — Single-region HA
![Single region](assets/a-single-region.svg)

Independent local proxy replicas behind regional ingress; local backend and dependencies. Local zones/nodes and reserve can tolerate selected failures, not region loss. Backups and restore handle disasters. Lower cost and simpler consistency; suitable if regional downtime acceptable.

## B — Active-passive
![Active passive](assets/b-active-passive.svg)

Primary serves; secondary warm or hot with compatible local services, credentials and replicated application state. Priority DNS or manual shift after secondary capacity and data ownership ready. Fence prior writer before promotion; async replication implies nonzero potential RPO. Warm standby lower cost but scaling/restore delays; hot standby higher reserve cost. Shared primary-only backend defeats DR.

## C — Autonomous active-active
![Autonomous active active](assets/c-autonomous.svg)

Each region serves eligible work locally, with local identity checks, protected config snapshot, admission and backend. Asynchronous management, optional quota coordination and application-specific replication. Tenant/data ownership or explicit multi-writer conflict contract required. Residency and authorization restrict failover eligibility. More regional operations and duplicated infrastructure; no required WAN hop for steady-state requests.

## D — Active-active with shared synchronous dependency
![Shared authority](assets/d-shared.svg)

Both regions receive traffic but must call a shared authoritative policy, identity or data service. Central decisions easier when healthy; WAN latency, quorum loss and common outage couple both regions. Strict policies fail closed; unrestricted fail-open incompatible with strict invariants. Only justified if actual requirement outweighs availability cost.

| Dimension | A | B | C | D |
|---|---|---|---|---|
| Regional loss | Restore outage | Promote + converge | Eligible traffic continues within reserve | Depends on common authority |
| Latency | Local | Local, remote after shift | Local | WAN dependency |
| Consistency | One region | Fenced single writer | Partition ownership or conflict handling | Central decision while reachable |
| Security | Smaller scope | Replicated secrets/promotion rights | Signed policy, local trust, residency | Privileged shared service |
| Scaling | Regional | Primary until secondary active | Independent regional/pool scale | Shared service bottleneck |
| Relative cost | Lower | Standby + replication | Duplicate reserve/dependencies | Coordinator HA + WAN |
| Operations | Lower | Failover/runbook | Reconciliation/ramp | Quorum/partitions |

Qualitative design judgments; no cost quote or SLO established. Compare A/B first; consider C when regional availability warrants it; avoid D unless strong invariant requires it. No architecture commitment.

## Geographic steering alternatives

DNS priority, weight, geographic or latency routing is external and cache-dependent, not exact request distribution. L4 anycast or L7 global edge can route connections/requests but adds provider/TLS/network dependency, potential buffering, timeout and body-size constraints (accepted 6A: verify actual per-hop negotiated protocol, framing, body caps, timeouts, buffering, cancellation and byte fidelity before adoption). Client-side endpoint lists/manual failover can work for controlled clients; not assumed universal. Multiple steering providers reduce certain common dependencies but introduce DNS delegation, certificate and policy drift risk. Compare failure behavior before adoption; no provider selected. E1/E2/E8.

## Integrated deployment and management refinements

Accepted 5: compare reviewed GitOps plus runtime visibility before adding a fleet UI; no vendor adoption. Management plane may fail without stopping valid warm data-plane work, not a guarantee of indefinite service or restart. Accepted 7A: separate local admission domains and enforce actual process/container/node/cluster placement; compare VM and Kubernetes rather than mandate an orchestrator. Linux/.NET 10 LTS with released YARP is a comparison candidate subject to explicit package pairing validation; Windows conditional; development main not a released preview. For Azure Local evaluate actual release/OS, physical VM placement and cloud/registry/control dependencies, not assumed cloud equivalence. A/B/C can all use independent pools; D may still be necessary for a narrowly defined strict invariant. Region-local data authority and application ownership are separate from proxy deployment. See [integration](integration-and-handoffs.md).
