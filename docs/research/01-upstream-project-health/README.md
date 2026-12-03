# Activity 1 — Upstream project health and sustainability

**Status:** Complete — owner accepted and formally closed 2026-12-03. Assessment date 2026-12-03. Upstream main [6ec4b30efe64088fc6861da0f27e5e69addc8221](https://github.com/dotnet/yarp/commit/6ec4b30efe64088fc6861da0f27e5e69addc8221).

## Executive summary

**Recommendation: continue YARP research and conditional extension-oriented investment.** The technology is mature and actively maintained, with selective meaningful development. Public release cadence, available maintenance capacity and review ownership concentration warrant safeguards. This is not authorization for production deployment, a permanent fork, implementation or a later activity.

![Preliminary sustainability summary](assets/sustainability-summary.svg)

### Key evidence

- Latest public GA 2.3.0 (2025-02-27), 644 calendar days before assessment; 2.3 supported per published policy.
- Main configured for 3.0.0-preview.1; .NET 10 release target; milestone 80 closed / 4 open with no due date.
- Code owner confirmed maintenance and patches as needed on 2026-10-26, acknowledging maturity and capacity constraints; one listed code owner after May 26.
- Commits 112/117/58 across three complete annual periods; product-oriented 18/21/12. Meaningful development continues, at reduced volume.
- Latest 69 PR creation cohort: 55 merged, 6 closed unmerged, 8 open. Nonmember-associated 9/16 merged; median 11.67 days among nine merged. Latest 25 nonmember-associated issue reports: 11 substantive non-author member comments, 3 within 24h; issue comments only.
- 185 open issues, 152 older than two years; 26 labeled bugs, 18 older than two years. Selected source patterns corroborate two candidates but no independent reproduction.
- Microsoft historical production use, continued .NET alignment and NuGet adoption are positive indicators; not future support guarantees.
- Git history main 140 ahead / 2 behind 2.3 tag; selected post-release fixes verified, not independently validated.

## Seven completion questions

| Question | Evidence-supported answer |
| --- | --- |
| 1. Actively maintained? | Yes; explicit code-owner statement, recent merges, configured CI and support policy. No evidence of abandonment. |
| 2. Meaningful development? | Yes, selective and slower. 12 product-oriented changes in latest period versus 21; 3.0 milestone and framework migration. |
| 3. Responsive to community? | Uneven but genuine collaboration; community-associated contributions accepted, some prolonged stalls and review delays. |
| 4. Significant unresolved risks? | Yes: release gap, sole code owner, uncertain backup, unreleased corrections and workload-specific reports. Security/production validation pending. |
| 5. Reasonable long-term investment? | Conditional yes; prefer supported library plus reusable extensions, independently serviced platform and operational ownership. No unconditional production commitment. |
| 6. Meaningful contributions? | Passive health scheduling, cluster reassignment accounting, cookie/location rewrite, diagnostic documentation and stream replay diagnostics; verify before implementing. |
| 7. Before production commitments? | Verify architecture/extension contracts, supported runtime, dependency security, workload behavior, isolation, overload, recovery, rollback, performance and source-build contingency. Later activities require separate approval. |

## Report

- [Baseline, support, roadmap and release process](baseline.md)
- [Development and release activity](development-activity.md)
- [Community and maintainers](community-and-maintainers.md)
- [Sustainability assessment and multidisciplinary review](sustainability-assessment.md)
- [Risk register](risk-register.md)
- [Prioritized preliminary contribution opportunities](contribution-opportunities.md)
- [Evidence, counting rules and limitations](evidence.md)
- [Research plan](../../research-plan.md)
- [Visualization standards](../../visualization-guidelines.md)

## Closure and governance

All planned assessment deliverables prepared at bounded research depth. Explicit open limitations include current exact staffing and affiliations, private CI/release approval, daily artifact version, complete security scan, exhaustive semantic diff and historical response timelines, and workload validation. No assumption is made that these unknowns are resolved. No later activity, experiment, implementation, new repo or upstream submission authorized.

### Owner acceptance and formal closure

- **Decision date:** 2026-12-03.
- **Accepted assessment revision:** [37bc34e868d6cc5595d2232ccbc6e169486cfdde](https://github.com/infoconex/yarp-research/commit/37bc34e868d6cc5595d2232ccbc6e169486cfdde).
- **Disposition:** Approved and closed, including the recommendations and documented limitations.
- **Scope:** Bounded research findings only; no production readiness or implementation approval.

Owner instruction:

> I approve the final Activity 1 assessment, recommendations and documented limitations. Record acceptance, commit and verify formal closure. Do not begin Activity 2.

The unresolved questions and risks remain documented; acceptance does not establish that they have been resolved. Activity 2 — Source code architecture and extension points — remains planned, unstarted and unauthorized. All other subsequent activities, experiments, implementation and upstream submissions remain subject to separate approval.
