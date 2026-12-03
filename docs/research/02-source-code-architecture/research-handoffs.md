# Handoffs to Activities 3–8

Independent research can proceed in parallel; no dependency blocks the bounded Activity 2 assessment. This activity owns only source architecture and does not alter other activity records. Activity 3's initial backlog commit arrived during the first write and was preserved using guarded rebase-to-current-tree procedure.

| Activity | Findings to consume | Boundary |
| --- | --- | --- |
| 3: contributions | #1750 reassignment, #3083 passive health, size-only reload stable/main difference, reflection validator compatibility, stream replay; source and test locations | Verify issue/PR duplicates, status and maintainer interest there; do not propose upstream submission automatically |
| 4: ecosystem | Public contract catalog, configured vs direct forwarding, provider/resolver, telemetry and separate app/controller projects | Assess existing implementations and licensing; no duplicated project |
| 5: management | Provider snapshots, validation, lifecycle listener, state lookup, health, config revision and drain caveats | No UI design or stack choice here; use Activity 4 ecosystem results |
| 6: engineering gaps | Native route matching lacks body; limits after custom stage; stream copy; admission vs counters; strict vs panic | Classify requirements; evaluate custom extension feasibility |
| 7: enterprise reliability | Process-local health/counters/handlers, isolation boundaries, config and failure semantics | Compare architecture choices, deployment and partitions; no distributed design selected |
| 8: experiments | 13 proposed validation questions; source/test evidence and risk register | Require separate explicit approval, controlled setup and acceptance criteria |

Cross-activity findings should cite pinned source, distinguish released from unreleased, and avoid confidential context. No shared README/research plan changes.

## Parallel research reconciliation — 2026-12-03

Reviewed Activity 3 and Activity 4 README files at research revision [b7cb7b9c503d2ad98cf8c058cdaa3d85332884e7](https://github.com/infoconex/yarp-research/tree/b7cb7b9c503d2ad98cf8c058cdaa3d85332884e7). Activity 3 remains in progress, with backlog inventory available; no dependency blocks the architecture findings. [Activity 4 initial summary](https://github.com/infoconex/yarp-research/blob/b7cb7b9c503d2ad98cf8c058cdaa3d85332884e7/docs/research/04-ecosystem-research/README.md) identifies YA-RP-UI, Aneiang.Yarp, SharpyProxy and ReverseProxy.Store as management candidates with differing scope/maturity, and reports a fail-open Redis rate limiter in Aneiang. These are Activity 4 preliminary findings, not independently verified by Activity 2. They reinforce the need to evaluate existing management solutions and distinguish distributed counters from allocated local admission. No adoption recommendation or management design made. Activity 5 should consume the final ecosystem assessment as well as Activity 2.
