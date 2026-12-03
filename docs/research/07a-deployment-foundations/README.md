# Activity 7A — Deployment foundations

**Status: Complete — owner accepted and formally closed 2026-12-03.** 2026-12-03.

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
- [Accepted 6A–6C dependency reconciliation](integration.md)

## Acceptance gate

Activities 6A, 6B and 6C formally closed; accepted revisions and closure ancestry verified at a1272b552dd9bad6c421ab5b4f0aeb867d018e4b. [Integration](integration.md) records exact revisions, reconciled contracts, validation mappings and limitations. Independent assessment baseline aa245456f8a40c5811373c497055577c3eed1c33; pre-write HEAD a1272b552dd9bad6c421ab5b4f0aeb867d018e4b. Integrated research explicitly accepted and formally closed; see the owner acceptance record below. No shared documents changed; no experiments, deployment, implementation, product adoption or architecture commitment. Analytical review only.

## Owner acceptance and formal closure

- **Decision date:** 2026-12-03.
- **Accepted integrated assessment revision:** [36e5717664f91544875e9740db3207df19cd0efe](https://github.com/infoconex/yarp-research/commit/36e5717664f91544875e9740db3207df19cd0efe).
- **Disposition:** Approved and formally closed, including deployment foundations assessment, recommendations, validation requirements and documented limitations.
- **Scope:** Bounded independent and integrated research only. Acceptance does not establish production readiness or authorize experimental specifications or execution, implementation, product adoption, production architecture, upstream submissions or subsequent activities.

Owner instruction:

> I approve the final integrated Activity 7A deployment foundations assessment, recommendations, validation requirements and documented limitations at commit 36e5717664f91544875e9740db3207df19cd0efe. Record acceptance, commit and verify formal closure within the Activity 7A directory only. Do not initiate subsequent activities.

All 15 integrated assessment artifacts remain preserved, with only this README changed to record acceptance. Activities 6A–6C reconciliation is complete at the accepted assessment revision. Runtime compatibility, performance, infrastructure behavior and operational guarantees remain unvalidated; no experiments or implementation performed. Historical pending-acceptance wording in supporting documents describes the preparation state; this README is the controlling closure record. No subsequent activities initiated. Shared status reconciliation remains with central coordination.
