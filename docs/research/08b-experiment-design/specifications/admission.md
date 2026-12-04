# 8C.2 — Admission and Isolation

**PROPOSED / NOT RUN.** Separate owner acceptance of specification, thresholds and resources, then explicit execution/implementation authorization and scientific go/no-go after qualification. Independently executable; no other 8C package required. [Environment](../environment.md) · [Resources](../resources.md) · [Evidence](../evidence-standards.md) · [Traceability](../traceability.md) · [Matrix](../data/experiment-matrix.csv).

## Objective, controls and topology
Open-loop generator records scheduled arrivals, lag and missed arrivals; avoid coordinated omission. Heavy permit covers upload, downstream work and response until terminal completion. Separate rate tokens, reusable slots, queue units, bytes, CPU and connections. Disable metadata cannot bypass independent guard. Compare equal aggregate proxy budgets in shared vs split topology. Count grant, active, unspent and unknown reservations by boot/generation; unknown is a disjoint reserved bucket, not double counted. Authority candidate is single synthetic actor; no consensus or product claim. Expiry denies new admissions but does not reclaim active work. Fairness only when equally weighted tenants continuously demand service. Freeze protected light arrival rate, reserve, service time and eligibility before A05; count all scheduled protected arrivals within reserve (including missed, rejected and timed-out) in success denominator. Excess offered traffic is measured separately, not removed after observation. A04 is a bounded synthetic comparison, not a justification to deploy dynamic rights or a real coordinator. Use 10 MiB heavy uploads, 1 KiB replies in A02; slow download subcase uses 10 MiB replies. Count both legs and warmup; report intentional denies separately from unexpected failures.

![Proposed traffic and failure topology](../assets/admission.svg)

Both S/M functional lanes on same exact runtime and same resource profile. Positive native and direct/synthetic control; deliberate negative controls labeled separately. Characterization of native behavior distinct from candidate invariant acceptance; no change of threshold after observation. Three fresh process/state repetitions per case/variant/lane, paired order seeded; qualification freezes exact enumeration, request count, failure ordering and feasible schedule before science. All core cases mandatory unless explicitly amended; P1 core still required.

## Core hypotheses and procedures

### A01 — Rate, slots, queue and permit life
Trace: A2-V8;A6B-V1;A6B-V2;A6B-V4;A6B-V5;A6B-V10. Comparator: Bounded offered load without limiter vs framework limiter vs independent guard.

Workload/fault: Heavy C4 light C8; Q0/Q4 wait250ms; token bucket heavy20/s burst10 light80/s burst20; queued/granted cancel, error, upgrade, metadata disable, tenant-key flood.

Proposed pass condition: Zero C/Q breach, leak or bypass; acquired=terminal+active; rate <= burst+refills; 429 caller/503 capacity; reject p99<=500ms; cleanup<=5s. Repetitions: 3 x60s/mode/lane +20 gated cases x3. Group ceiling 25 min including both lanes.

### A02 — Bulkhead and fairness
Trace: A2-V8;A6B-V3;A6B-V10;7A-V2;7B-V6. Comparator: Shared cluster/process vs distinct clusters vs capped separate processes; light-only reference.

Workload/fault: Light1KiB 25rps; heavy10MiB at2MiB/s, 8 competing streams; 80/20 tenant mix; two equally weighted backlogged tenants.

Proposed pass condition: Light p95<=2x solo and <=250ms; >=99% scheduled protected light requests succeed at target load; unexpected errors<=1%; zero hard cap breach; each equally weighted continuously backlogged eligible tenant >=40% grants (nonzero grants to both); report rejects separately. Repetitions: 3 x120s/mode/lane, >=3000 scheduled light/window. Group ceiling 60 min including both lanes.

### A03 — Static slices and generation churn
Trace: A6B-V6;A2-V12;7A-V6;7B-V2. Comparator: Uncoordinated C8 each vs disjoint 4+4 global C8.

Workload/fault: Restart, surge, drain, shrink, missing generation, active old work.

Proposed pass condition: Sum active+unspent+unknown reserved rights <=8; no stale grant; withhold uncertain capacity; no TTL reclaim. Repetitions: 3 x event ordering/lane. Group ceiling 15 min including both lanes.

### A04 — Coordinated local rights
Trace: A6B-V8;A6B-V6;7B-V2. Comparator: Static vs synthetic single authority (no external store).

Workload/fault: C8, 4+4; delayed/lost/duplicate grant/release, outage, partition, restart, skew ±30s, work beyond expiry, fence/ack.

Proposed pass condition: Zero duplicate/overlapping rights or regrant outstanding slots; expired lease prevents new admits; local ceiling intact; record stranded capacity; no per-request authority call. Repetitions: 3 x deterministic schedule/lane. Group ceiling 20 min including both lanes.

### A05 — Survivor capacity and ramp
Trace: A6B-V9;7B-V1;7A-V5;7A-V6;A2-V12. Comparator: Logical regions fixed independent limits vs unsafe redistribution under guard.

Workload/fault: Region loss t60, reroute 2x offered, retry once only explicit pre-admission denial with jitter; restore t120 ramp25/50/100%.

Proposed pass condition: Caps intact; light p95<=2x solo and <=250ms at admitted load; >=99% success for protected light demand within predeclared survivor reserve; unexpected errors<=1%; attempts/original<=2; no duplicate commits; recovery<=30s stable input. Repetitions: 3 x180s/mode/lane. Group ceiling 45 min including both lanes.

## Instrumentation, interpretation and stopping
Record offered/admitted/forwarded/terminal counts, rejection reasons, hashes/counts, ledger, per-stage monotonic timing and per-instance boot/generation; CPU throttling, cgroup and proxy RSS peak/current, GC/allocations, connections, active/queue high water at 1s plus event invariants. Report each repetition, p50/p95/p99 and N for adequately sampled windows, sparse transfer times and medians individually; ratios satisfy in each valid paired repetition, not pooled. Failure of candidate is evidence; failed positive control invalidates dependent results. Synthetic local topology not production SLO, physical/geo failover, incident frequency or application durability proof.

Core case ceiling 165 min; total 270 min incl 40 min prepare (cold bootstrap included), 15 min qualification, remaining export/cleanup/reserve. Traffic cap 100 GiB combined both lanes, 250000 total requests, 32 offered streams, protected caps per case, raw evidence <=2 GiB, compressed <=250 MiB. Precompute complete variant schedule and bytes incl warmup and both legs; stop if projected/actual cap cannot fit rather than silently omit required cells. Stop on wrong-target/security/oversubscription candidate evidence after preserving minimal counterexample, invalid control, OOM/kill, uncontrolled egress, missing telemetry or exhausted budget. Intentional negative control remains bounded. No automatic retries; explicit disposition for infrastructure retry. Stop generator, bounded drain, stop owned services, export/check hashes, scoped Compose down without volume removal, release token; no prune.

## Extended or conditional (excluded from core budget)
- A06 (extended, multi-host): Real coordination dependency; Timeout before/after execution, lost writes, hot key, split brain, TTL; Local caps intact; approved soft deviation and lease safety contract; no strict counter claim. Separate plan/pins.
- A07 (extended, Kubernetes): Physical placement and elasticity; Node loss, HPA lag, pending pods, rollout overlap; Actual placement, aggregate rights, approved platform thresholds. Separate plan/pins.

## Acceptance gate
Exact revision and criteria/profile approval; separate permission for implementation/qualification; actual lock, controls, case enumeration, security and resources qualified before separate scientific authorization; results acceptance separately. No production design, product, upstream action or optional work implied.
