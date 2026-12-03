# Evidence log

Snapshot 2026-12-03. Activity 1 README, research plan, visualization guidelines, baseline, development, community, sustainability, risks and contribution reports reviewed at d381a24b9526a84fb214ee0521f0366f91697c4f. Upstream main 6ec4b30efe64088fc6861da0f27e5e69addc8221 at start. GitHub repository metadata, default branch commits, recursive trees, pinned file reads, latest issue/PR/CI/release endpoints used. No raw API payloads archived. Search results cached at varying times; package versions observed not necessarily latest. 

Pinned source:
- [Aneiang](https://github.com/AneiangSoft/Aneiang.Yarp/tree/6ba871a0f0304957d3f178931434f5e9fc6cf16b): src/Aneiang.Yarp/Aneiang.Yarp.csproj, src/Aneiang.Yarp.Plugin.RateLimit.Redis/Middleware/RedisRateLimitMiddleware.cs, RedisLuaRateLimitStore.cs in same plugin root, src/Aneiang.Yarp/Services/GatewayControlPlaneSecurityValidator.cs; [NuGet](https://www.nuget.org/packages/Aneiang.Yarp/2.3.0.30), [issue #7](https://github.com/AneiangSoft/Aneiang.Yarp/issues/7).
- [YA-RP-UI](https://github.com/advanced-software-solutions/yarp-ui/tree/e5b793798513622f901abdae3b8a70715b42dc53): YARPUI/YARPASUI.csproj, YARPUI/Services/ProxyConfigService.cs (initial portion), YARPUI/Hosting/YarpUiEndpointRouteBuilderExtensions.cs, YARPASUI.Tests/Features/AttachModeConfiguration.feature, .github/workflows/build.yml; [NuGet 0.4.1](https://www.nuget.org/packages/YA-RP-UI/0.4.1).
- [ReverseProxy.Store](https://github.com/fanslead/ReverseProxy.Store/tree/f5abe5b558074a92f16c6e9c11253b449c6a0eac): README.md, Directory.Packages.props, Directory.Build.props, ReverseProxy.Store/ReverseProxy.Store.csproj, ReverseProxy.Store.Distributed/Redis/RedisProxyConfigSubscriber.cs. Initially found older Opzet fork, excluded from canonical project count; its net8/YARP2.1 source must not be attributed to current original.
- [SharpyProxy](https://github.com/vfrz/SharpyProxy/tree/f843e2dd1b6ad1a38094ec34a72aa9a1fc493324): back/SharpyProxy/SharpyProxy.csproj, back/SharpyProxy/Proxy/CustomProxyConfigProvider.cs, public README.

[Core NuGet](https://www.nuget.org/packages/Yarp.ReverseProxy), [Aspire integration](https://learn.microsoft.com/en-us/dotnet/aspire/proxies/yarp-integration), [ServiceDiscovery package](https://www.nuget.org/packages/Microsoft.Extensions.ServiceDiscovery.Yarp), [Ingress sample](https://github.com/dotnet/yarp/tree/main/samples/KubernetesIngress.Sample), [Duende docs](https://docs.duendesoftware.com/bff/). See inventory and discovery log. No tests installed or executed. 

## Expanded evidence — 2026-12-03

- P01 [YA-RP-UI](https://github.com/advanced-software-solutions/yarp-ui/tree/e5b793798513622f901abdae3b8a70715b42dc53); YA-RP-UI package metadata; E3 attach tests.
- P02 [Aneiang.Yarp](https://github.com/AneiangSoft/Aneiang.Yarp/tree/6ba871a0f0304957d3f178931434f5e9fc6cf16b); Aneiang.Yarp package metadata; E2 Redis limiter.
- P03 [ReverseProxy.Store](https://github.com/fanslead/ReverseProxy.Store/tree/f5abe5b558074a92f16c6e9c11253b449c6a0eac); ReverseProxy.Store;ReverseProxy.Store.EFCore;ReverseProxy.Store.Distributed package metadata; E3 revision provider tests.
- P04 [SharpyProxy](https://github.com/vfrz/SharpyProxy/tree/f843e2dd1b6ad1a38094ec34a72aa9a1fc493324); E2 provider.
- P05 [Aspire YARP](https://github.com/microsoft/aspire/tree/112bef4129c35fcaaffc58be0afa38e975f4bcd0); Aspire.Hosting.Yarp package metadata; E1 orchestration docs; E2 project reference.
- P06 [ServiceDiscovery.Yarp](https://github.com/dotnet/aspire); Microsoft.Extensions.ServiceDiscovery.Yarp package metadata; E1 package documentation.
- P07 [YARP Kubernetes Ingress](https://github.com/dotnet/yarp/tree/6ec4b30efe64088fc6861da0f27e5e69addc8221); E1 upstream sample; E2 tree inventory.
- P08 [Duende BFF Yarp](https://github.com/DuendeSoftware/products); Duende.BFF.Yarp package metadata; E1.
- P09 [Yarp.Telemetry.Consumption](https://github.com/dotnet/yarp/tree/6ec4b30efe64088fc6861da0f27e5e69addc8221); Yarp.Telemetry.Consumption package metadata; E1 package and docs.
- P10 [YarpAdmin](https://github.com/ranjeethmd/YarpAdmin/tree/ca49a8a4e1bfc2b8b46c7d7bd9fd21d578e28798); YarpAdmin package metadata; E2 storage.
- P11 [YARP Gateway UI](https://github.com/ertugrulkaya/yarp-gateway-ui-api/tree/326dda9a302708459970b377be3260ba20c90257); E2 config provider.
- P12 [ByProxy](https://github.com/timconner/ByProxy/tree/861fed5f765f439b68a86b0fff679db717dc1928); E2 configuration confirmation.
- P13 [NetCorePal YARP Extensions](https://github.com/netcorepal/netcorepal-extensions-yarp/tree/6ea3e3f0eed53f65b788360a5fcbb24ba06c0b32); NetCorePal.Yarp.ReverseProxy.Dashboard package metadata; E2 project references.
- P14 [Carp.Gateway](https://github.com/d4ilys/Carp.Gateway/tree/a0b7a78e7c906fe662e6536842a2ed0827116c8f); Carp.Gateway package metadata; E2 project reference; E1 features.
- P15 [Yarp Swagger](https://github.com/andreytreyt/yarp-swagger/tree/8e81244fb290775653f29b1b3f9787111281bb17); Treyt.Yarp.ReverseProxy.Swagger package metadata; E2 project reference; E1 API.
- P16 [Kite Gateway](https://github.com/yupingyong/kite.gateway/tree/9f31083395a26b7216c76823dde6f7e1d93e3127); E1 README; provider path.
- P17 [YarpExtensions](https://github.com/twsouthwick/YarpExtensions); E1 README.

Additional inspected files: P10 YarpAdmin/YarpAdmin.csproj and Services/ConfigurationStore.cs; P11 Proxy.Host/Proxy.Host.csproj and Providers/LiteDbProxyConfigProvider.cs; P12 ByProxy.csproj and Services/ConfigurationService.cs; P13 dashboard project file; P14 Daily.Carp/Daily.Carp.csproj; P15 src/Yarp.ReverseProxy.Swagger/Yarp.ReverseProxy.Swagger.csproj; P03 ReverseProxy.Store/Revisions/RevisionedProxyConfigProvider.cs and tests/ReverseProxy.Store.Tests/Revisions/RevisionedProxyConfigProviderTests.cs; P05 src/Aspire.Hosting.Yarp/Aspire.Hosting.Yarp.csproj. Paths under pinned repositories above. P06 source repository link points to Aspire; package version and direct assets verified via [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.ServiceDiscovery.Yarp/11.0.1). [P03 preview package](https://www.nuget.org/packages/ReverseProxy.Store/3.0.0-preview.1). [P14 package](https://www.nuget.org/packages/Carp.Gateway/1.0.4). [P15 package](https://www.nuget.org/packages/Treyt.Yarp.ReverseProxy.Swagger/4.0.1).

Maintenance query: GET repos/{owner}/{repo}/commits?since=2025-12-01T00:00:00Z&until=2026-11-30T23:59:59Z&per_page=100; default branch, first page only, authors counted from returned records. Issue/PR samples from recent repository records, no response latency computed. No independently executed CI. Activity 2 and 3 files consumed at exact revision [a990b7b](https://github.com/infoconex/yarp-research/tree/a990b7b1430bed1d94256f19433f2d46fe2948d2): forwarding-and-streaming.md and backlog-assessment.md, both in progress. No changes to other activity directories.

## Shortlist follow-up

- [P01 authentication feature](https://github.com/advanced-software-solutions/yarp-ui/blob/e5b793798513622f901abdae3b8a70715b42dc53/YARPASUI.Tests/Features/Authentication.feature)
- [P03 WebApi Program](https://github.com/fanslead/ReverseProxy.Store/blob/f5abe5b558074a92f16c6e9c11253b449c6a0eac/ReverseProxy.WebApi/Program.cs) and [revision service](https://github.com/fanslead/ReverseProxy.Store/blob/f5abe5b558074a92f16c6e9c11253b449c6a0eac/ReverseProxy.WebApi/Application/Configuration/ConfigRevisionService.cs)
- [P10 controller](https://github.com/ranjeethmd/YarpAdmin/blob/ca49a8a4e1bfc2b8b46c7d7bd9fd21d578e28798/YarpAdmin/Controllers/YarpAdminController.cs)
- [P12 Program](https://github.com/timconner/ByProxy/blob/861fed5f765f439b68a86b0fff679db717dc1928/Program.cs)
No test execution, issue submission or independent runtime validation.
