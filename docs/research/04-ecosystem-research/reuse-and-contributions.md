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
