# Accepted research consolidation — 2026-12-03

Verified research snapshot 4228747866d21e018e7f20a396595ae4ccd3ffea, status reconciliation 19d22909917269f836f22fe8032fbbb31f2891c6. Closure records A1–4: d381a24b9526a84fb214ee0521f0366f91697c4f; 860ede3620db68487221723edb0b066632a65d65; 13bd620f9be3c1e50ec1027f38d7ec28549b37cb; 4228747866d21e018e7f20a396595ae4ccd3ffea. Accepted assessment revisions respectively 37bc34e868d6cc5595d2232ccbc6e169486cfdde, 67f6309af6b03c978ff0bcca1ea2587ee7c97e75, 973af4990218743acc617e149806830155d91d19, cd8cc294c9c5859ff6e14df075670421c8ff7a8f. See each activity README and evidence record under ../research/.

| Activity | Markdown | SVG | CSV | Total |
|---|---:|---:|---:|---:|
| 1 | 8 | 26 | 14 | 48 |
| 2 | 15 | 15 | 3 | 33 |
| 3 | 13 | 5 | 4 | 22 |
| 4 | 15 | 6 | 7 | 28 |

131 nonempty artifacts inventoried. Individual acceptance and closure commits verified. Central statuses reconciled; historical pending/unstarted text is historical. No material conflicting high-level recommendations identified in reviewed reports.

- A1: YARP 2.3.0 GA 644 days earlier at assessment, 185 open issues (152 older than two years), one listed code owner; selective meaningful development and maintenance, not abandonment. Release/support capacity and own-build contingency warrant assessment. Counts are accepted snapshot, not refreshed here.
- A2: 23 extension mechanisms; configured pipeline first, direct forwarding alternative. Native forwarding streams; custom stage precedes limits. Local health/counters/handlers, panic policy, config nontransactionality and stable size-only route equality omission constrain designs. Runtime effects require tests.
- A3: first validation #3083 and #1750; diagnostics, #2855 privacy, rewrites, #2255 metrics and #2838 docs are later contribution candidates. Avoid overlapping #3060/#3073 and already-covered #2291. At this historical A3 snapshot, no independently reproduced defects or authorized upstream action; see subsequent 8A.1 reconciliation below.
- A4: 23 cataloged projects/integrations; shortlist YA-RP-UI, ReverseProxy.Store (stable vs preview), ByProxy, YarpAdmin, FastGateway, Aneiang.Yarp. Existing patterns include local editing, revisions, rollback, ACK and shared counters. No inspected project demonstrates all fleet/security/geo/local-quota requirements. P06 discovery reuse; Aspire nightly image caveat; Aneiang Redis fails open; FastGateway local limiter and possible restarts. No universal absence claim.

## Remaining gaps and reconciliation

Streaming != measured 100 MB suitability (6A); shared counters != globally coordinated admission (6B); config ACK != active revision (5/6C); cluster pools != hard isolation (7A); health routing != geographic failover (7B); source corroboration != reproduction (8A). Stable and main differ; merged != released. Use final A4 comparisons over initial screens. Qualify all validation IDs by activity. No fork or new UI justified without further feasibility.

## Limitations

Inventory and closure records verified; executive summaries, evidence and selected detailed risks/handoffs read. Exhaustive per-artifact content audit exceeded tool-call limit; not performed. No independent tests, comprehensive security/license audit or human expert review. Historical snapshots retained; current status may change. Proposed workstreams and package boundaries approved, not technical solutions. At the A1–4 snapshot, no experiments, implementation or upstream contributions were authorized by that consolidation. Subsequent bounded experiment authorizations are recorded separately.


## Activity 8A.1 — accepted experimental reconciliation

