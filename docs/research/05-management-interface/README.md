# Activity 5 — Management interface feasibility

**Status: bounded assessment ready for owner acceptance; not accepted or closed.** 2026-12-03.

## Executive recommendation

Do not build another generic configuration editor. Meaningful potential community value lies in secure configuration lifecycle, independently operated management and actual runtime visibility for existing custom YARP hosts. Demand and integration feasibility are not established.

Evaluate extension/composition first: YA-RP-UI for local editing, ReverseProxy.Store preview for revision lifecycle (not its stable release), Sail for separate hosts, ByProxy for commit-confirm, FastGateway for worker receipts, and Aneiang for modular policies. YarpAdmin is a lightweight comparator. No candidate establishes all fleet lifecycle and security requirements. No-build GitOps with existing telemetry remains credible. If reuse cannot close mandatory gaps, consider a narrow management contract/UI rather than a new full gateway. No product, stack, architecture or implementation selected.

![Management and data plane](assets/management-data-plane.svg)

## Deliverables

- [Candidate assessment](candidate-assessment.md)
- [Capability comparison](data/candidate-comparison.csv) and [candidate baselines](data/candidate-baselines.csv)
- [Security and configuration lifecycle](security-and-lifecycle.md)
- [Requirements and gap register](requirements-and-gaps.md) and [CSV](data/requirements.csv)
- [Risk register](data/risk-register.csv)
- [Reuse versus build and multidisciplinary review](recommendation.md)
- [Evidence and limitations](evidence.md)
- [Failure flow](assets/failure-flow.svg)

## Acceptance checklist

A1–4 ancestry and closure records verified; required predecessor inputs retrieved at accepted revisions. Both upstream baseline trees retrieved and live latest GA/main corroborated. Six named candidates assessed, Store stable/preview separate, Sail additional. Sources, tests inspected but not executed, documentation and unknowns distinguished. Security, requirements, risks, alternatives and handoffs recorded. CSV shapes and relative artifact paths checked during preparation; no independent SVG renderer or exhaustive external link audit. No experiments, software installation, implementation or subsequent activity. Owner acceptance of bounded findings and limitations remains separate.