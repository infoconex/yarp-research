# Activity 7B — Enterprise reliability and geographic architecture

**Status: Complete — owner accepted and formally closed 2026-12-03.**

## Executive findings

- Geographic redundancy does not establish regional independence. Shared synchronous policy, data, identity or network dependencies can defeat otherwise independent proxies.
- Compare single-region HA, active-passive, autonomous active-active and active-active with shared synchronous authority. Keep application durability and proxy availability separate.
- Local admission is the safety boundary. YARP health and load balancing select candidates, not reserve capacity. A healthy region must not accept more load than it can sustain after regional failover.
- Prefer comparing static allocations before introducing quota leasing. Exact global limits, unrestricted local availability and arbitrary partitions cannot all be guaranteed.
- Separate desired, delivered, loaded, applied and eligible configuration. Acknowledgment is not proof of runtime policy. Use bounded last-known-good state and policy-specific fail-closed behavior.
- DNS steering does not move existing connections or rescue partial requests. Never automatically replay non-idempotent requests. Plan capacity, drain, recovery and failback together.
- Accepted 5, 6A–6C and 7A reinforce the direction: coarse non-bypassable admission and effective limits before inspection; authorize final endpoint; account for overlapping live replica generations; distinguish publisher and resolved-wrapper revisions; fence missing instances during drain. GitOps/no-build remains a credible management baseline.
- No production selection, experiment or measured workload claim. Stable 2.3.0 and development main are distinct.

![Candidate autonomous regional architecture](assets/c-autonomous.svg)

## Deliverables
- [Evidence and baseline](evidence.md)
- [Architecture options](architecture-options.md)
- [Regional control, policy and operations](regional-control.md)
- [Capacity assumptions](capacity.md) and [dataset](data/capacity.csv)
- [Failure scenarios and individual diagrams](failure-scenarios.md)
- [Dependency and failure matrix](data/dependency-failure-matrix.csv)
- [Risk register](data/risks.csv)
- [Integration, review and handoffs](integration-and-handoffs.md)

## Gate

All five prerequisite closures and accepted revisions verified at b7fffb7b5fbfe6f28de7fbf825a38c88453d073c. [Integration and handoffs](integration-and-handoffs.md) records exact revisions, reconciliation, refined controls and remaining limits. Independent baseline 4ee9be301fdf5ae851283ac24d0e68bbabed758e; pre-write HEAD b7fffb7b5fbfe6f28de7fbf825a38c88453d073c. No material contradiction with initial alternatives; revised controls and scenarios are research candidates. The integrated assessment is explicitly accepted and formally closed; see the acceptance record below. No shared files, experiments, implementation, architecture commitment or subsequent activity.

## Owner acceptance and formal closure

- **Decision date:** 2026-12-03.
- **Accepted integrated assessment revision:** [88032326a9e9f1420a35376e16fba5da670689a0](https://github.com/infoconex/yarp-research/commit/88032326a9e9f1420a35376e16fba5da670689a0).
- **Disposition:** Approved and formally closed, including the enterprise reliability and geographic architecture assessment, recommendations, proposed validation requirements and documented limitations.
- **Scope:** Bounded independent and integrated research only. No production architecture, product selection, implementation, experiment specification or execution, deployment, upstream submission or subsequent activity authorized.

Owner instruction:

> I approve the final integrated Activity 7B enterprise reliability and geographic architecture assessment, recommendations, proposed validation requirements and documented limitations at commit 88032326a9e9f1420a35376e16fba5da670689a0. Record acceptance, commit and verify formal closure within the Activity 7B directory only. Maintain all separate approval gates and do not initiate subsequent activities.

All 27 assessment artifacts are preserved; only this README is changed to record formal acceptance. The four alternatives, 13 scenario diagrams, 21 risks and seven proposed validation groups remain bounded research inputs, not validated guarantees or approved production decisions. Runtime compatibility, large-payload performance, distributed quota correctness, failure isolation and recovery remain unvalidated. Selective predecessor review, lack of independent SVG rendering and human peer review, and incomplete original exhaustive content readback remain documented limitations. Historical pending-acceptance wording in supporting reports describes the preparation state; this README controls formal closure. All separate approval gates remain in effect. No subsequent activity initiated; shared project status reconciliation remains with central coordination.