Owner-accepted assessment [09c70d9ba7cff4ef277bfcd615855ea14b126398](https://github.com/infoconex/yarp-research/commit/09c70d9ba7cff4ef277bfcd615855ea14b126398); [formal closure af939a7fa44de62f4723119f01159439b9a89c57](../research/08a-upstream-validation/experiments/passive-health/closure.md). See [scientific review](../research/08a-upstream-validation/experiments/passive-health/execution/20261204T022400710Z-14120431/review.md) and [case summary](../research/08a-upstream-validation/experiments/passive-health/execution/20261204T022400710Z-14120431/case-summary.csv). Stable source 4154b6d1eaa0712597e3482f817b400b55268cae (2.3.0), pinned development 6ec4b30efe64088fc6861da0f27e5e69addc8221 (not a released version). 90/90 completed; 54 pass / 36 fail, 1746 assertions (1644 pass, 102 fail), 18/18 upstream baseline control results pass; identical case outcomes across both baselines and three repetitions per applicable lane. Failed prospective assertions establish counterexamples, not execution failure or production incidence.

- H1 reproduced: PH02/PH03 subsequent unhealthy transition lacks replacement deadline; original reset t10 rather than t16/t19. H2 controlled stale-callback action demonstrated (PH05), and earlier callback can reset later committed unhealthy state (PH06); no empirical OS race-frequency claim.
- H3 same-state non-extension preserved (PH04); H4 no contamination of live replacement state in tested cases (PH07/PH08), but captured callbacks can mutate detached state. No general shutdown/disposal quiescence guarantee.
- H5 confirmed in actual loopback routing: strict policy PH12 routes 5/10 to prematurely eligible destination; PH14 real transport-failure-rate policy produces early reset; PH13 intentional panic routing and PH15 independent active unhealthy exclusion remain distinct. Strict exclusion alone cannot prevent erroneous re-eligibility; do not treat active health as a generally proven mitigation.
- A3-V1 (#3083) validated and closed. A2-V6 partly resolved: passive-health defect reproduced and routing impact confirmed; broader operational recovery and deployment hypotheses remain for 8C.3 under separate approval. A3-V2 / A2-V7 (#1750) remain pending 8A.2.
- Implications for future 8B/8C.3 design: distinguish intended panic from premature eligibility; use pinned builds, generation/deadline counterexamples and separate active/passive signals as evidence inputs. Do not assume corrected behavior or broaden planned scenarios without applicable approval.
- Evidence is the accepted package review, not an independent rerun by coordination. Review records 370/370 export and 327/327 container checksum comparisons, owner-retained original ZIP, pinned identity and successful resource cleanup. Preparation showed reclaim pressure (16970 cgroup max events and a small observed peak above 4 GiB), zero OOM/kills; do not extrapolate resource sufficiency to 8A.2.
- Upstream issue #3083 [draft](../research/08a-upstream-validation/experiments/passive-health/upstream/issue-3083-comment-draft.md) remains deferred, not posted. No fix design/implementation, submission or production decision authorized. No earliest affected release, later-version status, real-world incidence, performance, or fix effectiveness established.

Recorded 8A.1 resource release satisfies the sequential gate under 63c6f545d8452bf6e2088bcc0b4655a7420fdc6a. 8A.2 must confirm live engine availability and qualify its own package. Parent 8A experimental integration remains open; original planning acceptance unaffected. Unrelated workstream status not changed.


## Activity 5–7 and 8B accepted reconciliation

Six predecessor research closures verified in [8B traceability](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/traceability.md), exact assessment/closure pairs recorded in [experiment readiness](experiment-readiness.md). Activities 5, 6A–6C and 7A–7B closed; parent 6 and 7 research reconciliation complete. No implementation or product/architecture commitment inferred.

8B [accepted assessment 1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a](https://github.com/infoconex/yarp-research/commit/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a); [formal closure 4ee268fae42f3c2a08feafe8d9a926e879ae98f1](../research/08b-experiment-design/README.md). All three separately approvable specifications, numerical acceptance criteria, resource profiles, environment deltas and limitations accepted, not execution. Verified 25 groups (18 core, six extended, one conditional), no experimental findings. Traceability, detailed criteria and priorities remain in pinned [matrix](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/data/experiment-matrix.csv) and [specifications](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/README.md); core hypotheses address bounded secure streaming/classification, isolated admission and coordinated local rights, independent configuration/health/recovery eligibility. R03 incorporates accepted #3083 without reproducing or fixing it again. R08 conditional on relevant accepted #1750 results and separate amendment; unrelated core independent. Extended real infrastructure and optional work separately gated.

Current 8A.2 remains open at snapshot 4cb2ccb9e4736bdd4151732273757f0fca80ee42. Initial and intermediate unit qualification passed; all candidate methods authored, final build/runtime and scenario controls pending, 132 scientific repetitions NOT RUN. Latest qualification cleanup not final release. No live resource inspection; last 7.61 GiB engine RAM insufficient for full 8C 8 GiB aggregate and below recommended 12 GiB engine plus reserve. Accepted resource profiles, isolation and scheduling described in [readiness](experiment-readiness.md); no resize, new engine, resource token or execution granted. Serial default after 8A.2 release. Full core 700 min ceiling, 220 GiB traffic, 700 MiB ZIP. Budget feasibility remains unqualified, not a runtime prediction.

Maintain explicit package implementation/qualification authorization, qualified resource token, separate scientific go/no-go and formal results acceptance. No 8C launch, production implementation, fix, upstream action, or optional infrastructure approved by coordination. Preserve all accepted records. Overall Activity 8 integration remains open.
