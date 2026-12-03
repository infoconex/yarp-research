# Activity 1 — Upstream project health and sustainability

**Status:** In progress; preliminary findings recorded 2026-12-03. Artifact structure and visualization approach approved. Final assessment not accepted.

YARP is actively maintained, but the initial evidence indicates a substantial decline in public development activity and an extended release interval. Continuing research is reasonable; unconditional long-term production adoption is not yet justified.

![Preliminary sustainability summary](assets/sustainability-summary.svg)

## Key observations

- Latest published GitHub GA: YARP 2.3.0, 2025-02-27 (644 calendar days before assessment).
- Main is configured for 3.0.0-preview.1 development; no committed next-release date established.
- Latest 12 complete months: 58 commits versus 117 in the preceding period; other-author commits 24 versus 65.
- Official support policy identifies 2.3 as supported; public support is not a 24/7 SLA.
- 152 of 185 open issues predate December 2024; severity and disposition are not established by age.

## Report

- [Baseline](baseline.md)
- [Development activity](development-activity.md)
- [Community and maintainers](community-and-maintainers.md)
- [Sustainability assessment](sustainability-assessment.md)
- [Risk register](risk-register.md)
- [Contribution opportunities](contribution-opportunities.md)
- [Evidence, methods and limitations](evidence.md)
- [Research plan](../../research-plan.md)

## Increment 2 — maintainer and community evidence

- October 26 maintainer statement confirms continued maintenance and patch intent, while citing maturity and limited capacity.
- CODEOWNERS changed from two named owners to one in May 2026; all seven selected engineering PRs merged by that code owner.
- Latest period: 30 issues opened, 19 closed; 69 PRs opened, 55 merged. Of 16 nonmember-associated non-automation PRs opened, nine merged.
- Detailed [maintainer and community assessment](community-and-maintainers.md) documents evidence and limitations.

## Increment 3 — security, adoption and production risk

- Microsoft published major production adoption cases (Azure App Service and Microsoft AI); Aspire integration and NuGet adoption are positive ecosystem indicators.
- Two historical denial-of-service advisories resulted in published patches; no complete security audit performed.
- Git compare: main 140 ahead, 2 behind 2.3.0; selected merged fixes include body limit reload, timeout classification and TLS defensive checks.
- 26 open issues labeled bugs, 18 older than two years; workload impact not yet validated.
- See [sustainability assessment](sustainability-assessment.md) and [development activity](development-activity.md).

## Remaining work

Detailed commit classification, deeper maintainer/role validation, representative response analysis and historical cohort comparison, release roadmap verification, production risk review, preliminary contribution prioritization, multidisciplinary review and owner acceptance. No implementation, upstream submissions or later research activity is authorized.
