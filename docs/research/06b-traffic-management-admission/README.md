# Activity 6B — Traffic management and admission control

**Status: Complete — owner accepted and formally closed 2026-12-03.** Assessment 2026-12-03. Research only; no tests, code, deployment, or production architecture approval.

## Executive disposition

Prefer ASP.NET Core process-local rate and concurrency controls with YARP configured endpoints, independent workload admission pools and explicit rejection semantics. Treat globally coordinated local budgets as a conditional research candidate only when static allocation or tenant ownership cannot satisfy documented global requirements. Redis request counters are not concurrency reservations, and neither is a load-balancer count. Protect downstream and gateway resources independently; no fork is indicated by reviewed evidence.

- Rate controls bound arrivals, concurrency controls bound simultaneous work; queue, byte and bandwidth controls have separate units and lifetimes.
- Acquire before expensive work, bound classification and queue waits, retain concurrency permits through the protected stream, release on all terminal paths.
- ASP.NET Core global limiter is process-local. Disable metadata bypasses it. Sequential global/endpoint waiting can hold earlier permits; no cross-tenant fairness or all-or-nothing reservation is inherent.
- Separate YARP clusters provide logical handler/state separation; strict infrastructure isolation needs independently enforced resource boundaries.
- Shared Redis counters are useful for soft aggregate rate policies, with explicit degradation; they cannot guarantee strict global allocation under asynchronous replication and partition.
- Static nonoverlapping allocations can bound global capacity with no online coordinator. Dynamic allocation introduces fencing, expiry, in-flight reconciliation and safe ownership transfer.
- 429 for caller-policy exhaustion; 503 for service capacity or unavailable admission dependency; use Retry-After only when defensible. Never automatically replay ambiguous non-idempotent streamed work.

![Admission and permit lifecycle](assets/admission-lifecycle.svg)

![Partition and safe capacity accounting](assets/partition.svg)

## Deliverables

- [Assessment and policy design](assessment.md)
- [Distributed alternatives and failure semantics](distributed-policies.md)
- [Evidence and baseline](evidence.md)
- [Capability matrix](data/capabilities.csv) and [policy comparison](data/policies.csv)
- [Failure and risk register](data/risks.csv)
- [Validation requirements, review and handoffs](validation-and-review.md)

## Acceptance checklist

- [x] Approved specification retrieved; initial HEAD and A1–4 accepted closures verified; no prior owned files at initial snapshot.
- [x] Stable and development YARP revisions resolved; latest GA and current upstream HEAD refreshed.
- [x] Capability and policy comparison, lifecycle and partition diagrams, failure semantics, risks, validation proposals and handoffs documented.
- [x] Source and selected upstream test assertions inspected; ecosystem source sampled; no empirical claims.
- [x] Owner accepts exact committed bounded assessment and limitations.
- Separate approval remains required for experiment specifications/execution, product adoption, architecture, implementation or upstream submission; not authorized by this closure.

No integration dependency beyond accepted A1–4. A6A/6C, 7A/7B and 8B will reconcile their own findings. No concurrent preliminary findings consumed. See evidence for limitations. Central coordination owns shared status.

## Owner acceptance and formal closure

- **Decision date:** 2026-12-03.
- **Accepted assessment revision:** [cd6a0be1d1bca8f7f56a3b59f3502a3a1600f7f9](https://github.com/infoconex/yarp-research/commit/cd6a0be1d1bca8f7f56a3b59f3502a3a1600f7f9).
- **Disposition:** Owner explicitly approved the final Activity 6B assessment, recommendations and documented limitations; bounded research is complete and formally closed.
- **Scope:** Process-local admission and independent processing pools as the preferred starting point; distributed coordination only where justified by demonstrated requirements. Acceptance is of the research recommendations, not a production architecture or product selection.
- **Limitations retained:** Source and selected test assertion inspection only; no experiments executed. Some predecessor documents reviewed in excerpts, external links not exhaustively audited, SVGs structurally checked but not independently rendered, and analytical multidisciplinary review is not independent human review. Proposed validation requirements and unresolved risks remain as documented.
- **Authorization boundary:** No experiments, implementation, subsequent activity initiation, upstream submission or production commitment authorized. Shared status reconciliation remains with central coordination.

Closure records acceptance only; the other nine assessment artifacts remain unchanged from the accepted revision.
