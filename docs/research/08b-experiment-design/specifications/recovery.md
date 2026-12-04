# 8C.3 — Configuration, Health and Recovery

**PROPOSED / NOT RUN.** Separate owner acceptance of specification, thresholds and resources, then explicit execution/implementation authorization and scientific go/no-go after qualification. Independently executable; no other 8C package required. [Environment](../environment.md) · [Resources](../resources.md) · [Evidence](../evidence-standards.md) · [Traceability](../traceability.md) · [Matrix](../data/experiment-matrix.csv).

## Objective, controls and topology
Desired publisher hash/generation, delivered envelope, loaded provider/wrapper ID, applied notification, independently observed effective policy, eligibility are distinct. Native callback may coalesce or partially apply; no atomicity assumption. Synthetic signed snapshot, CAS, scoped admin, separate admin endpoint, trusted local cache and bounded audit ledger; use no-build reviewed file baseline. Health signals remain separate from hard maintenance eligibility; model accepted premature re-eligibility as boundary input, not rerun timer. Strict policy without independent gate is a comparator, not claimed mitigation. R03 explicitly includes an unbarred destination with erroneous passive eligibility as a characterization control; the operator barrier protects only destinations independently marked barred. It does not itself detect unexpected premature reactivation. Distinguish new dispatch from pre-cutoff in-flight traffic and do not assert general correction of #3083. Cold untrusted unready; revocation overrides cached state. Track old boot/generation and all queued/in-flight work. Missing instance fenced or unknown; forced abort distinct from graceful. Logical region withdrawal/restore tests routing/order only, A05 owns capacity. R08 explicitly pending accepted 8A.2 and amended cases; core avoids reassignment.

![Proposed traffic and failure topology](../assets/recovery.svg)

Both S/M functional lanes on same exact runtime and same resource profile. Positive native and direct/synthetic control; deliberate negative controls labeled separately. Characterization of native behavior distinct from candidate invariant acceptance; no change of threshold after observation. Three fresh process/state repetitions per case/variant/lane, paired order seeded; qualification freezes exact enumeration, request count, failure ordering and feasible schedule before science. All core cases mandatory unless explicitly amended; P1 core still required.

## Core hypotheses and procedures

### R01 — Revision truth and validation
Trace: A2-V3;A2-V5;6C-V1;6C-V2;A3-V12;5-R02;5-R03;5-R04;5-R05;7A-V7;7B-V3. Comparator: Native provider/listener vs candidate receipt+observed state.

Workload/fault: Two proxies A/B/C coalescence, out-of-order, duplicate/CAS, invalid target, intentional empty, factory/transform/listener fault, mixed providers.

Proposed pass condition: Zero false active/eligible; reject stale/invalid preapply where supported; quarantine unknown<=2s detection; healthy convergence<=5s delivery; rollback new generation. Repetitions: 3 x interleaving/lane. Group ceiling 25 min including both lanes.

### R02 — Size-only reload
Trace: A2-V4;6C-V3;6A-V04;7A-V7. Comparator: S vs M; unrelated change and cold start controls.

Workload/fault: 1->2->1 MiB cap; paused/new requests; ±1 byte and boundary; feature and revision; no classifier.

Proposed pass condition: Characterize native mismatch; candidate never claims effective revision before observed cap; no policy bypass. Repetitions: 3 x transition/lane. Group ceiling 10 min including both lanes.

### R03 — Independent eligibility
Trace: A2-V6;6C-V5;7B-V7;5-R11;8A.1. Comparator: HealthyOrPanic vs HealthyAndUnknown vs independent operator barrier.

Workload/fault: Two destinations, all unhealthy/unknown, probe starvation, synthetic previously premature re-eligible B; affinity and maintenance.

Proposed pass condition: Zero new sends to barred B after cutoff even panic/affinity; strict all barred 503; intentional panic distinct; signal age/generation; separately characterize unbarred premature eligibility. Repetitions: 3 x each state/policy/lane; not PH timer rerun. Group ceiling 15 min including both lanes.

### R04 — Discovery and credential generation
Trace: A2-V10;6C-V4;6C-V9;7A-V8;7B-V7;A3-V11. Comparator: Static vs fake snapshot/expiry provider; TLS control.

Workload/fault: Empty/error/stale, IP reuse, watch gap/expiry (not real K8s), TTL10s, cert rotate/revoke, pooled H2, paused stream.

