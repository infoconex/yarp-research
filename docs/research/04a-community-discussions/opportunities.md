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
