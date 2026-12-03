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
- A3: first validation #3083 and #1750; diagnostics, #2855 privacy, rewrites, #2255 metrics and #2838 docs are later contribution candidates. Avoid overlapping #3060/#3073 and already-covered #2291. No independently reproduced defects or authorized upstream action.
- A4: 23 cataloged projects/integrations; shortlist YA-RP-UI, ReverseProxy.Store (stable vs preview), ByProxy, YarpAdmin, FastGateway, Aneiang.Yarp. Existing patterns include local editing, revisions, rollback, ACK and shared counters. No inspected project demonstrates all fleet/security/geo/local-quota requirements. P06 discovery reuse; Aspire nightly image caveat; Aneiang Redis fails open; FastGateway local limiter and possible restarts. No universal absence claim.

## Remaining gaps and reconciliation

Streaming != measured 100 MB suitability (6A); shared counters != globally coordinated admission (6B); config ACK != active revision (5/6C); cluster pools != hard isolation (7A); health routing != geographic failover (7B); source corroboration != reproduction (8A). Stable and main differ; merged != released. Use final A4 comparisons over initial screens. Qualify all validation IDs by activity. No fork or new UI justified without further feasibility.

## Limitations

Inventory and closure records verified; executive summaries, evidence and selected detailed risks/handoffs read. Exhaustive per-artifact content audit exceeded tool-call limit; not performed. No independent tests, comprehensive security/license audit or human expert review. Historical snapshots retained; current status may change. Proposed workstreams and package boundaries approved, not technical solutions. No experiments, implementation or upstream contributions authorized by this coordination.
