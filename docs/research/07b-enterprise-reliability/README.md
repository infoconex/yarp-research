# Activity 7B — Enterprise reliability and geographic architecture

**Status: Integrated bounded assessment ready for owner acceptance; not accepted or closed.** 2026-12-03.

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

All five prerequisite closures and accepted revisions verified at b7fffb7b5fbfe6f28de7fbf825a38c88453d073c. [Integration and handoffs](integration-and-handoffs.md) records exact revisions, reconciliation, refined controls and remaining limits. Independent baseline 4ee9be301fdf5ae851283ac24d0e68bbabed758e; pre-write HEAD b7fffb7b5fbfe6f28de7fbf825a38c88453d073c. No material contradiction with initial alternatives; revised controls and scenarios are research candidates. Owner acceptance of integrated bounded research and documented limitations is requested; no formal closure yet. No shared files, experiments, implementation, architecture commitment or subsequent activity.
