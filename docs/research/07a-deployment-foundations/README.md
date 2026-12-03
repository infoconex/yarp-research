# Activity 7A — Deployment foundations

**Status: independent assessment prepared; integration gate outstanding. Not accepted or closed.** 2026-12-03.

## Summary

- Evaluate a separately hosted YARP 2.3.0 application on serviced .NET 10 LTS first, subject to explicit package/runtime and application validation. Linux is the initial comparison baseline, not a production selection; Windows remains a conditional option for OS-specific dependencies. The released library's original target frameworks are all out of .NET support. Main targets net10.0 but is not a released 3.0 preview.
- Separate logical clusters do not reserve CPU, memory, sockets or network capacity. Independent process/container deployments and explicit admission budgets offer a stronger boundary; dedicated nodes and clusters further reduce selected failure coupling at increasing cost.
- Kubernetes provides scheduling, replica reconciliation and lifecycle mechanisms, not lossless failover or strict application capacity guarantees. Reserve capacity before relying on HPA; avoid automatic replay of non-idempotent requests.
- Azure Local AKS is viable for investigation, with release-specific versions, physical VM placement, Windows feature opt-in, gMSA limitations and Azure connectivity/support constraints. It is not equivalent to Azure-hosted AKS.
- Prefer stateless data-plane replicas, independent release and admission domains, verified configuration activation, bounded draining and physical failure-domain mapping. Compare elastic replicas with fixed cells; no final architecture selected.

![Illustrative deployment topology](assets/topology.svg)

## Deliverables

- [Baseline, evidence and platform support](platform-support.md)
- [Isolation, capacity and alternatives](deployment-design.md)
- [Lifecycle, networking and operations](operations.md)
- [Risks, validation and handoffs](assurance.md)
- [Deployment comparison](data/deployment-comparison.csv)
- [Platform support matrix](data/platform-support.csv)
- [Risk register](data/risks.csv)
- [Evidence index](evidence.md)

## Gate

Starting HEAD a9584308a97ce182ff1b3f679745a256d0301139; pre-write HEAD cd6a0be1d1bca8f7f56a3b59f3502a3a1600f7f9. Relevant 6A–6C README paths at pre-write snapshot: docs/research/06a-protocols-routing-streaming/README.md, docs/research/06b-traffic-management-admission/README.md. No accepted 6A–6C findings reconciled in this revision. Recheck exact accepted revisions and reconcile the open contracts listed in assurance.md before final disposition; owner acceptance follows integration. No shared documents changed; no experiments, deployment, implementation, product adoption or architecture commitment. Analytical review only.

### Dependency status verification

At snapshot 6bae20f2ad622de32c90f89b0d5a70b72aca8bb5:
- docs/research/06a-protocols-routing-streaming/README.md (blob 50ca9e4b9ce434d66a54023d5c88cb53bae0dcaf): **Status: Research assessment ready for owner acceptance (2026-12-03). Not accepted or closed.** No experiments or implementation authorized or performed.
- docs/research/06b-traffic-management-admission/README.md (blob 3a1f04cc924318e6e56a86c469b7c55aa42a9294): **Status: Ready for owner acceptance of bounded research; not accepted or closed.** Assessment 2026-12-03. Research only; no tests, code, deployment, or production architecture approval.
- 6C README absent at this snapshot.

No preliminary findings treated as accepted. Do not request formal acceptance of 7A until the integration gate is fulfilled.
