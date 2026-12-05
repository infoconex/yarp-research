# YARP Research

**Owner-approved [execution simplification](docs/coordination/8c-execution-simplification.md) (2026-12-05):** independent runs have fresh per-run bounds, no historical debits; routine diagnosed corrections/restarts within standing authority require no repeated owner or coordinator approval. Exact binding, resource isolation, fresh reviewed preflight, safety and separate science authorization retained. 8C.1 8C1-QUAL-20261205-06 active for preparation/qualification only; 8C.2/8C.3 remain unauthorized.

**Owner-approved [preparation memory reduction](docs/coordination/8c-preparation-memory-amendment.md) (2026-12-04):** 2 CPU/2 GiB/256 PID preparation, no extra swap, for all 8C packages; 4 CPU/4 GiB qualification/science unchanged. 8C.1 2 GiB preparation succeeded; partial qualification inconclusive; 8C1-QUAL-20261205-06 standing preparation/qualification authorized. Science unauthorized.

**Owner-approved [operational timing amendment](docs/coordination/8c-operational-timing-amendment.md) (2026-12-04):** operational phase/group/package durations are planning estimates only; cumulative time enforcement removed. Scientific timing criteria, non-time resource limits, safety controls and separate authorization gates remain. Five former 8C.1 tokens retired; 8C1-QUAL-20261205-06 active for preparation/qualification only.

An independent engineering project focused on [YARP (Yet Another Reverse Proxy)](https://github.com/dotnet/yarp), a reverse proxy library for .NET.

The goal is to understand YARP's capabilities and limitations, evaluate its suitability for production environments, and develop reusable open-source solutions that benefit the wider YARP community.

## Objectives

- Research YARP's architecture, source code, extension points and ecosystem.
- Evaluate upstream maintenance, release activity, outstanding issues and pull requests.
- Identify opportunities to contribute fixes, features, documentation, tests and examples upstream.
- Design, prototype and validate reliable, scalable reverse proxy solutions.
- Explore an open-source web interface for managing and operating YARP.

## Research areas

- HTTP, REST and SOAP proxying, including content-based routing and efficient streaming of large requests.
- Traffic management, admission control, rate limiting, concurrency limits and backpressure.
- Resource isolation, load balancing, health checks and failover.
- Distributed policies, active-active deployments and geographic redundancy.
- Dynamic configuration, service discovery, authentication and authorization.
- Observability, performance, security and operational reliability.
- Containerized deployments, Kubernetes and hybrid cloud environments.

## Management interface

An area of exploration is a web-based management interface for YARP, covering routes, clusters, destinations, traffic policies, configuration validation, health, metrics, diagnostics, deployments, auditing and access control.

Existing solutions will be evaluated before implementation. The design should favor simplicity, security, extensibility and separation of management and request-processing concerns.

## Engineering approach

Research will prioritize official documentation, upstream source code, tests, releases and maintainer discussions. Findings should identify applicable versions and distinguish native capabilities from custom extensions and external dependencies.

Experiments should have clear objectives, reproducible configurations and measurable acceptance criteria. Laboratory results will be distinguished from production readiness.

Research artifacts are living documents. Maintain the current best evidence-supported findings, replace superseded material and use Git history where sufficient. Preserve original scientific evidence needed for reproducibility, verification or significant conclusions. Routine in-scope corrections are autonomous; material changes to accepted conclusions, scientific criteria or architectural decisions require renewed owner acceptance. See [project-wide research governance](docs/coordination/coordination-rules.md#continuous-improvement-and-correction). Existing ownership and authorization gates remain in force.

Architecture decisions should consider normal operation, overload, dependency failures, maintenance, failover and recovery. Favor simplicity, failure isolation and incremental improvements.

Where practical, improvements that benefit the broader community should be contributed upstream rather than maintained in a fork.

## Project status

Original Activities 1–7 are complete, owner accepted and centrally reconciled (6 and 7 through accepted child workstreams). Supplementary [Activity 4A — GitHub Community Discussions Assessment](docs/research/04a-community-discussions/README.md) is owner accepted, closed and centrally integrated (352 API-visible discussions reviewed). It does not reopen accepted assessments or affect experimental reservations. Activity 8A planning and both upstream validation experiments are accepted and integrated; Activity 8B enterprise experiment design and its three specifications are accepted. Activity 8C.1 workload/budget accepted and implementation/qualification authorized; [qualification reservation](docs/coordination/resource-reservations.md) 8C1-QUAL-20261205-06 active for standing preparation/qualification; timing simplification reviewed; fresh reviewed preflight required; all five historical tokens retired. All scientific execution remains held; 8C.2/8C.3 not authorized. Separate scientific go/no-go, applicable reservation and formal results acceptance required. See [current experimental readiness](docs/coordination/experiment-readiness.md) and [accepted upstream results](docs/coordination/upstream-validation-reconciliation.md). Overall Activity 8 remains open. No fixes, production implementation, architectural commitments or upstream submissions authorized by this status update. Individual closure records govern findings and limitations. This repository does not yet provide a production-ready proxy or management interface.

## Research documentation

- [Research plan](docs/research-plan.md)
- [Activity 1 — Upstream project health and sustainability](docs/research/01-upstream-project-health/README.md)
- [Activity 2 — Source code architecture and extension points](docs/research/02-source-code-architecture/README.md)
- [Activity 3 — Open issues, pull requests and contribution opportunities](docs/research/03-contribution-opportunities/README.md)
- [Activity 4 — Existing YARP ecosystem and extensions](docs/research/04-ecosystem-research/README.md)
- [Activity 4A — GitHub Community Discussions Assessment](docs/research/04a-community-discussions/README.md)
- [Research coordination and execution prompts](docs/coordination/README.md)
- [Visualization guidelines](docs/visualization-guidelines.md)

## Resources

- [YARP upstream repository](https://github.com/dotnet/yarp)
- [YARP documentation](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/yarp-overview)
- [Upstream issues](https://github.com/dotnet/yarp/issues)
- [Upstream pull requests](https://github.com/dotnet/yarp/pulls)
- [Upstream releases](https://github.com/dotnet/yarp/releases)

This is an independent project, not an official YARP or Microsoft project.
