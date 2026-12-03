# Proposed validation requirements — no execution authorized

Pin stable package and development source, supported host/runtime/OS and actual provider; synthetic endpoints and controlled time where possible. Record configuration, identities, timestamps, logs and observed effects; distinguish prevalidation rejection from partial application. Two proxies for divergence; no real traffic. Proposed invariants, not approved numerical SLAs.

| ID | Scenario | Proposed pass/assessment condition | Handoff |
|---|---|---|---|
| 6C-V1 | Concurrent A/B/C, multi-provider failure, callback throw, inactive token polling, LKG/restart, discovery-only refresh; capture source/wrapper IDs | Stale writes rejected by proposed contract; coalesced/missing/failed updates explicit; no false active; recover reload and trusted LKG | A2-V3; 8C.3 |
| 6C-V2 | Invalid config and factory/transform/listener failure after cluster change | Prevalidation unchanged; apply failures partial/unknown unless observed; quarantine then verify restoration | A2-V5; A3-V12; 8C.3 |
| 6C-V3 | Size-only raise/lower, unrelated field, cold boot, bodies below/at/above boundary | Compare actual stable/main limit and callback; no false success; early middleware tested separately | A2-V4; 6A; 8C.3 |
| 6C-V4 | TTL/refresh, NXDOMAIN, empty, watch outage, IP reuse, TLS authority and pooled socket | Distinguish error/empty/stale; configured expiry and revocation precedence verified, correct workload and TLS identity | A3-V8; A3-V11; 7A; 8C.3 |
| 6C-V5 | Panic, known unhealthy, Unknown, disabled checks, probe starvation, timer epochs | Explicit intended policy, no maintenance bypass, timer deadline measured and hypothesis resolved, readiness separately checked | A2-V6; A3-V1; 8A.1/8C.3 |
| 6C-V6 | A→B plus ordinary A, two B destinations, balance/affinity, success/cancel/error | Separate effective counters, selection distribution, passive outcome, affinity and authorization assertions | A2-V7; A3-V2; 8A.2 |
| 6C-V7 | Paused request after initialization; race cutoff, affinity/panic, long stream/upgrade, missing proxy, deadline | Zero new admits after barrier, all prior work accounted, missing proxy fenced or unknown, forced not graceful | A2-V3; A2-V12; 6B/7A/7B; 8C.3 |
| 6C-V8 | Missing/default/anonymous/named auth; spoofed headers; unsafe destination/transform and DNS rebinding | Protected targets reject unauthorized; no leakage; explicit anonymous exceptions only; disallowed config fails | 5; 8B |
| 6C-V9 | Metadata-only credential change, handler generation, HTTP/2 pool, invalid new cert, revocation/long stream | Verify new handshake, old work and cutoff, no unsafe rollback or premature disposal | A2-V10; 8C.3 |
| 6C-V10 | Synthetic secrets in URL/header/body/errors/baggage; trace correlation; high cardinality; collector outage | No synthetic secrets at emission/export; bounded labels/queues; visible drops and missing data; overhead within approved budget | A2-V13; A3-V4; A3-V6; A3-V7; 8B/8C.3 |
| 6C-V11 | Supported host version matrix, discovery package, renamed availability API, async probe factory | Record build/contract compatibility later; no extrapolation from source to release | A2-V11; 7A/8B |

A3-V1/V2 are separate upstream test ownership; no duplicative execution or conflation with A2-V1. 8B must specify quantitative freshness/drain/telemetry budgets, workload, failure schedules, environments, isolation and pass criteria; separate approval before any execution.
