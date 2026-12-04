# Preliminary prioritized opportunities

Ranking is analytical judgment based on impact and overlap, not representative demand; no work authorized beyond documentary assessment.

| Priority | Candidate | Evidence / next documentary action |
|---|---|---|
| High | Early rejection diagnostics and streaming semantics | #2968 / open #1501 / closed #2731. Review issue comments, dependency versions, existing tests and approved S05 scope before proposing any later experiment delta; no spec change. |
| High | Drain completion observability / safe scale-in guidance | #2869/#2942. Reconcile runtime snapshot and destination counters with accepted 8A.2 findings; inspect source and existing tests; avoid weak-reference/GC contract assumption. |
| High | Evaluate YARPad reuse | #3034. Pinned docs, project and provider/LAN sources now inspected; prioritize actual activation semantics, warning suppression, security and package provenance. Add proposed comparator only; no product adoption. |
| Medium | Extension-author examples and contract docs | #1935/#2947. Document outgoing handler vs middleware vs transform, applicability, DI lifetime and trust. Check existing docs/issues and examples first. |
| Medium | Aggregation and dynamic endpoint examples | #2633/#2632. Check linked discussions/issues, separate endpoints, bounded fan-out and replay concerns; not broad core feature or standard plugin manager yet. |
| Medium | Container package/release clarity and diagnostics | #3082/#259/#2740/#2461. Verify current release/image status and documentation/triage gaps before proposals. |

Upstream status checks limited to metadata listed in claims.md, not duplicate search or full maintainer feedback; no final submission priority. Existing validated upstream correctness contributions remain unchanged.

Additional preliminary candidates from consolidated corpus:

| Priority | Candidate | Evidence / overlap |
|---|---|---|
| High | Fail-closed and startup readiness documentation/example | #2709, #1144; stable default panic and policy tests source verified. Compare accepted 6C, 7B, 8A.1 and current docs before proposing upstream changes. |
| High | Safe configuration/route decision preview | #880, #2182, #2566; adapt existing historical interception prototype; isolate simulation, redact secrets, verify no real effects and applied receipts. Reuse-first management interface work; not a product commitment. |
| Medium | Declarative policy registration sample | #2684; route policy string source verified; explicit config validation, policy lifetime and update semantics. No distributed counter promise. |
| Medium | Operational health/queue metrics guidance | #1124, #1870, #2204, #2232, #2282; verify existing metrics and versions, distinguish health state from capacity and protocol queueing. |

Status and duplication review pending; no implementation or new validation requirements authorized.

## Refined contribution disposition

- High: safe route preview, based on #880's existing two examples; do not reinvent interception, and do not expose unrestricted simulation on production data plane.
- High: compare YARPad as reusable management candidate; initial review identifies activation-event semantics and dependency security review as concrete diligence items, not proved defects.
- Medium: cohesive extension-author samples covering scoped services, order, applicability and testing (#1817/#1822/#2947/#2651); review current docs before proposing new content.
- Medium: external-auth integration sample using framework extension; #1561 shows repeated demand but code-first scope. Require secure failure policy and bounded auth latency; no selected implementation.
- Track existing #124, #1640, #1828, #261 instead of filing duplicate proposals. #900 and #2758 already merged; remove missing-schema/keyed-route feature candidates. #1834 generic conversion explicitly non-focus, prioritize custom endpoints over core change.
