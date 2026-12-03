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

## Increment 3 — release divergence and substantive changes

[Compare v2.3.0 with pinned main](https://github.com/dotnet/yarp/compare/v2.3.0...6ec4b30efe64088fc6861da0f27e5e69addc8221): GitHub compare API returned ahead_by=140, behind_by=2, base tag commit 4154b6d1eaa0712597e3482f817b400b55268cae and merge base a91669145d395eb33f16d4c397a90a51c735d1d0. This is graph divergence, not 140 distinct features or a first-parent count.

![Release divergence](assets/release-divergence.svg)

| Merged PR | Change | Production relevance and evidence |
| --- | --- | --- |
| [3027](https://github.com/dotnet/yarp/pull/3027) | Body limit equality | RouteConfig.cs and RouteConfigTests.cs; only MaxRequestBodySize update may be missed |
| [3028](https://github.com/dotnet/yarp/pull/3028) | TLS bounds checks | TlsFrameHelper.cs; defensive checks ported from runtime; no YARP CVE inferred |
| [3052](https://github.com/dotnet/yarp/pull/3052) | TLS parser synchronization | TlsFrameHelper.cs and TlsFrameHelperTests.cs; runtime changes ported |
| [3062](https://github.com/dotnet/yarp/pull/3062) | Kubernetes watch reconnection | ResourceInformer.cs and Kubernetes tests; failure after async watch transition; not assumed present in stable 2.3 |
| [3076](https://github.com/dotnet/yarp/pull/3076) | Route timeout 400 to 504 | HttpForwarder.cs, functional and unit tests; issue #2662 opened 2024-11-20 and closed 2026-11-23 |
| [2985](https://github.com/dotnet/yarp/pull/2985) | Async health probing API | IProbingRequestFactory, ActiveHealthCheckMonitor and tests; potential breaking API change to evaluate on upgrade |

PR metadata and changed-file lists verified; no independent source build or reproduction. These are changes merged after 2.3 GA, not verified fixes in the stable package. Not all main-only defects necessarily affect 2.3.

![Body size configuration reload](assets/body-limit-reload.svg)

Illustrative limits only; effective request size depends on other server and application limits.

![Timeout classification](assets/timeout-classification.svg)

An issue open for ~two years before merge is evidence of a long individual resolution interval, not a project-wide average. No newer GA containing the fix observed.
