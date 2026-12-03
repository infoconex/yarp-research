# Evidence, baseline and methods

Observed 2026-12-03. Research repository main at launch a9584308a97ce182ff1b3f679745a256d0301139; second status inspection 6bae20f2ad622de32c90f89b0d5a70b72aca8bb5; current pre-write 7b0db6d96f16f28af84c9e0f3bd1451bae622e9c, tree ed19bd32c2ddcb75fca405bc0f4603019476c731. Public repo, push permission verified; no prior owned paths. Read approved prompt, project README, research plan, visualization guidelines, coordination README/consolidation/dependency matrix/rules/validation register.

## Accepted predecessors

| Activity | Verified closure | Record |
|---|---|---|
| A1 | d381a24b9526a84fb214ee0521f0366f91697c4f | [README](https://github.com/infoconex/yarp-research/blob/d381a24b9526a84fb214ee0521f0366f91697c4f/docs/research/01-upstream-project-health/README.md) |
| A2 | 860ede3620db68487221723edb0b066632a65d65 | [README](https://github.com/infoconex/yarp-research/blob/860ede3620db68487221723edb0b066632a65d65/docs/research/02-source-code-architecture/README.md) |
| A3 | 13bd620f9be3c1e50ec1027f38d7ec28549b37cb | [README](https://github.com/infoconex/yarp-research/blob/13bd620f9be3c1e50ec1027f38d7ec28549b37cb/docs/research/03-contribution-opportunities/README.md) |
| A4 | 4228747866d21e018e7f20a396595ae4ccd3ffea | [README](https://github.com/infoconex/yarp-research/blob/4228747866d21e018e7f20a396595ae4ccd3ffea/docs/research/04-ecosystem-research/README.md) |

Explicit owner acceptance read; all four comparisons against initial HEAD reported ahead, behind=0. Required details reviewed at pinned closures: [A2 runtime state](https://github.com/infoconex/yarp-research/blob/860ede3620db68487221723edb0b066632a65d65/docs/research/02-source-code-architecture/runtime-state-and-isolation.md), [A2 configuration](https://github.com/infoconex/yarp-research/blob/860ede3620db68487221723edb0b066632a65d65/docs/research/02-source-code-architecture/configuration-architecture.md), [A4 enterprise coverage](https://github.com/infoconex/yarp-research/blob/4228747866d21e018e7f20a396595ae4ccd3ffea/docs/research/04-ecosystem-research/enterprise-capability-coverage.md), [A4 adjacent technologies](https://github.com/infoconex/yarp-research/blob/4228747866d21e018e7f20a396595ae4ccd3ffea/docs/research/04-ecosystem-research/adjacent-technologies.md).

## YARP source evidence

Latest release API returned [v2.3.0](https://github.com/dotnet/yarp/releases/tag/v2.3.0), published 2025-02-27; upstream main 6ec4b30efe64088fc6861da0f27e5e69addc8221, stable 4154b6d1eaa0712597e3482f817b400b55268cae, both commit objects fetched. Development configured 3.0.0-preview.1 according to A2, not a published preview.

| ID | Source and finding | Capability classification |
|---|---|---|
| Y1 | [HealthyOrPanic stable](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Health/HealthyOrPanicDestinationsPolicy.cs), [main](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Health/HealthyOrPanicDestinationsPolicy.cs); [HealthyAndUnknown stable](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Health/HealthyAndUnknownDestinationsPolicy.cs), [main](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Health/HealthyAndUnknownDestinationsPolicy.cs). Both baselines reread: panic returns all if filtered list empty; alternative excludes known unhealthy, not unknown. | Native/config |
| Y2 | [ForwarderMiddleware stable](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/ForwarderMiddleware.cs), [main](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Forwarder/ForwarderMiddleware.cs). Local counters increment/decrement around forwarding; route cluster versus feature cluster discrepancy (#1750 hypothesis). | Native, not admission |
| Y3 | [RouteConfig stable](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/RouteConfig.cs), [main](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Configuration/RouteConfig.cs). Stable Equals/GetHashCode omit MaxRequestBodySize; development includes it. Runtime effect not measured. | Native limitation |
| Y4 | [ProxyConfigManager](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Management/ProxyConfigManager.cs), [InMemoryConfigProvider](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/InMemoryConfigProvider.cs), [IConfigChangeListener](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IConfigChangeListener.cs). A2 inspected sequential apply, live references, provider snapshot and notifications. | Native seam/custom fleet lifecycle |
| Y5 | [ActiveHealthCheckMonitor](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Health/ActiveHealthCheckMonitor.cs), [TransportFailureRateHealthPolicy](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Health/TransportFailureRateHealthPolicy.cs), [DestinationHealthUpdater](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Health/DestinationHealthUpdater.cs). Accepted A2/A3: local health history and #3083 reactivation hypothesis. | Native/local |
| Y6 | [ForwarderHttpClientFactory](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/ForwarderHttpClientFactory.cs), [PowerOfTwoChoicesLoadBalancingPolicy](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/LoadBalancing/PowerOfTwoChoicesLoadBalancingPolicy.cs). A2: local handler pools and approximate selection, not resource guarantees. | Native/external isolation |
| Y7 | [YARP rate limiting](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/rate-limiting), [health checks](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/dests-health-checks). | ASP.NET Core/native/config |
| Y8 | [Upstream test tree](https://github.com/dotnet/yarp/tree/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests), A2 selected ProxyConfigManagerTests, HealthyOrPanicDestinationsPolicyTests, DestinationHealthUpdaterTests inspected in predecessor. | Source/test evidence; not execution |

## External evidence

Public documentation/search excerpts retrieved 2026-12-03. Pattern evidence, not product adoption; external docs may change.

| ID | Source | Relevance |
|---|---|---|
| E1 | [Multi-region network design](https://learn.microsoft.com/en-us/azure/networking/design-guide/multi-region), [deployment stamps](https://learn.microsoft.com/azure/architecture/patterns/deployment-stamp) | Self-sufficient stamps and alternatives |
| E2 | [DNS traffic steering](https://learn.microsoft.com/en-us/azure/traffic-manager/traffic-manager-how-it-works), [monitoring](https://learn.microsoft.com/en-us/azure/traffic-manager/traffic-manager-monitoring), [FAQ](https://learn.microsoft.com/en-us/azure/traffic-manager/traffic-manager-faqs) | Cached answers, health probes and existing connections |
| E3 | [Google SRE cascading failures](https://sre.google/sre-book/addressing-cascading-failures/) | Overload propagation, shedding, bounded retries |
| E4 | [RFC 9110 §9.2.2](https://www.rfc-editor.org/rfc/rfc9110.html#section-9.2.2) | Non-idempotent proxy retry prohibition |
| E5 | [Envoy 1.40 RLQS](https://www.envoyproxy.io/docs/envoy/v1.40.0/configuration/http/http_filters/rate_limit_quota_filter), [API](https://www.envoyproxy.io/docs/envoy/v1.40.0/api-v3/extensions/filters/http/rate_limit_quota/v3/rate_limit_quota.proto) | Periodic local quota assignments, fallback |
| E6 | [Kong hybrid](https://developer.konghq.com/gateway/hybrid-mode/), [CP/DP communication](https://developer.konghq.com/gateway/cp-dp-communication/) | Separate management plane and cached configuration |
| E7 | [Kubernetes endpoint termination](https://kubernetes.io/docs/tutorials/services/pods-and-endpoint-termination-flow/), [pod termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-termination/) | Readiness vs serving/terminating |
| E8 | [Disaster recovery](https://learn.microsoft.com/en-us/azure/well-architected/design-guides/disaster-recovery), [reliability metrics](https://learn.microsoft.com/en-us/azure/well-architected/reliability/metrics) | RTO/RPO and workload SLO |

Method: source and accepted research inspection; trace failure dependencies; compare synthetic equal workloads and qualitative tradeoffs. No builds, tests, measurements, human peer review, security audit, exhaustive cloud comparison or provider SLA claims. Directly reread selected source files in both baselines; other source/test details inherited from accepted research. SVG structure and relative paths checked programmatically; no independent SVG rendering or exhaustive link audit.

## Integrated baseline

Accepted 5, 6A–6C and 7A evidence and exact closure/assessment revisions are indexed in [integration-and-handoffs.md](integration-and-handoffs.md). Initial upstream verification retained; no new runtime or product behavior asserted. The accepted findings are source/documentary and limitations remain. 
