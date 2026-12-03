# Evidence and methods

Snapshot date 2026-12-03. Research starting HEAD 5bc9fdf2216c7dce3935b10be53e60ba8605c8d4; upstream pinned HEAD 6ec4b30efe64088fc6861da0f27e5e69addc8221. Public repository metrics and source were obtained via authenticated GitHub read endpoints. Snapshot counts may change.

## Sources

- [Repository metadata](https://api.github.com/repos/dotnet/yarp)
- [Pinned main commit](https://github.com/dotnet/yarp/commit/6ec4b30efe64088fc6861da0f27e5e69addc8221)
- [GitHub releases](https://api.github.com/repos/dotnet/yarp/releases)
- [Commit API](https://api.github.com/repos/dotnet/yarp/commits?sha=6ec4b30efe64088fc6861da0f27e5e69addc8221)
- [Support policy](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/docs/roadmap.md)
- [Version configuration](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/eng/Versions.props) and [framework targets](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/TFMs.props)
- [Security policy](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/SECURITY.md), [contribution guide](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/CONTRIBUTING.md)
- [PR pipeline](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/azure-pipelines-pr.yml), [Actions](https://github.com/dotnet/yarp/actions), [release pipeline](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/dotnet-yarp-release.yml)
- [Issue #3044](https://github.com/dotnet/yarp/issues/3044) and [comments API](https://api.github.com/repos/dotnet/yarp/issues/3044/comments)
- [Open issue search](https://github.com/dotnet/yarp/issues?q=is%3Aissue+is%3Aopen), [older open issues](https://github.com/dotnet/yarp/issues?q=is%3Aissue+is%3Aopen+created%3A%3C2024-12-01), [open PRs](https://github.com/dotnet/yarp/pulls?q=is%3Apr+is%3Aopen)

## Counting

For each complete month query commits with sha=6ec4b30efe64088fc6861da0f27e5e69addc8221, since=first day 00:00:00Z, until=last day 23:59:59Z, per_page=100. No month reached 100. Raw reachable history, not first-parent only; includes one multi-parent commit (September 2026), so counts are not distinct changes or PRs. Automation author if login ends in [bot], equals dotnet-maestro or Copilot; other includes unlinked authors. No claim of human-only authorship or substantive work. Monthly totals reconciled against annual totals. Release intervals use UTC calendar dates, not precise elapsed timestamps. Selected release CSV includes the preceding comparison baseline, not complete historical releases.

Issue/PR search counts use repo:dotnet/yarp with is:issue or is:pr and is:open; older query adds created:<2024-12-01. Search returned incomplete_results=false. No severity classification. Single response case selected for roadmap relevance.

## Limitations

Raw API response bodies not archived; derived CSVs and reproducible query definitions are preserved. Contributor affiliation/roles, detailed diff classification, full issue/PR trends, security advisory history, milestones and full Azure Pipelines results remain unverified. The connector rejected the milestones endpoint. No independent build, test, benchmark or workload validation performed. The NuGet/daily-feed and runtime lifecycle require explicit confirmation before final acceptance. SVGs recreate the analytical visuals as standalone static source rather than preserving interactive chat controls.

## Governance

Owner approved the structure and visualization approach in conversation on 2026-12-03. Preliminary findings are not final accepted conclusions. No subsequent activity, feature implementation or upstream action authorized.

## Increment 2 — evidence and counting rules

- [Pinned CODEOWNERS](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/.github/CODEOWNERS), [#3029 changed files](https://github.com/dotnet/yarp/pull/3029/files), [#3064 maintainer statement](https://github.com/dotnet/yarp/issues/3064#issuecomment-6422157133).
- GitHub search endpoint: repo:dotnet/yarp is:issue created:START..END; is:issue is:closed closed:START..END; is:pr created:START..END; is:pr is:merged merged:START..END. Inclusive UTC dates in three complete Dec–Nov periods. Use total_count, not page length, for event flows; all returned incomplete_results=false. Closed search reflects currently closed objects with matching closed_at, not a count of every historical closure/reopen transition.
- Latest creation cohort queried with per_page=100, sort=created, order=desc. All 30 issues and 69 PRs returned; group recognized automation accounts first (Maestro, Copilot, bot suffix), MEMBER next, NONE/CONTRIBUTOR otherwise. No other categories returned. Outcomes use state and pull_request.merged_at as observed 2026-12-03. Median elapsed time from created_at to closed_at or merged_at for completed subset only. No survival model; open cases excluded from durations. GitHub association does not verify employer or historical association at creation.
- Commit author counts derived from monthly queries in increment 1. See data/commit-authors.csv.
- Individual issue comment endpoints and PR metadata, review and inline comment endpoints inspected for purposively selected cases listed in community-and-maintainers.md. No probability sampling. Source links by item number; response time approximation is elapsed UTC time. Bot, author self-comment and substantive code-owner comment distinguished; no claim that every channel was checked for every issue. Seven merge actors inspected; not a population estimate.
- [Public NuGet listing](https://www.nuget.org/packages/Yarp.ReverseProxy/2.3.0) still shows 2.3.0 in available search results. Exact live feed status and Microsoft staffing/permissions not established.
- No upstream actions, independent reproduction or test runs. Additional assets use the approved assets/data convention; no new research activity.

## Increment 3 sources and methods

- [NuGet listing](https://www.nuget.org/packages/Yarp.ReverseProxy/2.3.0), [runtime lifecycle](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core), [Azure App Service case study](https://devblogs.microsoft.com/dotnet/bringing-kestrel-and-yarp-to-azure-app-services/), [Microsoft AI case study](https://devblogs.microsoft.com/dotnet/building-a-scalable-gateway-for-microsoft-ai/), [Aspire integration](https://learn.microsoft.com/en-us/dotnet/aspire/proxies/yarp-integration). Retrieved 2026-12-03. Downloads are cumulative, approximate display totals except selected per-version numbers.
- [GitHub compare API](https://api.github.com/repos/dotnet/yarp/compare/v2.3.0...6ec4b30efe64088fc6861da0f27e5e69addc8221?per_page=100) and second page. ahead_by=140, behind_by=2. PR details and changed-file endpoints for 3027, 3028, 3052, 3076, 2985, 3062; open PR 3073. No complete semantic classification of all commits or test execution.
- [2022 MSRC advisory](https://msrc.microsoft.com/update-guide/vulnerability/CVE-2022-26924), [2023 GitHub advisory](https://github.com/dotnet/yarp/security/advisories/GHSA-jrjw-qgr2-wfcg), [release history](https://github.com/dotnet/yarp/releases), [secondary advisory index](https://advisories.gitlab.com/pkg/nuget/yarp.reverseproxy/). Repository advisory collection endpoint rejected; individual 2022 GitHub advisory unavailable via web, supported by release notes and secondary index. No vulnerability-free claim.
- GitHub issue search repo:dotnet/yarp is:issue is:open label:"Type: Bug" (26); with created:<2024-12-01 (18); label:tenet-performance (4). All returned incomplete_results=false. Selected reports inspected by issue and comment API (2582, 2837, 1793, 2721, 1750, 2427); #3083 and #3060 from previous/direct PR metadata. No attachments downloaded or reports executed.
- Data: [NuGet adoption](data/nuget-adoption.csv), [selected unreleased changes](data/unreleased-changes.csv), [risk snapshot](data/production-risk-metrics.csv). Graphics are self-contained illustrative SVGs; no independent browser rendering or production validation.
- Research and upstream HEAD reverified before changes. Additional diagrams and data follow approved structure; no new activity or upstream action.

## Final evidence reconciliation

- 287 commit records retrieved and categorized by primary subject with explicit per-commit classifications in [data/commit-classification.csv](data/commit-classification.csv); selected source and PR evidence supplements subject analysis. Period totals reconcile with monthly counts. Automation account vs purpose classifications are intentionally different (Copilot product changes are counted by purpose; one human merge integrates Maestro updates).
- All historical issue and PR creation cohorts retrieved with per_page=100 and ascending creation ordering, pages through total_count; unique item counts reconcile, incomplete_results=false. See historical-cohorts.csv. All outcomes observed Dec 3; no fixed-age survival comparison. Latest issue cohort: 19 nonempty comments collections reviewed, 11 zero-comment records; 25 nonmember-associated author reports. Issue-response-cohort.csv stores first substantive non-author MEMBER comment if visible. Not a formal maintainer SLA or employer attribution.
- Milestone searches separated is:issue/is:pr and is:open/is:closed; returned milestone metadata due_on=null, 4 open and 80 closed. [Milestone](https://github.com/dotnet/yarp/milestone/29), [releases API](https://api.github.com/repos/dotnet/yarp/releases), [branches API](https://api.github.com/repos/dotnet/yarp/branches), [release guide](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/docs/operations/Release.md), [daily builds](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/docs/DailyBuilds.md). Public daily service index accessible, package-version endpoint inaccessible. Exact nightly artifact not verified.
- GitHub Actions API latest 30 results: 28 success, 2 action_required; full Azure pipelines/internal approval not available. Do not infer unit test pass rate.
- Direct source corroboration at v2.3.0 and pinned main for candidates #3083 and #1750; no runtime experiments. Source paths and methods in contribution-opportunities.md. Public documentation confirms an existing diagnostics guide; no duplicate FAQ proposal.
- [NuGet gallery](https://www.nuget.org/packages/Yarp.ReverseProxy/2.3.0) rechecked: selected per-version and adoption values match prior increment. Package owners Microsoft and dotnetframework. [Official .NET lifecycle](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) rechecked. [Aspire integration](https://aspire.dev/integrations/reverse-proxies/yarp/) explicitly uses nightly image; distinguish package and image support.
- Final remaining limits: current exact Microsoft staffing/employee affiliation, authorization/backup release approvers, daily package version, full CI/internal pipeline execution, comprehensive security/dependency audit, semantic diff of every commit, PR response population and current production behavior. Bounded research complete for owner review; no tests or subsequent activities conducted. Analytical multidisciplinary review is not independent human review. No private or proprietary requirements recorded. SVG source, relative links and data preserved; GitHub visual rendering has not been independently checked for every asset.

## Owner acceptance and closure — 2026-12-03

The owner explicitly accepted the final assessment, recommendations and documented limitations at research revision [37bc34e868d6cc5595d2232ccbc6e169486cfdde](https://github.com/infoconex/yarp-research/commit/37bc34e868d6cc5595d2232ccbc6e169486cfdde) and directed formal closure without starting Activity 2. See the [closure record](README.md#owner-acceptance-and-formal-closure). This is acceptance of the bounded research, not validation of unresolved findings or authorization of production use. No new research, experiments, implementation or upstream action were undertaken for this closure. Existing evidence, datasets and graphics are retained unchanged.
