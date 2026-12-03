# Regional control and operations

## Request path and isolation

Regional ingress -> authentication/authorization -> cheap header/route classification -> local admission before costly body work -> bounded classification if needed -> workload gate -> YARP selection -> local upstream -> release on completion/cancellation. Avoid holding permits indefinitely while waiting for others; acquire in fixed order or reject/release. Protect CPU, memory, connections, ingress bandwidth and backend concurrency separately. YARP counters measure forwarding; ASP.NET Core rate/concurrency limits are local, not global. Distinct clusters separate handler/state, not shared host resources. Process/container/node/cluster boundaries require actual placement/resource enforcement. Do not authorize a reclassified route only by original policy. A2/Y1–Y7; A3 #1750 and #3083 remain hypotheses.

## Global policy alternatives and partition contract

| Option | Partition behavior | Tradeoff |
|---|---|---|
| Independent regional limits | Each region continues at local cap | Aggregate may exceed global entitlement |
| Static split | Disjoint allocations continue | Stranded capacity; per-replica allocation or local atomic ledger needed |
| Dynamic lease | Spend valid disjoint credits, then deny affected class or use separately reserved fallback | Higher utilization; requires durable accounting and fencing |
| Synchronous central check | Strict invariant denies when unavailable | Per-request WAN coupling; soft policies need bounded emergency behavior |

Example global 100 admissions per named window: A=60, B=40. During partition B cannot reclaim A's 60 before safe expiry or proof of return; both independently allowing 100 would admit 200. Account for restarts, autoscaling, clock skew, epochs, duplicate grants, burst allowance and persisted spending. Concurrency credits cannot be reassigned merely because a lease expires while old operations still execute: prove termination or fence downstream work. Separate quota, rates, concurrency and bytes. Envoy RLQS is adjacent pattern E5, not YARP implementation. A soft limit may permit bounded overage only if business/security policy explicitly allows it.

## Management and stale state

Durable desired revision -> delivered -> loaded -> validated -> applied -> healthy/eligible. Signed snapshots, mTLS, least privilege, audit, protected local cache and staged regional canaries. Track last successful applied revision, candidate error, actual policy probes, time and drift. Restart without trusted valid snapshot is unready. Use last-known-good for ordinary routing within a defined time; expired security revocation/key/cert policy denies when freshness required. Unknown routes deny. Strict quota spends only valid allocated credits. No generic indefinite stale cache. Rollback a new monotonic deployment epoch referencing compatible prior content. Quarantine partial apply, verify active config, do not trust ACK. Stable size-only equality omission and sequential application require active verification; no global atomicity. E6/Y3/Y4. Protect management from SSRF via arbitrary destination addresses; no secrets/payloads in telemetry.

## Health and steering

Separate liveness, readiness, backend health, overload saturation, draining and regional eligibility. Cheap health probes outside congested queues, multiple vantage points, hysteresis, per-class capacity gates. HealthyAndUnknown excludes known unhealthy but Unknown is not proof of readiness; panic fallback not strict exclusion. Passive checks do not mark every application 5xx unhealthy. Avoid withdrawing whole region for one saturated pool. DNS cannot migrate streams, cached answers may outlive intended TTL. RTO includes detection, decision, client convergence, application readiness and stabilization. Avoid automatic failback based on probe alone. E2/E3/Y1/Y5.

## Data and shared dependencies

Local request path should depend on regional ingress, proxy, local backend, local network/DNS and valid local policy/key material where requirements permit. Global async candidates: config authoring, quota allocation, telemetry aggregation, replication and credential provisioning. Global DNS still needed for new lookups. Inventory shared registry, identity, JWKS, certificate expiration, time, physical network/power, storage and deployment control planes. Cache only within security contract. Bound telemetry buffer and loss; do not block forwarding. Application durability acknowledgement, idempotency and ownership govern RPO and ambiguous writes. Fence old owner; reconcile authoritative operation IDs and deduplicate. Proxy must not auto-retry non-idempotent work (E4); no promise of seamless failover. 
