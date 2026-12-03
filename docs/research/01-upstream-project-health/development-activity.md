# Development activity

36 complete UTC calendar months, December 2023 through November 2026. Main pinned at [6ec4b30efe64088fc6861da0f27e5e69addc8221](https://github.com/dotnet/yarp/commit/6ec4b30efe64088fc6861da0f27e5e69addc8221). December 2026 excluded as partial.

![Monthly commits](assets/monthly-commits.svg)

![Annual development](assets/annual-development.svg)

| Period | Total | Automation authors | Other authors | Stable releases |
| --- | ---: | ---: | ---: | ---: |
| Dec 2023–Nov 2024 | 112 | 54 | 58 | 1 |
| Dec 2024–Nov 2025 | 117 | 52 | 65 | 1 |
| Dec 2025–Nov 2026 | 58 | 34 | 24 | 0 |

Total down 50.4% and other-author commits down 63.1% year-over-year. November 2026 had 13 commits, including 9 other-author commits. One month does not establish a sustained recovery.

![Release intervals](assets/release-intervals.svg)

The 644-day ongoing gap exceeds the prior completed intervals of 276, 291 and 177 days. The current gap is not a completed release interval.

## Examples of meaningful changes

| PR | Date (main commit UTC) | Change |
| --- | --- | --- |
| [3079](https://github.com/dotnet/yarp/pull/3079) | 2026-11-23 | QUERY route matching |
| [3076](https://github.com/dotnet/yarp/pull/3076) | 2026-11-23 | Report route timeouts as 504 |
| [3074](https://github.com/dotnet/yarp/pull/3074) | 2026-11-18 | Configure .NET 12 test target |
| [3077](https://github.com/dotnet/yarp/pull/3077) | 2026-11-18 | Embed PDBs |
| [3056](https://github.com/dotnet/yarp/pull/3056) | 2026-11-03 | Migrate to .NET 10 LTS |
| [3062](https://github.com/dotnet/yarp/pull/3062) | 2026-10-29 | Kubernetes watch reconnection |
| [3052](https://github.com/dotnet/yarp/pull/3052) | 2026-09-11 | Port TLS parsing changes |

Evidence is commit metadata, not source-diff or behavioral verification. Merged changes are not necessarily released. Automation classification uses author accounts, not semantic change classification. Full substantive-change review remains outstanding.

Data: [monthly commits](data/monthly-commits.csv), [selected releases](data/releases.csv). See [evidence](evidence.md) for counting rules.

## Maintainer and author concentration

The latest 12 months contain 24 non-automation commits across 16 author accounts, of which eight were attributed to the sole listed code owner. This does not measure individual effort or approvals. See [community and maintainers](community-and-maintainers.md) for ownership, issue/PR activity and substantive review evidence.
