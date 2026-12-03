# Deployment alternatives, isolation and capacity

All designs are illustrative. Classes: YARP native/configuration (Y), ASP.NET Core framework (F), custom extension (C), existing extension (E), external infrastructure (I), unresolved (U).

![Isolation levels](assets/isolation.svg)

| Boundary | What is separated | What remains shared |
|---|---|---|
| Routes (Y) | Matching, named policies | Entire runtime; potentially same downstream connection pool |
| Clusters (Y) | Default invokers, destination state and selection | Kestrel, CLR/GC, CPU, memory, NIC, DNS, dependencies |
| Separate processes (F/I) | Heap, thread pool, listener, policy state, lifetime | OS, CPU, host memory, network unless separately constrained |
| Containers (I) | Resource enforcement where supported, packaging, namespace/job object boundaries | Kernel, node networking, storage, CNI, underlying host |
| Dedicated worker nodes/pools (I) | Placement and allocatable capacity | Cluster API, CNI, DNS, ingress, physical host and shared storage |
| Separate clusters (I) | Control plane, scheduling, rollout blast radius | Shared physical hosts, network, identity, registry, upstream services possible |
| Independent physical cells (I) | Selected hardware, power/network and maintenance domains | Global dependencies unless explicitly partitioned |

A2 source: ForwarderHttpClientFactory, ClusterState, DestinationState, ProxyConfigManager; per-cluster handlers/counters are not strict concurrency permits; HealthyOrPanic can route to unhealthy destinations. Independent deployments must have independent admission, failure policy, resource budgets, revision and scaling controls, plus appropriately isolated dependencies. A shared ingress doing expensive body classification can still be a choke point. If classes are identifiable by path/host/header before body, route cheaply at edge; if body inspection is necessary, admission before inspection and bounded classification are unresolved 6A/6B contracts. No claim of 100 MB performance. Separate backend pools alone do not isolate ingress.

## Alternatives

A: shared proxy deployment and logical clusters — lowest overhead, appropriate reference baseline for comparisons, weak isolation.
B: independent proxy Deployments/Services per traffic class on shared nodes — separate memory/CPU boundaries and release domains, but shared node pressure and ingress. Useful next comparison.
C: independent deployments on dedicated pools — stronger scheduling and budget separation; reserve capacity, enforce taints plus required selectors/affinity; avoid label-only isolation. VM placement must be verified.
D: distinct clusters or physical cells — strongest selected failure containment, more replicas, duplicated monitoring/control planes and patching; cross-cluster traffic and config consistency need 7B.
E: VM-based independently managed proxies — fewer orchestration dependencies; viable for small predictable fleets, but operational automation and HA must be engineered. No K8s adoption assumed.

Prefer evidence-based progression from A to B/C if measured objectives require; D only when control-plane/physical independence justifies cost. E remains comparator. None selected.

## Resource budgets

Kubernetes requests determine placement; CPU limits can throttle Linux and memory limits can trigger OOM kills, not graceful rejection. Windows job-object and CPU/memory semantics differ; verify node reservations, runtime and actual enforcement. ResourceQuota/LimitRange are namespace governance, not guaranteed physical reservation. Set requests from measured sustained and burst consumption; limits above stable operating envelope; include sidecars, ephemeral storage, native allocations, TLS buffers, connection tracking and system daemon reserves. Dedicated pools still require node headroom. Do not equate HTTP/2 streams to TCP connections; outbound MaxConnectionsPerServer is not strict request limit; separately bound concurrent requests, early inspection, connection counts, streams, queue bytes, queue wait and upload duration. Reserve health/control traffic capacity. Local admission permit before expensive work, finally-release on every terminal path (C/F), short queue or immediate explicit rejection; tune 429 vs 503 with Retry-After as semantically appropriate (6B).

Illustrative sizing only: if measured safe per-replica concurrency is C, replicas R, maximum lost replicas F, and protected headroom fraction h, surviving admission ceiling <= floor((R-F)*C*(1-h)), additionally capped by backend capacity, edge, network and global allocation. Example R=4 F=1 C=40 h=0.25 yields 90 concurrent requests, not 160. If steady admitted arrival is 15/s with mean 6s residence, Little's law gives mean 90 in-flight; tail behavior still needs load tests. 100 MB * 10 simultaneous fully buffered bodies would be roughly 1 GB payload alone, not a measured streaming memory cost. Measure GC, RSS, working set, CPU, socket/NAT exhaustion, egress and queue age.

## Elastic versus fixed units

Elastic replicas allow independently varying demand, shared headroom and gradual adjustment; HPA depends on metrics and schedules after sampling and warm-up. CPU-only scaling can miss idle long-lived streams; examine active admissions, latency, queue age and downstream headroom. Use minimum replicas sufficient for expected failure + maintenance, maximum replicas constrained by backend/global budget, conservative scale-down with draining, bounded scale-up ramp; node autoscaling is slower and cannot exceed finite physical capacity. No automatic global limit increase when pods multiply.

Fixed scale units combine proxy/backend capacity in repeatable cells with independently controlled routing. Predictable ownership, easier load envelope, more stranded headroom and uneven tenant load; adding entire cells is slower/costlier than scaling stateless replicas. Hybrid option: elastic proxy replicas inside a bounded-capacity cell, externally coordinated quotas and hard local caps. Keep as hypothesis for 7B. No fixed ratio, node count or thresholds approved.

Cost model: annualized hardware/VM/licensing + reserved idle and surge capacity + control plane + network/LB + storage/registry + telemetry + engineering/on-call/upgrade effort. Compare cost per SLO-compliant completed request at normal and degraded capacity, including lost capacity and maintenance. Windows licensing and higher image/storage burden are platform-specific, not quantified. No actual rates or measured resource footprint available. See [CSV](data/deployment-comparison.csv).

## Accepted dependency refinement

See [integration](integration.md). A6A prefers trusted header/path or bounded pre-routing classification, with early effective limits and byte preservation. A6B requires non-bypassable coarse guards before expensive work, distinct protected permits and bounded queue deadlines. For strict aggregate budget G, count all simultaneously live allocations, including surge, draining old revisions, blue/green and potentially partitioned instances; sum must not exceed G. Static disjoint allocation is the simplest baseline when strict aggregate protection is needed; dynamic rights only when justified. Do not automatically increase rights on HPA scale-out, reclaim solely on TTL, or equate Redis rate counts with reservations. No changes to comparative alternatives or illustrative sizing assumptions.
