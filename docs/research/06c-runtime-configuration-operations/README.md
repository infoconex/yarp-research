# Activity 6C — Runtime configuration and operations

**Status: bounded research ready for owner acceptance; not accepted or closed.** 2026-12-03. No experiments, implementation, product selection or production architecture commitment.

YARP provides substantial local operational mechanisms but not a distributed operational contract. Prefer the configured pipeline and existing .NET discovery integration. The central gap is trustworthy runtime reconciliation, not another generic configuration provider.

- Publication, delivery, loading, validation, applied notification, observed effective state, health and draining are distinct. Apply-time failure can leave partial changes; no general rollback transaction.
- Stable 2.3.0 omits MaxRequestBodySize from route equality; pinned development includes it. Size-only update may be acknowledged without rebuilding the route; source inference, not reproduced.
- Additional finding: ResolvedProxyConfig lacks an explicit RevisionId at both source baselines; default interface identity is a GUID associated with the wrapper. Provider and listener revision identities may differ. Validate correlation explicitly.
- HealthyOrPanic can send traffic to all unhealthy destinations; HealthyAndUnknown includes Unknown. Neither enforces maintenance, capacity or safe drain.
- Microsoft service discovery is a reuse candidate; stale endpoints, TLS authority and connection lifecycle remain separate concerns.
- AuthN/Z, credentials, connection generations and telemetry require explicit host/operational contracts.

![Configuration lifecycle](assets/configuration-lifecycle.svg)

## Report
- [Baseline and evidence](evidence.md)
- [Configuration lifecycle and runtime contracts](runtime-configuration.md)
- [Discovery, health and maintenance](health-discovery.md)
- [Security, credential rotation and observability](security-observability.md)
- [Capability matrix](data/capability-matrix.csv)
- [Risk register](data/risk-register.csv)
- [Proposed validation](validation.md)
- [Review, alternatives, handoffs and acceptance](review.md)

Acceptance concerns bounded source research and documented limitations only. No production readiness established.
