# Evidence and verification

Snapshot 2026-12-03. Stable commit 4154b6d1eaa0712597e3482f817b400b55268cae; main 6ec4b30efe64088fc6861da0f27e5e69addc8221. Source files linked inline throughout reports; use pinned links to avoid drifting main. Official docs are supplemental, may reflect a different version.

## Evidence method

- GitHub API branches/main, releases/latest, git/ref/tags/v2.3.0; read-only refresh at initiation and execution start.
- Recursive tree API for both exact commits; untruncated. Stable tree 1,223 entries including directories; 1,017 blob entries, main 1,053 blobs. Direct path/SHA comparison counts 456 differing paths; 122 core, 96 tests. Compare endpoint 140 ahead / 2 behind; file list capped at 300. No complete semantic classification.
- Source inspection of project files, pipeline factory and middleware, config manager, interfaces, state models, health, affinity, forwarding, transforms, runtime counters and selected main counterparts. Source references in each document and [extension catalog CSV](data/extension-catalog.csv).
- Selected upstream test source read for assertions; additional tests inventoried by path/method name. No execution. A unit test on fake HTTP features does not establish Kestrel behavior or production performance.
- Official Microsoft documentation consulted: [extensibility](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/extensibility), [middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/middleware), [config-files](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/config-files), [config-providers](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/config-providers), [extensibility-transforms](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/extensibility-transforms), [timeouts](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/timeouts), [rate-limiting](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/rate-limiting), [dests-health-checks](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/dests-health-checks), [http-client-config](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/http-client-config), [diagnosing-yarp-issues](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/diagnosing-yarp-issues), [direct-forwarding](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/direct-forwarding).
- Activity 1 acceptance, baseline, risks, contribution recommendations and evidence limitations read. Parallel Activity 3 commit observed; no modification of other activities.

## Selected upstream test evidence

| File and method | Assertion read / scope |
| --- | --- |
| [test/ReverseProxy.Tests/Model/ProxyPipelineInitializerMiddlewareTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Model/ProxyPipelineInitializerMiddlewareTests.cs) Invoke_SetsFeatures | Asserts same destination state and cluster model, downstream status; source assertions reviewed |
| [test/ReverseProxy.Tests/Limits/LimitsMiddlewareTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Limits/LimitsMiddlewareTests.cs) Invoke_CombinationsWork | Fake body size feature, expected value equality; source assertion reviewed |
| [test/ReverseProxy.Tests/LoadBalancing/LoadBalancerMiddlewareTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/LoadBalancing/LoadBalancerMiddlewareTests.cs) Invoke_NoPolicySpecified_DefaultsToPowerOfTwoChoices | Mock policy called once with candidates; source assertion reviewed |
| [test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs) BuildConfig_CanBeNotifiedOfProxyConfigSuccessfulAndFailedUpdating | Initial loaded/applied revisions A1/B1 and listener assertions inspected; later portion not exhaustively reviewed |
| [test/ReverseProxy.Tests/Forwarder/ForwarderHttpClientFactoryTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Forwarder/ForwarderHttpClientFactoryTests.cs) CreateClient_OldClientExistsNoConfigChange_ReturnsOldInstance | Asserts invoker identity with equal settings; source assertion reviewed |
| [test/ReverseProxy.Tests/Forwarder/StreamCopierTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Forwarder/StreamCopierTests.cs) Cancelled_Reported / SlowStreams_TelemetryReportsCorrectTime | Asserts canceled result, exception type, transferred content and simulated telemetry timings; source assertions reviewed |
| [test/ReverseProxy.Tests/Forwarder/HttpForwarderTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Forwarder/HttpForwarderTests.cs) | Method inventory includes normal requests, transforms, upgrades, failures; bodies not exhaustively reviewed |
| [test/ReverseProxy.Tests/Routing/ProxyEndpointFactoryTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Routing/ProxyEndpointFactoryTests.cs) | Method inventory includes host/path/match and auth/rate metadata |
| [test/ReverseProxy.Tests/SessionAffinity/SessionAffinityMiddlewareTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/SessionAffinity/SessionAffinityMiddlewareTests.cs) | Successful/failure flow method names inspected |
| [test/ReverseProxy.Tests/Transforms/Builder/TransformBuilderTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Transforms/Builder/TransformBuilderTests.cs) | Provider/factory calls, defaults and invalid transform test names inspected |
| [test/ReverseProxy.Tests/Health/ClusterDestinationsUpdaterTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Health/ClusterDestinationsUpdaterTests.cs) | Available/all list source method names inspected |

Other test locations in CSV/catalog were identified in repository tree, not all read. No claimed execution or pass results. Core source defaults and code paths distinguished from source-derived concurrency interleavings and untested workload hypotheses.

## Limitations

No independent runtime instrumentation, build, benchmark, failure injection, dependency/SBOM scan, ABI diff, exhaustive semantic diff or workload validation. ASP.NET Core/Kestrel and System.Net.Http implementation paths not traced exhaustively into their own repositories; host behavior relies on documented contracts and YARP call sites. Exact old invoker reclamation and transport buffering behavior require later validation. Source tree inspection cannot guarantee public API compatibility or production readiness. Documentation may describe main; source takes precedence. SVGs are self-contained source diagrams with text alternatives; independent browser rendering and accessibility testing not performed. No confidential use cases recorded.

## Governance

Owner approved research and artifact structure, not product implementation, upstream submission or future activities. Final bounded assessment accepted by the owner on 2026-12-03. Preserve current scope and disclose limits.

## Final reconciliation and diagram clarification

Read the committed Activity 2 README and the parallel Activity 3/4 summaries at b7cb7b9c503d2ad98cf8c058cdaa3d85332884e7; no cross-activity blocker. Clarified standalone SVG branching, arrows and state boundaries to avoid representing alternative outcomes as sequential steps. The diagrams are source-derived illustrations, not timed traces. File scope and inventory are verified from committed Git trees and comparison results. No independent graphical rendering performed.

## Owner acceptance and closure — 2026-12-03

The owner explicitly accepted the architecture assessment, recommendations and documented limitations at research revision [67f6309af6b03c978ff0bcca1ea2587ee7c97e75](https://github.com/infoconex/yarp-research/commit/67f6309af6b03c978ff0bcca1ea2587ee7c97e75) and directed formal closure without initiating any subsequent activity. See the [owner acceptance record](README.md#owner-acceptance-and-formal-closure). Existing evidence, diagrams, datasets, risk assessments and proposed validation scenarios are retained unchanged. No new research, implementation, tests or experiments were performed for closure. Changes are confined to Activity 2 governance records.
