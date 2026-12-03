# Enterprise capability coverage

![Coverage](assets/enterprise-capability-coverage.svg)

| Capability | Existing option | Evidence | Gap or constraint |
| --- | --- | --- | --- |
| HTTP REST SOAP transport | YARP core; ASP.NET Core | E2 Activity 2 | SOAP is HTTP payload; operation routing separate; no 100 MB experiment |
| Content-based routing / bounded body inspection | Custom middleware / direct forwarder | E2 core extension seam | No reviewed dedicated extension established; parser limits and replay |
| Large request streaming | YARP core | E2 Activity 2 | 100 MB and slow uploads unvalidated; custom buffering can defeat streaming |
| Local rate and concurrency limits | ASP.NET Core rate limiting | E1 documentation | Policy partitions and queue bounds; scope per process |
| Distributed request counters | P02 Redis plugin | E2 | Request-time dependency; route/client IP; fail-open; no quota leasing |
| Globally coordinated local budgets | Envoy RLQS adjacent | E1 | YARP equivalent not established; expiry/fallback and partitions |
| Admission and backpressure | ASP.NET Core limiter; YARP stream copying | E1/E2 | Queue and request lifecycle distinct from byte backpressure |
| Pool isolation | YARP clusters and independent hosts | E2 Activity 2 | Cluster handler isolation does not ensure CPU/memory isolation |
| Health routing and failover | YARP core; P07 ingress | E1/E2 | Health-based choice not guaranteed replay or regional failover |
| Dynamic config | P01 P03 P10 P11 P12 | E2/E3 | Durability and distributed activation differ |
| Service discovery | P06 P07 P14 | E1/E2 | Resolver lifecycle, TTL and stale endpoints need validation |
| Authentication and authorization | ASP.NET Core; P08 Duende BFF | E1 | Management auth distinct from downstream identity; licensing |
| Observability | P09; OpenTelemetry; P01/P02 | E1 | Trace propagation, sensitive bodies, overhead, cardinality |
| Kubernetes and containers | P05 P07 P14; P12 Docker | E1/E2 | Ingress vs Gateway API; image support and manifests |
| Geographic redundancy | External traffic steering; adjacent control planes | E0 design lead | No reviewed YARP integration establishes partition-safe global routing |

Activity 2 forwarding findings consumed from research revision a990b7b1430bed1d94256f19433f2d46fe2948d2 (in progress): direct forwarding uses HttpMessageInvoker, stream copy awaits reads/writes, one consumption, and body inspection before routing must preserve consumed bytes. No 100 MB throughput or retry claim. Activity 3 backlog at same revision records 185 open issues, 10 PRs; topic screen not proof of gaps. Check exact issue duplicates and later accepted findings before proposing code.

## Final ecosystem additions and accepted architecture constraints

P18 supplies local fixed-window limits and multi-instance configuration synchronization, not distributed admission budgets. P19 supports Nacos-backed configuration, P21 is a session admission PoC rather than request concurrency control, P22 supplies an OPA integration example, and P23 addresses gRPC reflection aggregation rather than SOAP operation classification. None establishes an enterprise-ready solution for bounded SOAP body routing, 100 MB+ streaming with inspection, distributed local quota leasing, or geo-partition-safe admission. This is a bounded finding, not proof no implementation exists.

Activity 2 accepted source assessment (67f6309af6b03c978ff0bcca1ea2587ee7c97e75) adds: stable configured pipeline places LimitsMiddleware after custom stage; enforce bounds before any body inspection; preserve consumed bytes, do not replay non-idempotent traffic. HealthyOrPanic is not strict unhealthy exclusion. Per-cluster handler pools are not CPU/memory isolation. Provider snapshot vs actual applied runtime and drain completion are distinct. Stable 2.3.0 omits MaxRequestBodySize from route equality (main has fix); no production runtime validation. These constrain reuse across all UI/extension candidates.

Activity 3 accepted contribution assessment (973af4990218743acc617e149806830155d91d19) identifies existing body-routing/admission/health proposals, diagnostic and privacy candidates and two prioritized independent defect-validation plans. Do not duplicate them. No new upstream proposal authorized.
