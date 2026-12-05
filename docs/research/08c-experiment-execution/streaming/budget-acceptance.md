# Owner acceptance — 8C.1 workload and budget amendment

**Current owner direction (2026-12-04 Pacific):** [simplified execution policy](execution-policy.md). Prior independently restarted runs are historical evidence, not cumulative debits against a new run's resource allowance. Preserve per-run caps, safety guards and associated qualification/science limits. Central reconciliation and renewed grant required before further local work. No science authorized.

**Current memory overlay:** [Owner-approved preparation memory amendment](https://github.com/infoconex/yarp-research/blob/6b76fd303be612b6e8d2fcd482ac1bedbd79e30b/docs/coordination/8c-preparation-memory-amendment.md) supersedes the historical 4 GiB preparation limit with 2 CPU / 2 GiB RAM / 2 GiB combined RAM+swap / 256 PIDs. Qualification/science remain 4 CPU / 4 GiB / <=512 PIDs; no extra swap. Existing host safety screens and runtime guards remain unchanged. Historical observations and decisions below are retained as such.

**Timing overlay:** the [owner-approved operational timing amendment](https://github.com/infoconex/yarp-research/blob/9b934fc91600245da66bd611e46c239d0fdd469b/docs/coordination/8c-operational-timing-amendment.md) supersedes the operational elapsed-time ceilings in this historical acceptance. All scientific criteria and non-time caps remain controlling; recorded prior elapsed time is evidence, not a debit.

**ACCEPTED 2026-12-03 Pacific. Implementation and qualification authorized; scientific execution NOT authorized.**

Owner decision in the Activity 8C.1 conversation:

> I approve the Activity 8C.1 workload enumeration, revised traffic ceiling of 260 GiB, request ceiling of 9000, overall wall ceiling of 630 minutes, revised group ceilings and documented engineering decisions at commit e69c8e8f83779ade58f7f0d59a816c305fa53de2. Record acceptance and proceed with implementation and qualification under the existing resource constraints. Obtain exclusive central reservation before local operations. Scientific execution requires separate explicit owner approval.

Accepted immutable [proposal](https://github.com/infoconex/yarp-research/blob/e69c8e8f83779ade58f7f0d59a816c305fa53de2/docs/research/08c-experiment-execution/streaming/budget-proposal.md), [cells](https://github.com/infoconex/yarp-research/blob/e69c8e8f83779ade58f7f0d59a816c305fa53de2/docs/research/08c-experiment-execution/streaming/data/workload-cells.csv), [schedule](https://github.com/infoconex/yarp-research/blob/e69c8e8f83779ade58f7f0d59a816c305fa53de2/docs/research/08c-experiment-execution/streaming/data/scientific-schedule.csv), [qualification plan](https://github.com/infoconex/yarp-research/blob/e69c8e8f83779ade58f7f0d59a816c305fa53de2/docs/research/08c-experiment-execution/streaming/qualification-plan.md). 153 cells, 2028 independent variant/lane/repetition trials, 7632 planned science requests, 232926801408 reserved science traffic bytes. Accepted engineering interpretations apply only to 8C.1; no changes to original 8B records or other packages.

| Limit | Owner accepted |
|---|---:|
| Generated internal traffic | 260 GiB |
| Total attempts | 9000 |
| S01/S02/S03/S04/S05/S06 | 30/70/110/215/100/25 min |
| Scientific total | 550 min |
| Overall wall | 630 min |
| Preparation / qualification / remaining export cleanup reserve | 40 / 15 / 25 min |
| Qualification allowance (within overall caps) | 16 GiB / 256 attempts |
| Preparation | 2 CPU / 4 GiB / 256 PIDs |
| Science and full-profile qualification | 4 CPU / 4 GiB / <=512 PIDs |
| Extra swap / physical free backing | zero / >=40 GiB |
| Raw / ZIP evidence | <=2 GiB / <=200 MiB |
| Simultaneous packages / streams | 1 / <=4 |

Both pinned baselines, S01–S06, approved cells, three fresh repetitions, controls, thresholds and isolation requirements retained. Extended S07/S08 excluded. No automatic retries, host changes, external spending, production fixes or upstream action. Qualification must establish actual feasibility, including 15-minute ceiling, host headroom, exact identities/locks, controls, isolation and evidence. Acceptance of budget is not acceptance of results, a reservation, or scientific authorization.

## Central reservation request

At e69c8e8f83779ade58f7f0d59a816c305fa53de2, central [readiness](https://github.com/infoconex/yarp-research/blob/e69c8e8f83779ade58f7f0d59a816c305fa53de2/docs/coordination/experiment-readiness.md) still records no new token; 8A.2 release documented, not a live inspection. Central coordinator alone owns shared state. Request exclusive reservation for 8C.1 implementation preparation and qualification only; reconcile accepted limits and retain scientific hold. No local command or resource acquisition until coordinator records grant. Live preflight after grant must pass before actual preparation/qualification. Release or suspend on blocker with scoped cleanup and preservation; no automatic science. See [reservation request](reservation-request.md).