Proposed pass condition: Zero new requests to revoked/wrong identity; stale ineligible<=2s after TTL; new valid handshake<=5s publish; old stream explicit. Repetitions: 3 x scenario/lane. Group ceiling 20 min including both lanes.

### R05 — Drain and deployment barrier
Trace: A2-V3;A2-V12;6C-V7;5-R12;7A-V4;7B-V4;7B-V5. Comparator: Readiness/removal vs explicit admission stop+generation ledger.

Workload/fault: Hold queued/streamed/upgraded/initialized work; cut t0; old/new proxies; missing ACK; deadline15s; kill vs planned.

Proposed pass condition: Zero post-barrier admits; all earlier work terminal or unknown/fenced; abort<=2s after deadline; no replay or false graceful. Repetitions: 3 x ordering/lane. Group ceiling 20 min including both lanes.

### R06 — Management outage and recovery
Trace: 6C-V1;6C-V8;6C-V10;5-R06;5-R07;5-R09;5-R10;5-R14;7A-V10;7B-V3;7B-V5. Comparator: Versioned static snapshots vs verified local cache; separate admin endpoint.

Workload/fault: Warm/cold outage, wrong signer/hash, stale cache30s, revoke, unauthorized publish/destination/redirect, logical regional withdrawal/restoration.

Proposed pass condition: Zero unauthorized publish/egress; untrusted cold unready; revoke on receipt; stale<=2s after expiry; eligibility after actual verification; restore<=10s stable. Repetitions: 3 x case/lane. Group ceiling 20 min including both lanes.

### R07 — Bounded diagnostics
Trace: A2-V13;6C-V10;5-R13;7A-V10. Comparator: Instrumentation off/on; local collector unavailable.

Workload/fault: 100rps 1KiB x60s, synthetic secret URL/header/body,1000 unique IDs, collector stop.

Proposed pass condition: Zero secret leakage; <=100 metric series/instrument; queue<=1000 events; drops counted; p95 overhead<=20%; no false healthy. Repetitions: 3 x60s/mode/lane. Group ceiling 20 min including both lanes.

## Instrumentation, interpretation and stopping
Record offered/admitted/forwarded/terminal counts, rejection reasons, hashes/counts, ledger, per-stage monotonic timing and per-instance boot/generation; CPU throttling, cgroup and proxy RSS peak/current, GC/allocations, connections, active/queue high water at 1s plus event invariants. Report each repetition, p50/p95/p99 and N for adequately sampled windows, sparse transfer times and medians individually; ratios satisfy in each valid paired repetition, not pooled. Failure of candidate is evidence; failed positive control invalidates dependent results. Synthetic local topology not production SLO, physical/geo failover, incident frequency or application durability proof.

Core case ceiling 130 min; total 210 min incl 40 min prepare (cold bootstrap included), 15 min qualification, remaining export/cleanup/reserve. Traffic cap 40 GiB combined both lanes, 120000 total requests, 16 offered streams, raw evidence <=2 GiB, compressed <=250 MiB. Precompute complete variant schedule and bytes incl warmup and both legs; stop if projected/actual cap cannot fit rather than silently omit required cells. Stop on wrong-target/security/oversubscription candidate evidence after preserving minimal counterexample, invalid control, OOM/kill, uncontrolled egress, missing telemetry or exhausted budget. Intentional negative control remains bounded. No automatic retries; explicit disposition for infrastructure retry. Stop generator, bounded drain, stop owned services, export/check hashes, scoped Compose down without volume removal, release token; no prune.

## Extended or conditional (excluded from core budget)
- R08 (conditional, local): Reassignment-dependent contract; Effective cluster accounting/health/affinity/telemetry during reload/drain; final auth; No wrong accounting/eligibility/auth; amend exact cases from accepted evidence. Separate approval; NOT RUN.
- R09 (extended, Kubernetes): Real controller and platform; ResourceVersion expiry, pagination, API/registry/CNI, Windows/hybrid connectivity; Platform-specific pins, cost/support and thresholds separately approved. Separate plan/pins.
- R10 (extended, geographic): Geographic recovery; DNS caches/TTL, existing connections, identity/data dependency, lag; Application RTO/RPO and physical failover separately designed; no durability claim. Separate plan/pins.

## Acceptance gate
Exact revision and criteria/profile approval; separate permission for implementation/qualification; actual lock, controls, case enumeration, security and resources qualified before separate scientific authorization; results acceptance separately. No production design, product, upstream action or optional work implied.
