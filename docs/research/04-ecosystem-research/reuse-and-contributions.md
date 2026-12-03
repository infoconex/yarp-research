# Reuse, gaps and contribution recommendations

![Decision flow](assets/reuse-decision-flow.svg)

| Decision | Candidates | Condition |
| --- | --- | --- |
| Reuse with configuration | ASP.NET Core policies; P06 discovery; P09 telemetry | Pin supported dependencies; validate workload and observability |
| Evaluate existing projects for extension | P01, P10, P12, P03 preview | Confirm maintenance, license, auth, API boundaries, tests and actual release |
| Reuse selectively / learn | P02 rate limit, P14 discovery, P15 OpenAPI | Avoid full-gateway coupling; failure semantics and compatibility |
| Learn only | P04, P13, P16, P17 | Old targets, incomplete evidence or no verified license |
| Hold | P11 license; P08 commercial terms | Obtain acceptable terms before reuse |
| Contribute upstream | Documentation, diagnostics, focused fixes | Cross-check Activity 3 and existing work first |
| Independent extension hypothesis | Bounded body classification; coordinated local admission; independent control plane | Only if Activity 5–8 establish value and missing capabilities |

Prioritize existing public extension seams. Do not propose a generic new UI merely because it can be built. A revision provider and an administration UI may be composable, but no compatibility or integration has been tested. Avoid distributed complexity until failure requirements justify it. No implementation, fork, PR or issue authorized in this activity.

## Accepted Activity 3 reconciliation

At research HEAD 13bd620f9be3c1e50ec1027f38d7ec28549b37cb, both parallel activity READMEs record formal acceptance. Activity 3 recommends #3083 and #1750 validation first; diagnostic clarity (#1683/#1096/#1598/#2721), privacy #2855, response rewrite #2986/#1548/#1109, health metrics #2255 and discovery documentation #2838 are distinct contribution candidates. Do not duplicate #2291 or overlapping existing work #3060/#3073. Activity 4 adds no upstream submission proposal. Reuse P06 before inventing a discovery layer; align docs with #2838. Body routing, admission, shared health/drain proposals (#393/#394/#470/#210/#2405/#2225) already exist; investigation of independent extensions is not a claim of novelty. Prefer upstream fixes for correctness, supported extension APIs for domain-neutral needs. P18 joins shortlist; P19 conditional Nacos use, P20/P21/P22/P23 learn or licensing gate.
