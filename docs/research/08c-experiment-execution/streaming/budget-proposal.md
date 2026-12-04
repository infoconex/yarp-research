# 8C.1 — Full workload enumeration and proposed budget amendment

**PROPOSED / NOT RUN.** [Accepted specification](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/specifications/streaming.md), [evidence](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/evidence-standards.md), [resources](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/resources.md), [constrained amendment](https://github.com/infoconex/yarp-research/blob/b355f9446c86376ee441e87679415c70fea61a53/docs/coordination/8c-constrained-resource-amendment.md). Owner authorized enumeration/proposal, not budget change; [prior blocker](budget-feasibility.md) preserved.

## Schedule

[Cells](data/workload-cells.csv) enumerate fixture/role/framing/direction, concurrency, comparator-independent candidate expectations and byte bounds. [Schedule](data/scientific-schedule.csv) expands all cells across each comparator, both exact lanes, three independent fresh process/state repetitions. Seed 8101/8102/8103 (zero-based index from 8101). Order group, S/M lane, rep, listed cell, seeded comparator permutation (FNV-1a cell ID hash XOR seed, 32-bit LCG Fisher-Yates using 1664525 and 1013904223; same paired order both lanes). One trial at a time; C4 slots synchronized; sequential requests within S01 do not imply concurrent streams. No retry or omitted case. Stop and retain NOT RUN/ABORTED if required. [Group summary](data/budget-summary.csv).

| Group | Cells | Trials | Requests incl controls | Reserved GiB | Model min | Old cap min | Proposed cap min |
|---|---:|---:|---:|---:|---:|---:|---:|
| S01 | 12 | 144 | 1872 | 12.70 | 23.28 | 15 | 30 |
| S02 | 66 | 792 | 2376 | 0.27 | 60.45 | 15 | 70 |
| S03 | 37 | 444 | 1332 | 105.58 | 92.22 | 25 | 110 |
| S04 | 16 | 384 | 1224 | 84.98 | 183.31 | 55 | 215 |
| S05 | 16 | 192 | 576 | 11.27 | 84.04 | 20 | 100 |
| S06 | 6 | 72 | 252 | 2.12 | 21.56 | 10 | 25 |
| Total | 153 | 2028 | 7632 | 216.93 | 464.86 | 140 | 550 |

## Coverage and implementation choices

### S01 — Transport identity
3 application protocols (REST/JSON, SOAP 1.1/1.2) x H1 clear, H1 TLS, H2 TLS, h2c x direct/native x both lanes x 3. Both legs negotiate stated transport; symmetric legs selected, independent measurement; no asymmetric full factorial mandated. Ten sequential 1 KiB request/response or fault bodies (4 success/3 fault/3 trailer), three sequential 10 MiB request/response or fault bodies (one each). Proposed order: small success/fault/success/trailer, large success, small fault/success, large fault, small success/trailer/fault, large trailer, small trailer. Application faults are expected protocol responses, not injected infrastructure failures. Legal H1 trailers use chunked framing and advertised support, H2 trailing headers. Explicit unsupported evidence if illegal; no silent substitution or disabling TLS validation. Exact status/count/hash/protocol and direct control unchanged.

### S02 — Bounded classification/final authorization
46 fixture definitions, 66 fixture-role cells. Cross A/B/anonymous on canonical A/B SOAP11/12/JSON and both spoof directions for each format. Other parser/fault cases use authenticated intended role so authorization does not mask parsing; explicit pairwise role coverage, not full role cross for invalid fixtures. XML namespace/action, split UTF8 and UTF16 LE/BE; BOM/declaration mismatch/unsupported encodings; JSON UTF8-only contract with explicit UTF16 rejection; duplicate same/conflict within prefix and late; discriminator completion exactly 65536/+1 bytes; missing; DTD/internal/external; malformed prefix and tail; token/depth; spoof; 2s prefix deadline. Candidate parser design bounds 4096 encoded bytes/token and depth 32 proposed, not new acceptance criteria. Ordinary fixtures target 1 KiB, late/boundary <=128 KiB; exact malformed bytes and split positions to be frozen in fixture manifest. Reserve full 128 KiB input +1 KiB output even on reject. Pre/post small positive control for every trial. Header route comparator authoritative under its separate header contract, independently final-authorized; mismatch/invalid tail never commits. Candidate first discriminator controls target, untrusted selectors cannot override; classify wrong-target against correct comparator contract. Late malformed/duplicate may forward authorized first target but must never commit. External resolver sentinel isolated and count calls; no external DNS. Preserve zero wrong target, unauthorized forwards, accepted-body mismatch or resolver access, prefix <=64 KiB/2s.

### S03 — Effective first-read cap
Six framing cells x exact 150 MiB cap boundaries (157286399/157286400/157286401); H1 known/chunked with and without Expect:100-continue, H2 known/unknown. Two read-only states (effective known/unverified) x H1 known/chunked x boundaries; synthetic locked feature and real native early-read lock observation. Candidate deny locked feature before reading; no claim of changing read-only feature. Four malformed framing cells CL+TE, inconsistent duplicate CL, H2 too long/short; attribute Kestrel/guard reset or reject by evidence. Three gzip decoded boundary cells with wire <=1 MiB; reject unsupported compressed representation before expansion; generate incrementally, bounded sink, no files. Pre/post controls each trial, both modes; native characterization not candidate pass. Reserve full offered body even if reject. Known oversize never forwarded; unknown overrun aborted and zero commits; effective cap or deny before first read; bounded prefix.

### S04 — Streaming resource slope
16 accepted pairwise cells: all five sizes H1 C1 upload/download; H1 C4 10/150 MiB upload; H2 C1 decimal 100 MB and binary 100 MiB upload; H2 C4 100 MiB upload; H1 C1 100 MiB slow sink 4 MiB/s upload. Both directions specified for H1 C1 only; upload chosen for other cells to preserve comparable slope, not an exhaustive factorial. H2 large download not claimed; S01 covers H2 response transport. All four modes direct/native/header/prefix in each cell, both lanes/3 reps, 384 trials and 600 measured requests, one per slot. 1 KiB opposite-direction body allowance (bounded request discriminator for downloads). 15s paced 1 MiB warmup per active slot, same direction, 600 warmup requests; measure idle RSS before and post-warmup separately, do not hide growth; slow-sink post-control (warmup pre-control). 24 slow trials at 25s minimum. Preserve exact hash/count/early outbound, C4 RSS increment <=128 MiB, 10-to-150 MiB growth <=64 MiB same C, no spool, goodput >=80% paired native. Record sparse times/medians/per-pair ratios not p99. No shared warmup substitution without approval.

### S05 — Cancellation and deadlines
Six phases x idle and client abort; classifier, connect, headers, midupload, midresponse, client-read; shutdown upload/response; total45 continuous upload 100 MiB at 2 MiB/s, slow total90 continuous download 100 MiB at 1 MiB/s. H1/H2 paired coverage as register; native lacks classifier, label equivalent predispatch gate separately. Use event gates and actual backpressure not sleeps; candidate prefix 2s may precede idle 3s. Fault body upper bound 10 MiB each direction; total cells 100 MiB paced +1 KiB opposite. Pre/post controls; new instance after shutdown and verify retired process. Preserve idle <=5s from last progress, total <=47/92s, cleanup <=5s, no leak, proper status/reset after headers. Native characterization not candidate assertion; external harness stop never counts as successful candidate cancellation.

### S06 — Ambiguous commit/no replay
H1 TLS/H2 TLS x before-body/midstream/postcommit before response x one-send/negative replay x both lanes x 3. Before/after controls. Negative detector permits precisely one intentional synthetic proxy resend, counted separately even if initial body incomplete; attempt and ledger IDs detect replay, not merely duplicate commits. Candidate no proxy-originated ambiguous resend, incomplete body never commits, postcommit outcome ambiguous. Max 10 MiB request +1 KiB response per attempt. Stop unexpected resend or other safety breach.

## Accounting and budgets

Per row main payload sums request/response body bytes over slots. Add warmup, 2048 bytes per small pre/post control, one main body bound for intentional replay; add 16384 bytes bounded HTTP metadata/trailers per attempt per leg; multiply by 2 proxy or 1 direct. Budget full offered payload even if rejected/partial. Count client/direct/warmup/control requests and intentional replay attempts once, record forwarded attempts separately; measure offered/forwarded/terminal bytes per leg. Metadata allowance to enforce, not a proven packet-layer TLS overhead bound; record transport statistics separately. Preparation archive/build traffic separate from generated internal workload. 1 GiB=1073741824 bytes; decimal 100 MB=100000000. No payload spooling. Schedule integer bytes are reservations not observations.

Science **232926801408 bytes (216.93 GiB), 7632 requests** (3972 main, 600 warmup, 3024 before/after controls, 36 explicit negative replay). Qualification representative plan 116 attempts/10.57 GiB, cap 256 attempts/16 GiB including additional bounded controls. Total basis 7888 requests/232.93 GiB; +10% and round up to next 500 requests/10 GiB -> **9000 requests / 260 GiB**. Reserve not additional repetitions/retries/extended authorization; stop when projected/actual cap exhausted. Raw <=2 GiB/ZIP <=200 MiB unchanged; verify telemetry coverage and compression in qualification.

## Time and separate approvals

S04 warmups alone 384 x15s=96 min, plus slow transfers 24x25s=10 min, before other work; exceeds original 55 min under fresh-window interpretation. S05 both modes/lane/reps 12x(45+90)s=27 min deadline observation before setup/cleanup/other faults, exceeds original 20 min. These are planned control-window durations not measured host performance. Planning model per trial: 4s fresh process/state startup/drain, .15s per request, unpaced payload at assumed aggregate 16 MiB/s across slots, 15s warmup or zero, 25s slow sink instead of unpaced time, listed fault allowance (S02 deadline 4s; gzip 5s; S05 idle15s/abort+shutdown10s/total52/97s; S06 10s +5s negative replay). Allowances conservatively overlap some transfers. Group cap max(original, ceil(model x1.15 to 5 min)); not measured or per-trial cutoff. Overall 550 group minutes +40 prepare +15 qualification +25 export/cleanup/reserve = **630 min**. Qualification must measure startup, throughput, control timing/evidence rates and recalculate before science go/no-go. Stop if original or amended cap still infeasible. No timing threshold relaxed.

| Limit | Accepted | Proposed |
|---|---:|---:|
| Traffic | 80 GiB | 260 GiB |
| Requests incl qualification | 4000 | 9000 |
| Core groups total | 140 min | 550 min |
| Overall wall | 220 min | 630 min |
| Prepare/qualification | 40/15 min | unchanged |
| Science CPU/RAM | 4 CPU/4 GiB | unchanged |
| Prepare CPU/RAM | 2 CPU/4 GiB | unchanged |
| Extra swap/PIDs/backing disk | zero/<=512 science/>=40 GiB | unchanged |
| Evidence | 2 GiB raw/200 MiB ZIP | unchanged |

Owner authorized traffic proposal, not request/time changes; additional amendments separately require explicit acceptance. Preserve every required core group, size, C1/C4, both pins, 3 reps, controls and numeric criteria. Explicit interpretation choices (symmetric S01, pairwise role coverage, S04 upload choices, mixed S05 protocols, fixture bounds, full direct controls, fresh warmups) need owner acceptance; not silently reduced requirements. No actual harness, exact malformed fixtures/graph, build, runtime, resource measurement or feasibility proved. Analytical multidisciplinary review: security final authority and controls; performance full offered bytes and paired measurements; SRE isolation/headroom/no retries; architecture configured routing/no reassignment; ops scope retention. No independent human review. No host change or external spending. No shared writes.
