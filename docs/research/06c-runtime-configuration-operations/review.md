# Review, recommendations and handoffs

Prefer configured YARP and existing .NET integrations with small operational adapters; durable external configuration and secrets where warranted. Compare static/file provider (low complexity, limited rollout assurance), memory/custom provider (flexibility, owns ordering/persistence), existing stores/controllers (reuse patterns, verify ACK and security), immutable process replacement (stronger generation boundaries, rollout cost). Direct forwarding only where justified, independently rebuild operational policy. Avoid distributed consensus on request path for status reporting. No product or architecture adopted, no fork recommended until upstream correctness tests and maintainer direction. Bounded ecosystem review not universal absence claim.

| Analytical role | Challenge and disposition |
|---|---|
| Architecture | Separate desired, callback and observed effective; explicit partial/unknown states |
| .NET | Nontransactional apply, equality and wrapper identity require tests; nonthrowing listeners |
| Networking | DNS refresh, TLS authority and pooled connection lifetime distinct |
| Infrastructure/Kubernetes | Readiness and termination hooks not drain proof; fence missing instances |
| SRE | Quarantine partial state, verify recovery; no false green on telemetry loss |
| Security | Config changes privileged; revocation overrides LKG; protect trust/egress |
| Performance | Probe/exporter/handler churn uses resources; counters not permits; cap telemetry |
| Maintenance | Reuse P06; preserve stable/main distinction; separate #1750/#3083 hypotheses |
| Operations | Admission cutoff and ledger, forced deadline outcome, reopen under generation |

Roles are analytical perspectives, not human independent reviews. Matrix rows describe capabilities with overlapping layers intentionally. Risk priority High = potential wrong routing/security exposure/major outage/false assurance; Medium = principally diagnostic/cost/compatibility degradation; no probability estimate. Evidence IDs in evidence.md, validation IDs in validation.md (slash abbreviates multiple same-prefix IDs in risk CSV).

Handoffs: Activity 5 expose revision/callback/effective/health/unknown and drain/credential receipts, no UI design here. 6A size equality/early limits/in-flight streaming; 6B admission barrier/ledger, health separate from capacity. 7A readiness, process replacement, discovery watch, secret/key/TLS lifecycle, probe resource competition and host matrix. 7B instance fencing, partitions, stale/revocation and per-instance reconciliation. 8A uses A3-V1/V2 separately; 8B/8C.3 use proposed 6C-V1–V11 after acceptance and authorization. Central coordinator owns shared registry. No concurrent activity findings consumed.

## Acceptance
- [x] Approved scope, four closure ancestors, both upstream baselines, current release and main verified.
- [x] All required scope covered at bounded source depth; Microsoft and existing ecosystem considered.
- [x] Matrix, risk register, runtime contracts, three SVG diagrams, evidence, validation and handoffs supplied.
- [x] No experiment, implementation, new repo, upstream contact or architecture commitment.
- [ ] Independent runtime validation, comprehensive dependency/security audit, complete ABI diff, exhaustive upstream discussion/test review: outside scope.
- [x] Explicit owner acceptance; formally closed 2026-12-03 at accepted assessment revision `6b02d78a286a7ebc32c7839f14fbfd5b505aa41d`. See [closure record](README.md#owner-acceptance-and-formal-closure).

Limitations: selected upstream source excerpts and accepted predecessor evidence, not every test assertion independently reread; documentation search excerpts; no exhaustive external link crawl. SVGs conceptual, not measured; source structure/relative links/CSV widths checked; visual rendering in light/dark not performed. Artifact grouping and qualitative priorities chosen autonomously within approved scope. Commit verification reported separately in execution response.
