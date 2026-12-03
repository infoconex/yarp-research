# Activity 2 — Source code architecture and extension points

**Status: Complete — owner accepted and formally closed 2026-12-03.**

Stable: [YARP 2.3.0](https://github.com/dotnet/yarp/tree/4154b6d1eaa0712597e3482f817b400b55268cae); development: [pinned main](https://github.com/dotnet/yarp/tree/6ec4b30efe64088fc6861da0f27e5e69addc8221). See [baseline](baseline.md).

## Executive summary

**Recommendation: continue extension-first research using the released configured proxy pipeline where practical, with direct forwarding as a supported alternative for genuine routing constraints.** No demonstrated requirement mandates a fork. No production authorization.

![Component architecture](assets/repository-components.svg)

Key findings:

- YARP is a host-composed ASP.NET Core library, not a mandatory standalone appliance; the core, executable, Kubernetes toolkit and telemetry package are separate.
- Default proxy pipeline order is initializer, affinity, load balancing, passive health wrapper, limits, terminal forwarding. Health availability is calculated separately; passive outcome runs after forwarding. The custom callback must explicitly install required built-ins.
- Default HealthyOrPanic can route to all unhealthy destinations; choose availability semantics deliberately. Counters and pools are local, not capacity reservations or hard resource isolation.
- Config providers and change listeners are strong management seams. Validation precedes application, but sequential runtime updates and live destination state do not establish a transaction or complete request graph immutability.
- Core forwarding streams via pooled buffers (64 KiB rent request); default activity timeout is 100 s of inactivity, connect timeout 15 s. Large payload performance and backpressure require tests. Body inspection must preserve bytes and establish limits before reading; LimitsMiddleware is after the custom stage.
- 23 catalogued extension mechanisms including framework composition; lifetime, concurrency, supported vs public/implementation-dependent behavior distinguished. Public reassignment has policy/accounting caveats (#1750).
- Main is configured 3.0.0-preview.1, targets net10.0, not a released preview. The availability method is renamed; async probe factory method added; stable route equality omits MaxRequestBodySize (main fixes equality), and main differs in timeout handling. Selected changes verified; no full ABI assessment.
- 15 qualitative risks and 13 candidate validation questions. No tests executed or production results claimed.

## Report

| Document | Scope |
| --- | --- |
| [baseline.md](baseline.md) | Version, scope and governance |
| [repository-architecture.md](repository-architecture.md) | Projects, assemblies, dependencies, build, tests and samples |
| [request-pipeline.md](request-pipeline.md) | Detailed request flow and middleware |
| [configuration-architecture.md](configuration-architecture.md) | Snapshots, validation, changes and in-flight state |
| [forwarding-and-streaming.md](forwarding-and-streaming.md) | Streaming, limits, timeouts, errors and client pools |
| [extension-points.md](extension-points.md) | 23 extension mechanisms and contracts |
| [runtime-state-and-isolation.md](runtime-state-and-isolation.md) | State ownership and boundaries |
| [version-compatibility.md](version-compatibility.md) | Stable vs development and selected API changes |
| [management-implications.md](management-implications.md) | Management and operational seams |
| [risk-register.md](risk-register.md) | Qualitative risk register |
| [validation-questions.md](validation-questions.md) | Future experiment questions |
| [research-handoffs.md](research-handoffs.md) | Activities 3–8 inputs |
| [multidisciplinary-review.md](multidisciplinary-review.md) | Challenge and recommendations |
| [evidence.md](evidence.md) | Evidence and limitations |

## Acceptance boundary

The assessment covers every approved scope area at bounded source-research depth. It is not an exhaustive API inventory/semantic diff or measured validation. Upstream tests were located and selected assertions inspected, never executed. No product code, upstream changes, experiments, or subsequent activities initiated. No shared repository files modified. All unresolved risks remain documented. Separate owner acceptance received; see the closure record below.

## Owner acceptance and formal closure

- **Decision date:** 2026-12-03.
- **Accepted assessment revision:** [67f6309af6b03c978ff0bcca1ea2587ee7c97e75](https://github.com/infoconex/yarp-research/commit/67f6309af6b03c978ff0bcca1ea2587ee7c97e75).
- **Disposition:** Approved and formally closed, including the architecture assessment, recommendations and documented limitations.
- **Scope:** Bounded source-based research only; not approval of production readiness, a permanent fork, implementation, experiments, upstream submissions or subsequent activities.

Owner instruction:

> I approve the final Activity 2 architecture assessment, recommendations and documented limitations. Record my acceptance, commit and verify formal closure. Do not initiate any subsequent activity.

The 15 architectural risks and 13 proposed validation scenarios remain documented. Acceptance does not resolve the risks or establish runtime verification. No subsequent activity is initiated by this closure. Independently authorized parallel research is unaffected. Shared project status documents remain untouched for central coordination.
