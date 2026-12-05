# Static pre-qualification: S04 traffic budget

**Current memory overlay:** [Owner-approved preparation memory amendment](https://github.com/infoconex/yarp-research/blob/6b76fd303be612b6e8d2fcd482ac1bedbd79e30b/docs/coordination/8c-preparation-memory-amendment.md) supersedes the historical 4 GiB preparation limit with 2 CPU / 2 GiB RAM / 2 GiB combined RAM+swap / 256 PIDs. Qualification/science remain 4 CPU / 4 GiB / <=512 PIDs; no extra swap. Existing host safety screens and runtime guards remain unchanged. Historical observations and decisions below are retained as such.

## Controlling evidence

- [Accepted streaming specification](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/specifications/streaming.md): pairwise workload, three paired trials per cell/lane; native vs header routing vs bounded prefix; direct sink control.
- [Accepted matrix](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/data/experiment-matrix.csv), [resources](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/resources.md), [evidence](https://github.com/infoconex/yarp-research/blob/1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a/docs/research/08b-experiment-design/evidence-standards.md).
- [Approved constrained amendment](https://github.com/infoconex/yarp-research/blob/b355f9446c86376ee441e87679415c70fea61a53/docs/coordination/8c-constrained-resource-amendment.md): retains 80 GiB combined traffic ceiling; no silent scope/criteria/budget change. Stop and document feasibility blocker.

## Calculation

Application payload bytes only; count both traversed legs for each successfully forwarded transfer (request OR response), one leg for direct sink. MiB=1,048,576 bytes; GiB=1,073,741,824 bytes; decimal 100 MB=100,000,000 bytes.

Conservative enumeration: H1 C1 uses all five sizes in both directions. H1 C4 uses 10 and 150 MiB, each with four simultaneous streams. H2 C1 uses 100 MB and 100 MiB; H2 C4 uses four 100 MiB streams; slow sink C1 uses one 100 MiB stream. For cells beyond H1 C1 assume only one direction, one legal transport realization and no additional payloads. Full comparator interpretation: each listed cell has native, header, bounded-prefix and direct control, in both product lanes and three fresh repetitions. Direct control scope is not unambiguously detailed in the accepted text; applying it to each paired cell is the conservative coverage interpretation, not an approved reduction. Exact ordering, other transport variants and all other groups still require enumeration.

| Cell family | Cells | Requests per mode/lane/rep | Payload bytes per mode/lane/rep |
|---|---:|---:|---:|
| H1-C1 | 10 | 10 | 745261568 |
| H1-C4 | 2 | 8 | 671088640 |
| H2-C1 | 2 | 2 | 204857600 |
| H2-C4 | 1 | 4 | 419430400 |
| slow-sink-C1 | 1 | 1 | 104857600 |
| Total | 16 | 25 | 2145495808 |

Formula: B = 2*(1024 + 10*1048576 + 100000000 + 100*1048576 + 150*1048576) + 4*(10+150)*1048576 + 100000000 + 100*1048576 + 4*100*1048576 + 100*1048576.

Three proxy modes * two legs * two lanes * three repetitions = 36 B = 77,237,849,088 bytes (71.93335247 GiB).
Direct mode * one leg * two lanes * three repetitions = 6 B = 12,872,974,848 bytes (11.98889208 GiB).
Total = 42 B = 90,110,823,936 bytes (83.92224455 GiB). 600 transfer requests. Cap=85,899,345,920 bytes. Excess=4,211,478,016 bytes (3.92224455 GiB), before other five groups, warmup, headers, small opposite-direction bodies, control/fault overhead or qualification traffic. [CSV](data/s04-minimum-traffic.csv) records exact byte arithmetic. Arithmetic performed in coordination tooling; no traffic generated.

Even if direct controls were limited to a subset by explicit interpretation, three proxy modes alone consume 71.933 GiB, leaving only 8.067 GiB for direct controls and all remaining groups. S03 alone can be significant: four successful candidate cap-boundary transfers (cap-1 and cap, known/unknown), one mode, two legs, two lanes, three repetitions would consume ~7.031 GiB. That illustration is not an enumerated S03 schedule or verified outcome.

The traffic budget conflict is independent of RAM/CPU capability. The exact full-package budget and time feasibility are not yet established. A failed workload would not justify planning for less traffic than successful controls require.

## Proposed disposition (not approved)

Preserve all six groups and all comparison modes, both lanes, repetitions, concurrency, fault cases, security invariants and thresholds. Enumerate remaining cases, controls, warmup and traffic/request/time totals before setting a revised traffic cap with bounded reserve; obtain owner approval for any budget change. If the owner intends direct control only for particular cells, require explicit clarification/approval and recalculate all groups; do not omit controls or combine distinct modes merely to meet cap. No speculative exact revised ceiling claimed. Keep existing 4 CPU/4 GiB aggregate, 2 CPU/4 GiB preparation, no extra swap, and 220 min/4000 requests/2 GiB raw/200 MiB ZIP caps unless independently shown infeasible and amended. Traffic is synthetic within the isolated local engine, not external provider usage.

Analytical review: performance—count successful payload across each leg and preserve paired comparisons; security—do not remove negative or positive controls; infrastructure/SRE—avoid acquiring idle token before planning gate, keep resource caps; .NET/architecture—retain configured endpoint authority, no reassignment; operations—no silent retry or cap revision. This is analytical review, not independent human peer review. No local host feasibility or scientific outcome inferred.
