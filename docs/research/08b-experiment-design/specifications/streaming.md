# 8C.1 — Streaming and Classification

**PROPOSED / NOT RUN.** Separate owner acceptance of specification, thresholds and resources, then explicit execution/implementation authorization and scientific go/no-go after qualification. Independently executable; no other 8C package required. [Environment](../environment.md) · [Resources](../resources.md) · [Evidence](../evidence-standards.md) · [Traceability](../traceability.md) · [Matrix](../data/experiment-matrix.csv).

## Objective, controls and topology
A non-bypassable coarse guard and effective cap precede first body read. Select configured endpoint before routing; authorize final endpoint. Use incremental deterministic body generation, exact prefix replay, streamed sink hashes and commit ledger. XML disallow DTD/external resolver, bound prefix/token/depth; fail closed on ambiguous, late or unsupported discriminator/encoding. Prefix classification cannot guarantee late document validity; sink validates whole body before commit. The candidate requires an authoritative first discriminator defined by the synthetic contract, with no later override; the sink checks that authority and rejects duplicate/contradictory late fields before effects. If the real protocol allows late fields to change authorization or target, bounded prefix dispatch is not sufficient; reject that protocol shape or require a separately approved full-validation design. Record late duplicate separately from duplicate visible within prefix. Do not claim zero forwarding for malformed tails. Never use cluster reassignment or general automatic replay. Measure first read/lock state, first outbound byte, exact payload and phase deadlines. For large transfer tests use pairwise matrix: all sizes H1 C1 both directions; 10/150 MiB H1 C4; 100 MB and 100 MiB H2 C1; 100 MiB H2 C4; 100 MiB slow sink C1. Three paired trials per lane. Generate one request per slot; no payload files. If projected traffic or time exceeds cap, amend before science.

![Proposed traffic and failure topology](../assets/streaming.svg)

Both S/M functional lanes on same exact runtime and same resource profile. Positive native and direct/synthetic control; deliberate negative controls labeled separately. Characterization of native behavior distinct from candidate invariant acceptance; no change of threshold after observation. Three fresh process/state repetitions per case/variant/lane, paired order seeded; qualification freezes exact enumeration, request count, failure ordering and feasible schedule before science. All core cases mandatory unless explicitly amended; P1 core still required.

## Core hypotheses and procedures

### S01 — Transport identity
Trace: A2-V11;6A-V01;6C-V11;7A-V1. Comparator: Direct sink vs native forwarding.

Workload/fault: REST/JSON, SOAP 1.1/1.2; H1/H2 TLS and h2c where legal; 1 KiB/10 MiB; response/fault/trailers.

Proposed pass condition: Exact status, count, hash, negotiated protocol per leg; unsupported explicit. Repetitions: 3 x each supported cell, 10 small requests/cell. Group ceiling 15 min including both lanes.

### S02 — Bounded classification and final authorization
Trace: A2-V2;6A-V02;6C-V8;7B-V6. Comparator: Header/path routing vs pre-routing classifier.

Workload/fault: XML namespace/action, JSON discriminator, split UTF-8/16, duplicate/late key, DTD, malformed prefix, spoofed selector; roles A/B/anonymous.

Proposed pass condition: Zero wrong target, unauthorized forwards, accepted-body byte mismatch or resolver access; prefix <=64 KiB, deadline 2s; ambiguous/unsupported prefix fails closed; late duplicate cannot alter authority or commit. Repetitions: 3 x each fixture/lane. Group ceiling 15 min including both lanes.

### S03 — First-read effective limit
Trace: A2-V2;6A-V03;A6B-V5;7A-V3. Comparator: Native custom stage early read vs pre-read cap.

Workload/fault: 150 MiB cap ±1 byte and equal; known/unknown length, chunked/H2, Expect:100-continue, read-only feature, conflicting framing, compressed expansion reject.

Proposed pass condition: Known oversize never forwarded; unknown overrun aborted, zero sink commits; pre-read cap or deny; bounded prefix. Repetitions: 3 x each boundary/lane. Group ceiling 25 min including both lanes.

