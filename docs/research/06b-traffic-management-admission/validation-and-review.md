# Proposed validation and multidisciplinary review

Research-only candidate requirements for 8B/8C.2; do not execute. Owner must approve experiment specification, measurable SLO thresholds, environment and execution separately. Pin YARP 2.3.0 and a supported .NET host; optionally compare exact development source only with separate approval. Record OS, runtime servicing version, topology, config, payload/protocol, tenant mix, repetitions, baseline, traces, counters and error reason; distinguish source claims from observed results. Synthetic workloads only.

| ID | Hypothesis / scenario | Required evidence and candidate pass condition |
|---|---|---|
| A6B-V1 (A2-V8) | Local concurrency and rate are distinct | Saturate each algorithm; active protected work never exceeds C; time-window/token-bucket burst envelope matches config; queue units never exceed Q; compare no limiter |
| A6B-V2 | Permit lifecycle | Cancel queued/granted, exception, timeout, downstream failure, client disconnect, response-start, upgrade, shutdown; no early release during protected work; permits and queue return to baseline after drain; no double release |
| A6B-V3 | Bulkhead and fairness | Saturate slow pool with 100 MB+ and slow upload/download; compare short-pool latency/rejections against baseline and owner-approved SLO; separate logical vs process/container boundaries; noisy tenant cannot exceed its share, minimum-share claim measured under contention |
| A6B-V4 | Hierarchical acquisition | Global+endpoint queue contention, weighted permit and tenant cardinality attack; demonstrate no indefinite holding/starvation and bounded admission deadline; rate charging behavior explicit; disable route cannot bypass independent resource guard |
| A6B-V5 | Early rejection and streaming | HTTP/1.1, HTTP/2, Expect:100-continue, chunked/unknown length, malformed/large prefix; 429/503 mapping and Retry-After justified, no forward on pre-admission rejection, bounded bytes/memory and safe stream drain/reset; coordinate 6A |
| A6B-V6 | Static budgets and replica churn | N replicas including surge, drain, restart, policy revision change and failover; aggregate <= sum of disjoint allocations; no hidden old-generation grants |
| A6B-V7 | Shared counter semantics | Redis timeout before/after execution, failover with lost writes, hot key, TTL/window rollover and partition; measure rate deviation, dependency latency, 429/503/degraded modes; hard local caps intact; no strict concurrency claim |
| A6B-V8 | Dynamic allocation (only if justified) | Lease renewal race, duplicate grants/releases, old process resume, clock skew, coordinator split brain, policy shrink, long work beyond expiry; zero overlapping rights for strict invariant; track active/unspent/unknown; safe recovery without regrant of outstanding work |
| A6B-V9 | Retry and recovery | Simulate bounded retries and synchronized surge, dependency restoration, site failover, scale-out; quantify amplification, reject before overload, preserve idempotency and recover baseline; no duplicate non-idempotent work attributable to proxy retry |
| A6B-V10 | Resource and cost | Measure queue memory, CPU/GC, allocations, connections, bandwidth, backend active work, admission latency p50/p95/p99, fairness distribution, cost per admitted operation; define target with owner before experiment |

Zero-leak and zero-oversubscription criteria are correctness invariants only under the explicitly specified boundary, not claims that current components pass. For soft budgets require approved numerical error/availability envelope; no invented SLO or deployment size. External coordinator test only after design/specification approval; prioritize V1–V5 before distributed V7–V8. V6 static is simpler comparison. Link A2-V12 multi-instance and A2-V1/V2/V9 streaming; A3-V1/V2 distinct upstream work, no dependency unless effective health/reassignment chosen.

## Analytical review (not independent people)

| Perspective | Challenge / disposition |
|---|---|
| Architecture | Keep local guard even if global policy selected. Separate rate/slot/guarantee; avoid fork. |
| .NET | Host middleware order, disabled policy, chained lease and cancellation races; validate exact runtime. |
| Networking | Long HTTP streams and multiplexing defeat connection-as-request assumption; early reject and abort behavior tested later. |
| Infrastructure/Kubernetes | Shared node/backend and rolling overlap undermine limits; account capacity by failure domain and enforce resources. |
| SRE | Coordinator failure and overload failover must not amplify; distinct health and admission signals, bounded recovery. |
| Security | Verified tenant keys, protect anonymous path, bound partitions/queues, restrict admin revisions and secure coordinator identity. |
| Performance | Measure work cost and tails rather than treating every request equal; minimize synchronous remote calls and buffered bodies. |
| Maintenance | Reuse framework, inspect existing extensions; version and package servicing checks, avoid duplicating upstream proposals. |
| Operations | Reason-coded rejection, telemetry, policy revision audit, drain/reconciliation runbooks; reserve capacity for health/admin safely. |

## Handoffs and open decisions

6A: bounded classification, preserved stream and limits before reading; 6C: revision activation, counters across reload, observability and drain; 5: management of scopes, reject policy, dry-run, versioned audit, per-instance actual active revision and safe authorization; 7A: resource bulkheads and rollout surge; 7B: partition ownership, failover capacity, global hard vs soft policy; 8B: choose test packages and SLOs; 8C.2 only after explicit execution approval. Central coordination reconciles shared state. No other directory changed.

Routine choices made under authorization: split report and data by local vs distributed policy; use synthetic 20/80 and 60/40 illustrations; prioritize local zero-queue expensive operations and bounded short queues; use static allocation as control; treat external RLQS as comparison only. No product or production policy adopted. Unresolved: real workload capacity, whether global strict quota required, fair-share policy, chosen runtime, backend fencing/operation lifetime, protocol abort behavior, resilience of control plane, performance/cost, security/license audit. Owner acceptance of bounded research does not resolve these gates.
