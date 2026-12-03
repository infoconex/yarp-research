# Activity 6A — Protocols, routing and streaming

**Status: Research assessment ready for owner acceptance (2026-12-03). Not accepted or closed.** No experiments or implementation authorized or performed.

## Conclusion
YARP is a credible extension-first candidate for HTTP/REST/SOAP transport and large-body forwarding. Source evidence establishes streaming mechanics, not production capacity. Prefer header/path routing when the contract is authoritative; otherwise evaluate bounded early classification with exact byte preservation, preferably selecting a configured endpoint before forwarding. Use direct forwarding as an alternative when configured routing cannot safely express the dispatch. Never use general automatic replay of non-idempotent streams. No fork or third-party adoption selected.

Critical finding: both source baselines place LimitsMiddleware **after** custom proxy middleware. A body read can lock the server feature, leaving an earlier limit active (too low or too high). Enforce effective bounds and admission before inspection; stable route equality also omits MaxRequestBodySize, corrected on development main. The current stable release is v2.3.0 (2025-02-27); the pinned development baseline is not a released 3.0 preview.

![Configured request flow and limit boundary](assets/request-flow.svg)

## Deliverables
- [Baseline and evidence](evidence.md)
- [Protocol, routing and streaming assessment](assessment.md)
- [Design alternatives](alternatives.md)
- [Capability matrix](data/capabilities.csv)
- [Risk register](risk-register.md)
- [Proposed validation requirements](validation.md)
- [Review, handoffs and acceptance checklist](review.md)

## Acceptance boundary
The assessment answers all assigned areas at bounded documentary/source depth. Runtime behavior under 100 MB+ load, parser correctness, end-to-end resource bounds, full protocol interoperability, and side-effect recovery are not established. No claims of independent test execution or human peer review. No shared files or other workstreams may be changed. Formal acceptance, implementation, experiment execution, production architecture, and upstream submission remain separate gates.
