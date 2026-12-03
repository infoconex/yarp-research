# Activity 7B — Enterprise reliability and geographic architecture

**Status: Independent interim assessment; integration gate outstanding. Not accepted or closed.** 2026-12-03.

## Executive findings

- Geographic redundancy does not establish regional independence. Shared synchronous policy, data, identity or network dependencies can defeat otherwise independent proxies.
- Compare single-region HA, active-passive, autonomous active-active and active-active with shared synchronous authority. Keep application durability and proxy availability separate.
- Local admission is the safety boundary. YARP health and load balancing select candidates, not reserve capacity. A healthy region must not accept more load than it can sustain after regional failover.
- Prefer comparing static allocations before introducing quota leasing. Exact global limits, unrestricted local availability and arbitrary partitions cannot all be guaranteed.
- Separate desired, delivered, loaded, applied and eligible configuration. Acknowledgment is not proof of runtime policy. Use bounded last-known-good state and policy-specific fail-closed behavior.
- DNS steering does not move existing connections or rescue partial requests. Never automatically replay non-idempotent requests. Plan capacity, drain, recovery and failback together.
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
Initial HEAD a9584308a97ce182ff1b3f679745a256d0301139; pre-write HEAD 7b0db6d96f16f28af84c9e0f3bd1451bae622e9c. Later predecessor reports were inspected for status, not accepted findings. All five must be explicitly accepted and their closure revisions verified before final integration. See integration record. No owner acceptance requested for final 7B at this interim gate. No shared files or other workstreams modified.
