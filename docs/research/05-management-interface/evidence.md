# Evidence, baseline and methodology

2026-12-03. Starting HEAD [a9584308a97ce182ff1b3f679745a256d0301139](https://github.com/infoconex/yarp-research/commit/a9584308a97ce182ff1b3f679745a256d0301139), tree 8776ecd714f53b6057f794214f26894f55f19156. Recursive tree contained no Activity 5 directory. Read [approved specification](https://github.com/infoconex/yarp-research/blob/a9584308a97ce182ff1b3f679745a256d0301139/docs/coordination/prompts/5.md), root README, research plan (initial tool output partially truncated), visualization guidelines, coordination README/rules/consolidation/dependencies/validation register. No future predecessor required.

| Activity | Verified closure SHA | Inputs |
|---|---|---|
| A1 | d381a24b9526a84fb214ee0521f0366f91697c4f | README |
| A2 | 860ede3620db68487221723edb0b066632a65d65 | README, management-implications |
| A3 | 13bd620f9be3c1e50ec1027f38d7ec28549b37cb | README |
| A4 | 4228747866d21e018e7f20a396595ae4ccd3ffea | README, management-interface-landscape, project-catalog, recommendations-and-limitations, management-capabilities.csv, selected maintenance/license/version/evidence records |

Compare returned ahead, zero behind and exact matching merge base for all four closure commits; each pinned README records owner acceptance. A1 selective maintenance and ownership/release risk; A2 local health/counters/pools, panic policy, nontransactional runtime changes, stable size-only route equality omission, custom stage before limits; A3 #3083 and #1750 source hypotheses, not reproduced; A4 existing editors, revisions, rollback and ACK. Inherited findings explicitly bounded.

Stable [YARP 2.3.0](https://github.com/dotnet/yarp/tree/4154b6d1eaa0712597e3482f817b400b55268cae), development [main](https://github.com/dotnet/yarp/tree/6ec4b30efe64088fc6861da0f27e5e69addc8221): recursive tree reads succeeded. Live main same SHA; latest public GitHub GA v2.3.0 published 2025-02-27. Main configured 3.0.0-preview.1 per accepted A2, not established released preview; unrelated to Store preview. A2 pinned seam evidence: [IProxyConfigProvider](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IProxyConfigProvider.cs), [IConfigChangeListener](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IConfigChangeListener.cs), [ProxyConfigManager](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Management/ProxyConfigManager.cs), [IProxyStateLookup](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Management/IProxyStateLookup.cs). [Diagnostics documentation](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/diagnosing-yarp-issues).

E1 advertised docs/package; E2 relevant implementation inspected or inherited A4 source finding; E3 specific existing test/scenario inspected (not executed); U unknown, not absence. Partial evidence does not establish end-to-end capability. No E4 independent execution. Candidate IDs in CSV map to pinned sources below. No numeric scoring; must-have failures cannot be averaged away.

Maintenance and license screen inherited from A4: 12 complete months, first page, 100+ lower bound; author identities not staffing; dates not support guarantees. Rechecked GitHub latest releases for Store, ByProxy, YarpAdmin, FastGateway; Aneiang none returned, YA-RP-UI main latest commit verified. Package versions from A4 and public package metadata. Exact release/source binary mapping not generally established. Sail additional candidate from public management UI search; source, README, compose, tree, repository metadata inspected. Not an exhaustive census.

## Pinned candidate evidence

### UI — [YA-RP-UI](https://github.com/advanced-software-solutions/yarp-ui/tree/e5b793798513622f901abdae3b8a70715b42dc53)
- [YARPUI/Services/ProxyConfigService.cs](https://github.com/advanced-software-solutions/yarp-ui/blob/e5b793798513622f901abdae3b8a70715b42dc53/YARPUI/Services/ProxyConfigService.cs)
- [YARPASUI.Tests/Features/Authentication.feature](https://github.com/advanced-software-solutions/yarp-ui/blob/e5b793798513622f901abdae3b8a70715b42dc53/YARPASUI.Tests/Features/Authentication.feature)
- [YARPASUI.Tests/Features/AttachModeConfiguration.feature](https://github.com/advanced-software-solutions/yarp-ui/blob/e5b793798513622f901abdae3b8a70715b42dc53/YARPASUI.Tests/Features/AttachModeConfiguration.feature)

### ST — [ReverseProxy.Store stable](https://github.com/fanslead/ReverseProxy.Store/tree/4e8a097c3969e15440ec227cf48b8b5bf96a1374)
- [ReverseProxy.Store/InStoreConfigProvider.cs](https://github.com/fanslead/ReverseProxy.Store/blob/4e8a097c3969e15440ec227cf48b8b5bf96a1374/ReverseProxy.Store/InStoreConfigProvider.cs)
- [ReverseProxy.WebApi/Program.cs](https://github.com/fanslead/ReverseProxy.Store/blob/4e8a097c3969e15440ec227cf48b8b5bf96a1374/ReverseProxy.WebApi/Program.cs)
- [ReverseProxy.Store/ReverseProxy.Store.csproj](https://github.com/fanslead/ReverseProxy.Store/blob/4e8a097c3969e15440ec227cf48b8b5bf96a1374/ReverseProxy.Store/ReverseProxy.Store.csproj)

### RP — [ReverseProxy.Store preview](https://github.com/fanslead/ReverseProxy.Store/tree/f5abe5b558074a92f16c6e9c11253b449c6a0eac)
- [ReverseProxy.Store/Revisions/RevisionedProxyConfigProvider.cs](https://github.com/fanslead/ReverseProxy.Store/blob/f5abe5b558074a92f16c6e9c11253b449c6a0eac/ReverseProxy.Store/Revisions/RevisionedProxyConfigProvider.cs)
- [ReverseProxy.Store.Distributed/Redis/RedisProxyConfigSubscriber.cs](https://github.com/fanslead/ReverseProxy.Store/blob/f5abe5b558074a92f16c6e9c11253b449c6a0eac/ReverseProxy.Store.Distributed/Redis/RedisProxyConfigSubscriber.cs)
- [ReverseProxy.WebApi/Controllers/V1/RevisionsController.cs](https://github.com/fanslead/ReverseProxy.Store/blob/f5abe5b558074a92f16c6e9c11253b449c6a0eac/ReverseProxy.WebApi/Controllers/V1/RevisionsController.cs)
- [ReverseProxy.WebApi/Program.cs](https://github.com/fanslead/ReverseProxy.Store/blob/f5abe5b558074a92f16c6e9c11253b449c6a0eac/ReverseProxy.WebApi/Program.cs)
- [ReverseProxy.WebApi/Application/Configuration/ConfigRevisionService.cs](https://github.com/fanslead/ReverseProxy.Store/blob/f5abe5b558074a92f16c6e9c11253b449c6a0eac/ReverseProxy.WebApi/Application/Configuration/ConfigRevisionService.cs)
- [tests/ReverseProxy.Store.Tests/Revisions/RevisionedProxyConfigProviderTests.cs](https://github.com/fanslead/ReverseProxy.Store/blob/f5abe5b558074a92f16c6e9c11253b449c6a0eac/tests/ReverseProxy.Store.Tests/Revisions/RevisionedProxyConfigProviderTests.cs)

### BY — [ByProxy](https://github.com/timconner/ByProxy/tree/861fed5f765f439b68a86b0fff679db717dc1928)
- [Services/ConfigurationService.cs](https://github.com/timconner/ByProxy/blob/861fed5f765f439b68a86b0fff679db717dc1928/Services/ConfigurationService.cs)
- [Program.cs](https://github.com/timconner/ByProxy/blob/861fed5f765f439b68a86b0fff679db717dc1928/Program.cs)

### YA — [YarpAdmin](https://github.com/ranjeethmd/YarpAdmin/tree/ca49a8a4e1bfc2b8b46c7d7bd9fd21d578e28798)
- [YarpAdmin/YarpAdminExtensions.cs](https://github.com/ranjeethmd/YarpAdmin/blob/ca49a8a4e1bfc2b8b46c7d7bd9fd21d578e28798/YarpAdmin/YarpAdminExtensions.cs)
- [YarpAdmin/Services/ConfigurationStore.cs](https://github.com/ranjeethmd/YarpAdmin/blob/ca49a8a4e1bfc2b8b46c7d7bd9fd21d578e28798/YarpAdmin/Services/ConfigurationStore.cs)
- [YarpAdmin.Tests/InMemoryYarpConfigurationStoreTests.cs](https://github.com/ranjeethmd/YarpAdmin/blob/ca49a8a4e1bfc2b8b46c7d7bd9fd21d578e28798/YarpAdmin.Tests/InMemoryYarpConfigurationStoreTests.cs)

### FG — [FastGateway](https://github.com/239573049/FastGateway/tree/85c589b8456098a5c761cd2833fdc0038ede09af)
- [src/FastGateway/Cluster/ClusterConfigApplier.cs](https://github.com/239573049/FastGateway/blob/85c589b8456098a5c761cd2833fdc0038ede09af/src/FastGateway/Cluster/ClusterConfigApplier.cs)
- [src/FastGateway/Cluster/ClusterNodeAgentService.cs](https://github.com/239573049/FastGateway/blob/85c589b8456098a5c761cd2833fdc0038ede09af/src/FastGateway/Cluster/ClusterNodeAgentService.cs)
- [tests/FastGateway.Tests/ClusterProtocolTests.cs](https://github.com/239573049/FastGateway/blob/85c589b8456098a5c761cd2833fdc0038ede09af/tests/FastGateway.Tests/ClusterProtocolTests.cs)

### AN — [Aneiang.Yarp](https://github.com/AneiangSoft/Aneiang.Yarp/tree/6ba871a0f0304957d3f178931434f5e9fc6cf16b)
- [src/Aneiang.Yarp/Services/GatewayControlPlaneSecurityValidator.cs](https://github.com/AneiangSoft/Aneiang.Yarp/blob/6ba871a0f0304957d3f178931434f5e9fc6cf16b/src/Aneiang.Yarp/Services/GatewayControlPlaneSecurityValidator.cs)
- [src/Aneiang.Yarp/Services/AneiangProxyConfigProvider.cs](https://github.com/AneiangSoft/Aneiang.Yarp/blob/6ba871a0f0304957d3f178931434f5e9fc6cf16b/src/Aneiang.Yarp/Services/AneiangProxyConfigProvider.cs)
- [src/Aneiang.Yarp.Dashboard/Infrastructure/Auth/DashboardAuthFilter.cs](https://github.com/AneiangSoft/Aneiang.Yarp/blob/6ba871a0f0304957d3f178931434f5e9fc6cf16b/src/Aneiang.Yarp.Dashboard/Infrastructure/Auth/DashboardAuthFilter.cs)
- [src/Aneiang.Yarp.Dashboard/Modules/GatewayConfig/Services/ConfigChangeAuditLog.cs](https://github.com/AneiangSoft/Aneiang.Yarp/blob/6ba871a0f0304957d3f178931434f5e9fc6cf16b/src/Aneiang.Yarp.Dashboard/Modules/GatewayConfig/Services/ConfigChangeAuditLog.cs)

### SA — [Sail](https://github.com/lqlive/sail/tree/cf344d07e1986d53b62a254bd6d07a13e1dec9ca)
- [README.md](https://github.com/lqlive/sail/blob/cf344d07e1986d53b62a254bd6d07a13e1dec9ca/README.md)
- [docker-compose.yml](https://github.com/lqlive/sail/blob/cf344d07e1986d53b62a254bd6d07a13e1dec9ca/docker-compose.yml)
- [src/Sail/Program.cs](https://github.com/lqlive/sail/blob/cf344d07e1986d53b62a254bd6d07a13e1dec9ca/src/Sail/Program.cs)
- [src/Sail.Proxy/Program.cs](https://github.com/lqlive/sail/blob/cf344d07e1986d53b62a254bd6d07a13e1dec9ca/src/Sail.Proxy/Program.cs)
- [src/Sail.Compass/ConfigProvider/ProxyConfigProvider.cs](https://github.com/lqlive/sail/blob/cf344d07e1986d53b62a254bd6d07a13e1dec9ca/src/Sail.Compass/ConfigProvider/ProxyConfigProvider.cs)
- [src/Sail.Compass/Sail.Compass.csproj](https://github.com/lqlive/sail/blob/cf344d07e1986d53b62a254bd6d07a13e1dec9ca/src/Sail.Compass/Sail.Compass.csproj)
- [tests/Sail.FunctionalTests/Apis/RouteApiTests.cs](https://github.com/lqlive/sail/blob/cf344d07e1986d53b62a254bd6d07a13e1dec9ca/tests/Sail.FunctionalTests/Apis/RouteApiTests.cs)

Package references: [YA-RP-UI](https://www.nuget.org/packages/YA-RP-UI/0.4.1), [Store stable](https://www.nuget.org/packages/ReverseProxy.Store/2.3.0), [Store preview](https://www.nuget.org/packages/ReverseProxy.Store/3.0.0-preview.1), [Aneiang](https://www.nuget.org/packages/Aneiang.Yarp/2.3.0.30). GitHub release collections for ByProxy, YarpAdmin, FastGateway and Store corroborated dates. A4 inherited Redis limiter, local limiter, source manifests, initial security findings and maintenance counts.

## Limitations

Selected source files and bounded excerpts, selected tests/scenarios only; no full endpoint auth audit, license legal review, SBOM/CVE or provenance assessment, comprehensive maintenance recensus, demand study, performance measurements or independent human peer review. A tool-call batch limit interrupted one source batch; priority Aneiang audit path subsequently read. Some A4 inherited findings not directly reverified. Sail YARP version, full release and maintainer history unresolved. No tests run, no installation, no builds, no failure injection. SVG source generated with title/desc/viewBox, explicit colors and no external assets/scripts; no renderer available in repository workflow. External links not exhaustively tested; source links based on retrieved paths. Unknowns are adoption/validation gates, not confirmed missing functionality.