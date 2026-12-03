# Verified baseline

Assessment: 2026-12-03. Research repository main before preservation: [5bc9fdf](https://github.com/infoconex/yarp-research/commit/5bc9fdf2216c7dce3935b10be53e60ba8605c8d4). README and approved research plan reviewed. Public, writable, not archived.

Upstream: [dotnet/yarp](https://github.com/dotnet/yarp), public MIT, created 2020-03-05, not archived or disabled. Snapshot: 9,667 stars, 942 forks, 195 open issues and PRs combined. Most recent repository push 2026-11-30 UTC. Default branch main at [6ec4b30efe64088fc6861da0f27e5e69addc8221](https://github.com/dotnet/yarp/commit/6ec4b30efe64088fc6861da0f27e5e69addc8221), committed 2026-11-23, "Allow QUERY in route Match.Methods (#3079)". Stars and forks do not measure actual production adoption.

## Release and support

| Item | Released 2.3.0 | Main development |
| --- | --- | --- |
| Version | 2.3.0 | 3.0.0-preview.1 configuration |
| Date | 2025-02-27 | no established release date |
| Targets | net6.0, net7.0, net8.0 | ReleaseTFMs net10.0 |
| Development target | — | net11.0 |
| Configured test TFMs | — | net10.0; net11.0; net12.0 |

![Release timeline](assets/release-timeline.svg)

Sources: [release](https://github.com/dotnet/yarp/releases/tag/v2.3.0), [NuGet](https://www.nuget.org/packages/Yarp.ReverseProxy), [Versions.props](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/eng/Versions.props), [TFMs.props](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/TFMs.props). The preview label is a build configuration, not evidence of a published preview. No newer GitHub release found; independently refresh NuGet and daily feeds before final acceptance.

[Support policy](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/docs/roadmap.md) identifies YARP 2.3 as supported; 2.2 support ended 2025-08-27, 2.1 on 2025-03-03, 2.0 on 2024-05-17. Major/minor releases receive security and major behavioral defect support until next GA plus six months; minor behavior defects on patch releases until next GA. Typical bug response expectation 24 hours, not a guarantee or 24/7 service. Security reporting through [MSRC](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/SECURITY.md).

YARP runtime compatibility and Microsoft runtime servicing are separate. .NET 10 LTS is a candidate for deployment validation, not a validated production recommendation. Check [official .NET lifecycle](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) at selection time. No build or workload test performed.

## Build infrastructure

[Azure PR pipeline](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/azure-pipelines-pr.yml) configures Windows, Ubuntu and macOS builds and test-result publication. [Actions](https://github.com/dotnet/yarp/actions) showed successful Dockerfiles Build and Markdownlint PR workflows on 2026-11-30. [Release pipeline](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/dotnet-yarp-release.yml) exists. Full test and release execution history not verified.

## Increment 3 — package and runtime baseline

[NuGet package listing](https://www.nuget.org/packages/Yarp.ReverseProxy/2.3.0) retrieved 2026-12-03 lists 2.3.0 (2025-02-27) as latest in the visible version table. No newer public release observed. Daily feed availability not independently tested. [Microsoft .NET lifecycle](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) identifies .NET 10 and 11 as active and 8/9 as ended 2026-11-10. .NET 10 LTS is proposed for future validation, not an approved platform decision. Package target frameworks and runtime servicing are distinct.

## Final roadmap and delivery verification

[Milestone 29 — YARP 3.0](https://github.com/dotnet/yarp/milestone/29), as of 2026-12-03: 3 open issues, 1 open PR, 12 closed issues, 68 closed PRs. 80/84 closed (95.2%); no due date. GitHub milestone metadata in search responses agrees with totals; older cached public HTML showed 7 open and is superseded by this snapshot. Open items [2821](https://github.com/dotnet/yarp/issues/2821), [2997](https://github.com/dotnet/yarp/issues/2997), [3060](https://github.com/dotnet/yarp/issues/3060), [3073](https://github.com/dotnet/yarp/pull/3073) (last two linked). Milestone closure is not readiness or release timing.

![Milestone](assets/yarp-3-milestone.svg)

All 23 visible branches checked; release/1.0 through release/2.3 and release/latest exist, but no public release/3.0 branch observed. Main remains 3.0.0-preview.1; ReleaseTFMs net10.0; note Versions.props still specifies YarpNugetVersion=2.3.0 for container app dependencies. Distinguish container artifacts from library builds; a main commit does not automatically imply a particular container includes it. [Release guide](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/docs/operations/Release.md), [branching guide](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/docs/operations/Branching.md), and [daily builds](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/docs/DailyBuilds.md) inspected. Release flow requires successful build selection, validation, manual approval, publishing, tagging and release notes; no execution schedule or approver roster verified.

![Release process](assets/release-process.svg)

Daily packages explicitly unsupported for production. Public daily feed service index accessible; package version endpoint inaccessible. Actual latest nightly package version remains unverified. NuGet public gallery refreshed and confirms 2.3.0 and latest visible prerelease 2.2.0-preview.1.24266.1. Current supported .NET host candidates 10 LTS and 11 STS; actual app compatibility not tested. Official Aspire docs default to a nightly YARP container tag; do not equate integration with production support for that tag.

### CI evidence

Latest 30 GitHub Actions runs on December 3: 28 success, 2 action_required (container-logging PR branch). Both Dockerfiles Build and Markdownlint ran; no complete Azure pipeline execution history or aggregate unit/functional test results accessible. PR files show regression tests added for selected changes. This is evidence of CI activity and test maintenance, not proof that every change passed all tests. Public [Actions](https://github.com/dotnet/yarp/actions) and [PR pipeline](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/azure-pipelines-pr.yml).
