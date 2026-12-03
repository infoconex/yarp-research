# Architectural risk register

Qualitative engineering judgments; not probabilities or confirmed production defects. No mitigation implemented.

| ID | Risk | Concern | Evidence status | Candidate response | Handoff activity |
| --- | --- | --- | --- | --- | --- |
| R1 | Unreleased changes and framework/API compatibility | High | Stable vs main; renamed availability method; release cadence | Pin versions; compile and regression-test upgrade | 8 |
| R2 | Body read before LimitsMiddleware | High | Source verified ordering; read-only feature behavior tested in upstream test source | Enforce size before inspection; real-server tests | 6, 8 |
| R3 | Size-only route reload omitted from equality | High conditional | Stable omission; main includes; reload consequence inferred | Test size-only config change; do not assume immediate enforcement | 3, 8 |
| R4 | All unhealthy still eligible under default HealthyOrPanic | High conditional | Source verified | Explicit availability policy and degraded-mode tests | 6, 7, 8 |
| R5 | Partial config application or mixed runtime views | High conditional | Sequential updates and live destination refs; interleaving inferred | Revision acknowledgements, failure handling, drain tests | 5, 7, 8 |
| R6 | Reassignment bypasses intended endpoint policy or misattributes counters | High conditional | Public feature replacement; original route cluster accounting; #1750 | Authorize selected target; test accounting and semantics | 3, 6, 8 |
| R7 | Passive health reactivation race | High conditional | Activity 1 and source corroboration #3083; not reproduced | Controlled time and repeat failure tests | 3, 8 |
| R8 | Non-replayable or partially sent body | High | One-consumption guard; transport failures; no generic safe retry | Explicit idempotency; fail safely; failure injection | 6, 8 |
| R9 | Slow streams consume resource budget | High conditional | Source-based backpressure and progress-reset timeout | Bound admission, queues, deadlines; measure memory and connections | 6, 7, 8 |
| R10 | Cluster/pool isolation mistaken for hard resource isolation | High conditional | Local state and handlers; shared process/infrastructure | Compare separate processes/containers and dependencies | 7, 8 |
| R11 | Metadata-only changes do not recreate HTTP handler | Moderate conditional | Default reuse compares HttpClientConfig; callback only on creation | Test credential/TLS rotation; explicit reuse contract | 5, 8 |
| R12 | Runtime reflection for policy validation | Moderate to high | Private ASP.NET policy properties reflected on stable and main | Test exact serviced host with configured policies | 3, 8 |
| R13 | Unsafe extension lifetime / concurrency | High conditional | DI singleton policies, live state, non-thread-safe HttpContext | Avoid captured scoped state; no unsynchronized shared data | 6, 8 |
| R14 | Untrusted configuration or metadata / parser input | High | Management and body classification security boundary | Least privilege, allowlists, parser bounds, secure defaults | 5, 6, 8 |
| R15 | Monitoring view mistaken for transactional global state | Moderate | Lookup can change mid-enumeration; counters local | Timestamp and qualify view; validate telemetry under failure | 5, 7, 8 |

Reference architecture reports, version analysis and Activity 1 risk register. Preserve separate owner approval for mitigation implementation. Conditional risks depend on workload and configuration; do not infer exploitability or claim a security vulnerability without appropriate evidence.