### S04 — Streaming resource slope
Trace: A2-V1;6A-V05;7A-V3;7B-V6. Comparator: Native vs header routing vs bounded prefix; direct sink control.

Workload/fault: 1 KiB,10 MiB,100000000 B,100 MiB,150 MiB; upload/download, C1/C4; H1/H2; selected 100 MiB slow sink 4 MiB/s.

Proposed pass condition: Exact hashes/counts; outbound starts before end inbound; proxy incremental RSS <=128 MiB at C4; growth 10 to 150 MiB <=64 MiB at same C; no spool; goodput median >=80% paired native. Repetitions: 3 paired trials per cell/lane; sparse latency not p99. Group ceiling 55 min including both lanes.

### S05 — Cancel and deadline
Trace: A2-V9;6A-V06;A6B-V2;7B-V4. Comparator: Native vs classified; no-fault control.

Workload/fault: Pause classifier/connect/headers/midupload/midresponse/client read, abort, shutdown; idle 3s, total 45s (slow 90s).

Proposed pass condition: Idle cancellation <=5s from last progress, total deadline +2s, cleanup <=5s; no leak; correct status/reset after headers. Repetitions: 3 x each phase/lane. Group ceiling 20 min including both lanes.

### S06 — Ambiguous commit and no replay
Trace: 6A-V07;A6B-V9;7B-V4. Comparator: One send vs explicit negative replay detector.

Workload/fault: Fail before body, midstream, postcommit before response; correlation ledger; H1/H2.

Proposed pass condition: Zero proxy-originated ambiguous resends; incomplete body never commits; postcommit outcome ambiguous. Repetitions: 3 x each phase/lane. Group ceiling 10 min including both lanes.

## Instrumentation, interpretation and stopping
Record offered/admitted/forwarded/terminal counts, rejection reasons, hashes/counts, ledger, per-stage monotonic timing and per-instance boot/generation; CPU throttling, cgroup and proxy RSS peak/current, GC/allocations, connections, active/queue high water at 1s plus event invariants. Report each repetition, p50/p95/p99 and N for adequately sampled windows, sparse transfer times and medians individually; ratios satisfy in each valid paired repetition, not pooled. Failure of candidate is evidence; failed positive control invalidates dependent results. Synthetic local topology not production SLO, physical/geo failover, incident frequency or application durability proof.

Core case ceiling 140 min; total 220 min incl 40 min prepare (cold bootstrap included), 15 min qualification, remaining export/cleanup/reserve. Traffic cap 80 GiB combined both lanes, 4000 total requests, 4 simultaneous streams, raw evidence <=2 GiB, compressed <=200 MiB. Precompute complete variant schedule and bytes incl warmup and both legs; stop if projected/actual cap cannot fit rather than silently omit required cells. Stop on wrong-target/security/oversubscription candidate evidence after preserving minimal counterexample, invalid control, OOM/kill, uncontrolled egress, missing telemetry or exhausted budget. Intentional negative control remains bounded. No automatic retries; explicit disposition for infrastructure retry. Stop generator, bounded drain, stop owned services, export/check hashes, scoped Compose down without volume removal, release token; no prune.

## Extended or conditional (excluded from core budget)
- S07 (extended, local): Direct forwarding parity; Policy/health/affinity/telemetry, fake invoker double serialize, H2 GOAWAY; No unsafe resend or accounting; explicit responsibility gaps; no payload logs. Separate amendment.
- S08 (extended, multi-host): Other protocols/hops; H3, upgrades, gRPC, MTOM, Windows, >150 MiB; Case-specific approved interoperability/resource bounds. Separate plan/pins.

## Acceptance gate
Exact revision and criteria/profile approval; separate permission for implementation/qualification; actual lock, controls, case enumeration, security and resources qualified before separate scientific authorization; results acceptance separately. No production design, product, upstream action or optional work implied.
