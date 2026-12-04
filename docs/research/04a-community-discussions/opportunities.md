# Preliminary prioritized opportunities

Ranking is analytical judgment based on impact and overlap, not representative demand; no work authorized beyond documentary assessment.

| Priority | Candidate | Evidence / next documentary action |
|---|---|---|
| High | Early rejection diagnostics and streaming semantics | #2968 / open #1501 / closed #2731. Review issue comments, dependency versions, existing tests and approved S05 scope before proposing any later experiment delta; no spec change. |
| High | Drain completion observability / safe scale-in guidance | #2869/#2942. Reconcile runtime snapshot and destination counters with accepted 8A.2 findings; inspect source and existing tests; avoid weak-reference/GC contract assumption. |
| High | Evaluate YARPad reuse | #3034. Inspect actual default branch tree, release/package/source mapping and security. Add proposed comparator only; no product adoption. |
| Medium | Extension-author examples and contract docs | #1935/#2947. Document outgoing handler vs middleware vs transform, applicability, DI lifetime and trust. Check existing docs/issues and examples first. |
| Medium | Aggregation and dynamic endpoint examples | #2633/#2632. Check linked discussions/issues, separate endpoints, bounded fan-out and replay concerns; not broad core feature or standard plugin manager yet. |
| Medium | Container package/release clarity and diagnostics | #3082/#259/#2740/#2461. Verify current release/image status and documentation/triage gaps before proposals. |

Upstream status checks limited to metadata listed in claims.md, not duplicate search or full maintainer feedback; no final submission priority. Existing validated upstream correctness contributions remain unchanged.

Additional preliminary candidates from consolidated corpus:

| Priority | Candidate | Evidence / overlap |
|---|---|---|
| High | Fail-closed and startup readiness documentation/example | #2709, #1144; stable default panic and policy tests source verified. Compare accepted 6C, 7B, 8A.1 and current docs before proposing upstream changes. |
| High | Safe configuration/route decision preview | #880, #2182, #2566; investigate controlled no-egress preview, validated immutable snapshots, applied receipts. Reuse-first management interface work; not a product commitment. |
| Medium | Declarative policy registration sample | #2684; route policy string source verified; explicit config validation, policy lifetime and update semantics. No distributed counter promise. |
| Medium | Operational health/queue metrics guidance | #1124, #1870, #2204, #2232, #2282; verify existing metrics and versions, distinguish health state from capacity and protocol queueing. |

Status and duplication review pending; no implementation or new validation requirements authorized.
