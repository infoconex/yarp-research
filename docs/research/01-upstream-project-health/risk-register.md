# Preliminary risk register

Ratings are provisional qualitative concerns, not calculated likelihood/impact scores.

| Risk | Potential impact | Concern | Candidate mitigation / next evidence |
| --- | --- | --- | --- |
| Extended release intervals | Fixes unavailable in supported packages | High | Verify release and backport process; evaluate own-build contingency |
| Declining development activity | Slower future defect resolution | High | Classify changes and compare responsiveness |
| Uncertain roadmap | Upgrade and investment uncertainty | High | Review milestones and maintainer statements |
| Maintainer concentration | Review/merge and release continuity | High (provisional) | One listed code owner after May 2026; assess additional merge/release authority and contingency |
| Aging backlog | Potential unresolved production defects | Unassessed | Triage representative defects by severity |
| No 24/7 upstream support | Operational responsibility on adopters | Moderate | Plan ownership and incident response |
| Future framework requirements | Upgrade and compatibility costs | Moderate | Verify supported runtimes and package compatibility |

No mitigations implemented or validated.


Additional evidence: [community and maintainer assessment](community-and-maintainers.md). Uneven response and stalled PRs reinforce release and maintenance capacity risks; no verified full staffing model.

## Increment 3 additions

| Risk | Potential impact | Concern | Candidate mitigation / evidence |
| --- | --- | --- | --- |
| Unreleased correctness fixes | Effective configuration or response behavior differs from intent | High, workload-dependent | Inspect applicable PRs, validate stable baseline, monitor releases |
| Copied runtime code diverges | Runtime servicing may not repair copied parser logic | Moderate, conditional | Inventory relevant APIs/dependencies; monitor upstream and runtime |
| Unsupported host runtime | Exposure to unserviced runtime issues | High if used | Select currently serviced runtime and image; verify compatibility |
| Non-replayable request bodies | Failed request during connection shutdown; unsafe retry may duplicate work | High for affected workloads | Test failure semantics and idempotency before enabling retries |
| Aging reported defects | Unrecognized workload-specific failure modes | Moderate to high, unvalidated | Prioritize reproducible regressions and targeted experiments after approval |
| Reliance on historical internal adoption | Overconfidence in public support and release delivery | Moderate | Distinguish published historical use from actual external servicing |

See [development activity](development-activity.md) and [sustainability assessment](sustainability-assessment.md). Ratings are provisional engineering judgments, not verified production probabilities.

## Final disposition

Highest-priority sustainability risks: release delivery, maintainer concentration, capacity/roadmap uncertainty, applicable unreleased correctness changes, unsupported runtime if chosen, and workload-specific stream/recovery hazards. These are qualitative and conditional, not risk probabilities. Candidate mitigations are prospective. The full list remains open until tested or accepted by the appropriate production owner. For each material change, reassess the risk and record an explicit decision. See final [sustainability assessment](sustainability-assessment.md).
