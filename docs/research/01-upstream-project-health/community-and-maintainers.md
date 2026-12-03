# Community and maintainers

Preliminary snapshot on 2026-12-03: 185 open issues, 10 open PRs; 152 open issues created before 2024-12-01 (82.2%); no open PR created before that cutoff.

![Open issue backlog](assets/issue-backlog.svg)

Age is not severity. Counts do not measure resolution rate, fix availability or acceptance rate.

## Release schedule discussion

[Issue #3044](https://github.com/dotnet/yarp/issues/3044) opened 2026-07-20 09:54:06 UTC. Miha Zupan (GitHub association MEMBER) responded at 11:10:29 UTC, approximately 76 minutes later, saying no specific next-release date was planned and relatively few changes materially affected the product. A community follow-up on 2026-10-26 21:26:28 UTC asked about updated NuGet and container releases; no visible response at assessment (38 calendar days).

![Maintainer engagement](assets/maintainer-engagement.svg)

This is one deliberately selected discussion, not a representative sample. Organization membership alone does not establish formal maintainer authority. Contributor affiliations, concentration, issue and PR response/closure/merge times and community contribution acceptance remain to be measured.

[Supporting data](data/issue-pr-metrics.csv).

## Maintenance statement and code ownership — increment 2

[Issue #3064](https://github.com/dotnet/yarp/issues/3064): opened 2026-10-23 10:03:14 UTC; sole listed code owner responded 2026-10-26 16:59:44 UTC (~3.29 days), confirming continued maintenance and patches as needed, explaining that forwarding maturity and constrained team capacity/other priorities contribute to reduced feature development. This is a public maintainer statement, not a guaranteed staffing or release SLA. Enterprise follow-up on 2026-11-17 had no visible reply at assessment. [Response](https://github.com/dotnet/yarp/issues/3064#issuecomment-6422157133).

[CODEOWNERS at pinned HEAD](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/.github/CODEOWNERS) lists only @MihaZupan for all paths. [PR #3029 file diff](https://github.com/dotnet/yarp/pull/3029/files), merged 2026-05-26, removed @benjaminpetit. This establishes review ownership concentration, not exclusive permissions or staffing.

![Code ownership](assets/code-ownership.svg)

Seven purposively selected merged engineering PRs (#3079, #3076, #3070, #3062, #3056, #3024, #2985) all list MihaZupan as merged_by. [PR #3056 second approval](https://github.com/dotnet/yarp/pull/3056#pullrequestreview-5756122019) by organization member wfurt demonstrates additional review participation. No population-wide merge actor measurement or headcount verification.

## Commit authors

Latest 12 complete months: 29 Maestro, 5 Copilot, 8 MihaZupan, 16 from 15 other non-automation accounts. Total 58; 24 non-automation commits across 16 accounts. Eight of 24 (33.3%) by listed code owner. Account classifications do not establish employment, human-only authorship, engineering effort or authority.

![Contributor concentration](assets/contributor-concentration.svg)

## Issue/PR event activity

| Period (Dec–Nov) | Issues opened | Issues closed | PRs opened | PRs merged |
| --- | ---: | ---: | ---: | ---: |
| 2023–24 | 112 | 93 | 168 | 162 |
| 2024–25 | 66 | 58 | 204 | 189 |
| 2025–26 | 30 | 19 | 69 | 55 |

![Issues](assets/issue-activity.svg)

![PRs](assets/pr-activity.svg)

Latest period year-over-year change: issues opened −54.5%, closed −67.2%; PRs opened −66.2%, merged −70.9%. Events include prior cohorts. Falling report volume complicates causal interpretation; event ratios are not acceptance rates.

## Latest creation cohort and outcomes

All 30 issues and 69 PRs created 2025-12-01 through 2026-11-30 were returned by the search API. As of 2026-12-03, 12 issues closed (median elapsed 11.49 days among closed only), 18 remained open; 11 had zero issue comments. Closure may be self-resolution, duplication, rejection or fix; no comment does not rule out linked PR action.

| PR author category | Opened | Merged | Closed unmerged | Open | Median merge days (merged only) |
| --- | ---: | ---: | ---: | ---: | ---: |
| Automation | 34 | 32 | 1 | 1 | 1.75 |
| Organization MEMBER | 19 | 14 | 1 | 4 | 3.10 |
| NONE/CONTRIBUTOR non-automation | 16 | 9 | 4 | 3 | 11.67 |
| Total | 69 | 55 | 6 | 8 | 2.58 |

![PR outcomes](assets/pr-outcomes.svg)

Other-author observed merge fraction 9/16 (56.25%); among closed only 9/13 (69.23%). These are association proxies, not verified external employment; open items are right-censored. All 69 PRs returned, 48 had zero top-level comments (reviews may exist separately). This cohort is not identical to the event-based period.

## Purposive responsiveness cases

| Issue | Observed first substantive code-owner issue comment | Disposition |
| --- | --- | --- |
| [3044](https://github.com/dotnet/yarp/issues/3044) | 76 min | Open; no specific release date |
| [3064](https://github.com/dotnet/yarp/issues/3064) | 3.29 days | Open; maintenance confirmed |
| [3019](https://github.com/dotnet/yarp/issues/3019) | ~2.03 h | Closed after clarification of transformer behavior |
| [3002](https://github.com/dotnet/yarp/issues/3002) | None visible | Author diagnosed and closed own configuration error |
| [3037](https://github.com/dotnet/yarp/issues/3037) | None visible; bot suggested related issue | Closed; no fix inferred |
| [3061](https://github.com/dotnet/yarp/issues/3061) | None visible in issue | Two contributors reported same production issue; [PR 3062](https://github.com/dotnet/yarp/pull/3062) merged |
| [3083](https://github.com/dotnet/yarp/issues/3083) | None visible | Open; reported premature passive-health reactivation |

Three of seven had observed substantive code-owner issue comments; two within 24h. Selected for varied outcomes/production relevance, not random or representative. No response-time SLA inference. Linked PR reviews are separate evidence.

### PR review examples

- [2985](https://github.com/dotnet/yarp/pull/2985): discussion of cancellation token and probe-policy error semantics; first observed substantive inline review 2026-01-05, ~11.7 days after opening.
- [3024](https://github.com/dotnet/yarp/pull/3024): detailed review of watch parameters, cancellation and timing; first observed inline review 2026-05-14, ~15.9 days after opening.
- [3056](https://github.com/dotnet/yarp/pull/3056): review on 2026-10-05 noted CI issues; repeated review and two organization-member approvals. First observed review submission ~15.1 days after opening; not a verified earliest response across all channels.
- [3062](https://github.com/dotnet/yarp/pull/3062): inline simplification feedback ~6.9 days after opening; author revised and code owner approved.
- [3079](https://github.com/dotnet/yarp/pull/3079): approval within ~8.9 hours; merged same day.
- [3054](https://github.com/dotnet/yarp/pull/3054): closed by author in favor of a different implementation, not a rejection.
- [3058](https://github.com/dotnet/yarp/pull/3058): open since October 6; author updates and reported macOS pipeline difficulty; no visible code-owner review/comment.
- [3057](https://github.com/dotnet/yarp/pull/3057): open since October 1; two author follow-ups report workflow approval difficulty; no visible code-owner review/comment. CI claims not independently verified.
- [2995](https://github.com/dotnet/yarp/pull/2995): open since February 9; CLA bot comment, no visible substantive review/comment.

Evidence supports functioning technical collaboration, but responsiveness is uneven. Ownership concentration raises continuity and throughput risks. Exact Microsoft staffing remains unknown.

See [flow metrics](data/issue-pr-flow.csv), [cohort outcomes](data/pr-cohort.csv), [sample evidence](data/engagement-sample.csv) and [author counts](data/commit-authors.csv).

## Final historical cohort comparison

All issue/PR creation cohorts paginated, unique item counts reconciled (112/66/30 issues; 168/204/69 PRs). Outcomes observed Dec 3, not a fixed-age follow-up. Median completed issue closure days: 8.82 (n=96), 14.81 (n=51), 11.49 (n=12). Median completed PR merge days across all accounts: 0.13 (n=161), 0.41 (n=189), 2.58 (n=55).

| Nonmember-associated, nonautomation PRs | Opened | Merged | Closed unmerged | Open | Median merge days |
| --- | ---: | ---: | ---: | ---: | ---: |
| 2023–24 | 33 | 27 | 6 | 0 | 3.10 |
| 2024–25 | 31 | 23 | 6 | 2 | 0.77 |
| 2025–26 | 16 | 9 | 4 | 3 | 11.67 |

![Community PR cohort trends](assets/community-cohort-trend.svg)

Observed merge fraction 81.8%, 74.2%, 56.25%. Different cohort age, complexity and mix limit comparisons; no causal inference or eventual rejection rate. Data: [historical cohorts](data/historical-cohorts.csv).

## Complete latest issue-comment cohort

Reviewed all 30 latest issue records and all 19 nonempty comment collections; 11 issues had zero comments. For all 25 nonmember-associated reports, 11 received a substantive non-author organization MEMBER comment, 3 within 24 hours, 14 without one observed. Median among 11 responders 3.84 days; includes support questions, feature requests and bugs. The MEMBER flag is a proxy, not proof of formal maintainership. Excludes bots, author replies and mentions alone. Linked PR actions are not counted as issue comments, so no-response does not mean no engineering action. Full data: [issue-response-cohort.csv](data/issue-response-cohort.csv). Older cohorts' comment timelines not exhaustively reviewed; selected PR review times remain purposive, not population statistics.

![Latest issue comment cohort](assets/issue-response-cohort.svg)

The 24h support policy specifically concerns bugs, not all issues; this cohort must not be interpreted as SLA compliance. Separate organization roles from employment: [official YARP talk](https://learn.microsoft.com/en-us/shows/azure-developers-dotnet-day/custom-reverse-proxies-for-dotnet-containers-with-yarp) corroborates historical participation by Miha Zupan and Karel Zikmund. NuGet lists Microsoft and dotnetframework package owners. Current employer, allocation, alternate release approvers and backup coverage for each individual cannot be established from these data.
