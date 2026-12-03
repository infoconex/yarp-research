# Maintenance — initial snapshot 2026-12-03

| Project | Most recent default branch commit | Commits in 12 complete months | Observed authors | Releases / CI |
| --- | --- | ---: | --- | --- |
| Aneiang.Yarp | 2026-09-20 | >=100 (first page) | CacoCode, aneiang on first page | No GitHub releases; NuGet 2.3.0.30 observed; regression/performance source; no Actions runs returned |
| YA-RP-UI | 2026-09-04 | 26 | amr-swalha | NuGet 0.4.1; no GitHub releases; latest five Actions runs success (3 build, release, docker) |
| ReverseProxy.Store | 2026-08-27 | 10 | fanslead | 8 GitHub releases returned, latest 2.3.0 2025-04-25; no Actions runs returned |
| SharpyProxy | 2023-06-01 | 0 | none in period | No GitHub releases; workflow file exists but no runs returned |

Commit endpoint since 2025-12-01T00:00:00Z until 2026-11-30T23:59:59Z per_page=100; first page only for Aneiang. All other returned fewer than 100. Account labels not staffing, effort or proof of human authorship. Issue/PR endpoint last 10 creation records, all states. Aneiang six issue records: 3 open no comments; 3 closed, only #1 has comments (5); no PRs returned. YA-RP-UI no issues, two merged PRs same day 2026-09-04; sample too small for responsiveness estimate. ReverseProxy.Store 9 issues, latest #11 open from 2025-02-04, one PR merged 2024-05-16; historical engagement not current SLA. SharpyProxy latest 2024 issue asks if alive, multiple 2023 feature/test/auth issues open; three PRs merged 2023. Comment counts not response times; inspect actual comments before attributing responses. No complete security audit. Initial dispositions: active with concentration concerns (YA-RP-UI, Aneiang, ReverseProxy.Store preview), inactive/WIP (SharpyProxy). Further analysis pending.

## Expanded screening

![Commit screen](assets/maintenance-and-sustainability.svg)

| ID | Latest observed default commit | Commits Dec 2025–Nov 2026 | Distinct author identities | Release / issue / CI notes |
| --- | --- | --- | --- | --- |
| P01 | 2026-09-04 | 26 | 1 | build/docker/release success observed; no GitHub releases |
| P02 | 2026-09-20 | ≥100 first page | 2 observed | first 100 commits only; test directories; no Actions runs returned |
| P03 | 2026-08-27 | 10 | 1 | stable 2.3.0 Apr 2025; preview Aug 2026; no Actions runs returned |
| P04 | 2023-06-01 | 0 | 0 | 3 merged PRs in 2023; no release or CI results |
| P05 | 2026-12-03 | Not measured | not isolated | active parent; component history not measured |
| P06 | Not measured | Not measured | not isolated | package published Nov 21 2026; monthly releases observed |
| P07 | Not measured | Not measured | not isolated | Activity 1 upstream assessment applies; controller-specific not measured |
| P08 | Not measured | Not measured | not measured | component-specific maintenance not measured |
| P09 | Not measured | Not measured | not isolated | Activity 1 upstream release baseline |
| P10 | 2026-02-19 | 19 | 1 | 4 PR records; no issue comments; CI configuration |
| P11 | 2026-04-22 | 42 | 1 unlinked | no releases or issues in sample; test tree; CI not verified |
| P12 | 2026-11-13 | 40 | 1 | five recent releases Nov 10–13; no issue sample |
| P13 | 2024-01-28 | 0 | 0 | no recent commits/releases; tests/workflow paths |
| P14 | 2025-12-17 | 1 | 1 | 5 sampled issues open; latest Feb 2026; no releases returned |
| P15 | 2026-03-28 | 2 | 2 | 4.0.1 Mar 28; 4.0.0 Feb 26; 5 item issue/PR sample |
| P16 | 2023-01-31 | Not measured | not measured | last default commit Jan 2023; push Aug 2024 distinct |
| P17 | Not measured | Not measured | not measured | last observed push May 2023; commit history not verified |

Counts are default-branch query results, not effort metrics. Aneiang first page is a lower bound; unlinked authors are not verified humans. Project concentration and sparse issue samples prevent response-time or bus-factor claims. Activity 1's deeper upstream measurement cannot be mechanically applied to small or new repositories. No adoption claim; absence of returned runs is not absence of CI. Older projects are reference patterns, not presumed abandoned. P01/P03/P12/P10 merit deeper shortlist assessment; P02/P14/P15 conditional; P04/P13/P16/P17 learn only; P11 license gate; P05–P09 component-specific sustainability not measured.

## Final maintenance supplement

| ID | Most recent default commit | Commits in 12 complete months | Observed identities | Notes |
| --- | --- | ---: | --- | --- |
| P18 | 2026-11-30 | 100 lower bound | 5 observed identities incl unlinked and agent | v2.15.0 2026-08-12; first page; workflow and tests present |
| P19 | 2026-05-19 | 6 | 1 | NuGet 8.2.0; no GitHub releases returned |
| P20 | 2023-07-17 | 0 | 0 | no recent commits; no GitHub releases returned |
| P21 | 2021-11-28 | 0 | 0 | no recent commits or releases |
| P22 | 2025-03-13 | 0 | 0 | GitHub releases latest observed 2.4.1 Feb 2024; NuGet 3.2.20 Oct 2026; source-release link unresolved |
| P23 | 2026-10-23 | 4 | 2 identities incl unlinked | GitHub 0.1.4 Apr 2025; test and CI paths |

P18 is actively developed with concentration concerns and unreleased main changes; P19 active with limited activity; P20/P21 inactive in window; P22 package releases continue despite inspected source repo inactivity, so source-package relationship requires clarification, not an inactive-package conclusion; P23 limited activity. P17 zero in window, no release records. P18 and P02 are lower bounds, not exact totals. Component-level maintainer response data remains incomplete; no false response time estimate. The CSV and refreshed graphic are the updated dataset; preceding tables retain their historical screening context.
