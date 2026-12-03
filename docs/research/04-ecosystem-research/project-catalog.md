# Project catalog — 2026-12-03

Source revision does not establish exact equivalence to a release artifact. E1 documentation/package, E2 source, E3 inspected tests (not executed). The evidence ledger records paths. No reviewed project has independent production validation in this activity.

| ID | Project / source | Scope | Version | Evidence | Disposition |
| --- | --- | --- | --- | --- | --- |
| P01 | [YA-RP-UI](https://github.com/advanced-software-solutions/yarp-ui/tree/e5b793798513622f901abdae3b8a70715b42dc53) | embedded management | 0.4.1 | E3 attach tests | assess extension |
| P02 | [Aneiang.Yarp](https://github.com/AneiangSoft/Aneiang.Yarp/tree/6ba871a0f0304957d3f178931434f5e9fc6cf16b) | gateway and plugins | 2.3.0.30 observed | E2 Redis limiter | learn or extend |
| P03 | [ReverseProxy.Store](https://github.com/fanslead/ReverseProxy.Store/tree/f5abe5b558074a92f16c6e9c11253b449c6a0eac) | control plane | 3.0.0-preview.1; stable 2.3.0 | E3 revision provider tests | assess preview |
| P04 | [SharpyProxy](https://github.com/vfrz/SharpyProxy/tree/f843e2dd1b6ad1a38094ec34a72aa9a1fc493324) | management application | WIP | E2 provider | learn only |
| P05 | [Aspire YARP](https://github.com/microsoft/aspire/tree/112bef4129c35fcaaffc58be0afa38e975f4bcd0) | orchestration | 17.0.0 observed | E1 orchestration docs; E2 project reference | reuse integration subject to image pinning |
| P06 | [ServiceDiscovery.Yarp](https://github.com/dotnet/aspire) | service discovery | 11.0.1 | E1 package documentation | reuse with configuration |
| P07 | [YARP Kubernetes Ingress](https://github.com/dotnet/yarp/tree/6ec4b30efe64088fc6861da0f27e5e69addc8221) | ingress | upstream main sample | E1 upstream sample; E2 tree inventory | learn and assess deployment |
| P08 | [Duende BFF Yarp](https://github.com/DuendeSoftware/products) | BFF security | 4.3.1 metadata; 4.3.3 discovery lead | E1 | assess commercial licensing |
| P09 | [Yarp.Telemetry.Consumption](https://github.com/dotnet/yarp/tree/6ec4b30efe64088fc6861da0f27e5e69addc8221) | telemetry | 2.3.0 | E1 package and docs | reuse with configuration |
| P10 | [YarpAdmin](https://github.com/ranjeethmd/YarpAdmin/tree/ca49a8a4e1bfc2b8b46c7d7bd9fd21d578e28798) | embedded management | source 1.0.0; release 1.0.2 | E2 storage | assess extension |
| P11 | [YARP Gateway UI](https://github.com/ertugrulkaya/yarp-gateway-ui-api/tree/326dda9a302708459970b377be3260ba20c90257) | management application | source snapshot | E2 config provider | learn; no copying pending license |
| P12 | [ByProxy](https://github.com/timconner/ByProxy/tree/861fed5f765f439b68a86b0fff679db717dc1928) | management application | 1.25.2 | E2 configuration confirmation | assess patterns and extension |
| P13 | [NetCorePal YARP Extensions](https://github.com/netcorepal/netcorepal-extensions-yarp/tree/6ea3e3f0eed53f65b788360a5fcbb24ba06c0b32) | dashboard and Kubernetes | source snapshot | E2 project references | learn only |
| P14 | [Carp.Gateway](https://github.com/d4ilys/Carp.Gateway/tree/a0b7a78e7c906fe662e6536842a2ed0827116c8f) | gateway and discovery | 1.0.4 | E2 project reference; E1 features | learn; conditional discovery reuse |
| P15 | [Yarp Swagger](https://github.com/andreytreyt/yarp-swagger/tree/8e81244fb290775653f29b1b3f9787111281bb17) | OpenAPI aggregation | 4.0.1 | E2 project reference; E1 API | assess extension |
| P16 | [Kite Gateway](https://github.com/yupingyong/kite.gateway/tree/9f31083395a26b7216c76823dde6f7e1d93e3127) | gateway lead | source snapshot | E1 README; provider path | learn only pending verification |
| P17 | [YarpExtensions](https://github.com/twsouthwick/YarpExtensions) | migration lead | source snapshot | E1 README | learn; assess duplicate side effects |

## Additional source findings

- P10: `YarpAdmin/Services/ConfigurationStore.cs` uses concurrent dictionaries and optional file persistence; constructor starts LoadAsync without awaiting; change notification precedes awaited save. Inspect initialization, atomicity and auth defaults before reuse. README describes React UI and REST API; tests exist, not run.
- P11: `Proxy.Host/Providers/LiteDbProxyConfigProvider.cs` has route/cluster mapping caches and change tokens; inspect cache invalidation and concurrent reloads. README documents JWT, audit, backup and database health; these are not destination health evidence. No verified license: do not copy.
- P12: `Services/ConfigurationService.cs` has confirmation timeout and reversion; startup reopens pending confirmation. Roles seeded in source. README describes ACME and custom C# DNS scripts; elevated script execution is a security boundary. Separate listener port is not process isolation.
- P13 dashboard is Razor with YARP 1.1.1; other extensions for discovery and ingress certificates are leads. Old target assets and no recent changes make direct adoption inappropriate without modernization.
- P14 core references 2.3.0 across net6–10. README claims Consul/Kubernetes discovery and retries; implementation semantics, retries and CI execution not established.
- P15 core references YARP 2.3.0 and .NET 10; README AddSwagger integrates aggregation. Treat downstream OpenAPI documents as untrusted input; evaluate endpoint security and transitive dependencies.
- P16 README describes ABP/Blazor; provider path found but behavior and YARP version not verified. P17 README describes CheckedForwarder using IHttpForwarder to compare requests; duplicating non-idempotent requests can cause side effects. Both are lower-priority leads.

## Final follow-up — additional six projects

| ID | Project / pinned source | Scope and findings | Disposition |
| --- | --- | --- | --- |
| P18 | [FastGateway](https://github.com/239573049/FastGateway/tree/85c589b8456098a5c761cd2833fdc0038ede09af) | gateway management and clustering; E3 cluster protocol serialization test; E2 worker apply | shortlist; study clustered management |
| P19 | [Lycoris Yarp Nacos](https://github.com/lycoris-xmin/Yarp.Nacos.Extensions/tree/d17c86624d5ff6e96dddf7b4be21a498107f271a) | service discovery/config provider; E2 provider | conditional Nacos reuse; validate lifecycle |
| P20 | [AspNetCore.SpaYarp](https://github.com/berhir/AspNetCore.SpaYarp/tree/bf4351a4da6caf08b90d345a6950b44b61ea7054) | SPA development proxy; E2 project reference; E1 scope | exclude from enterprise shortlist; learn |
| P21 | [k8s-waitroom](https://github.com/travisnielsen/k8s-waitroom/tree/29ef02783a22f03d451183d52debc9c323ddc84a) | session admission proof of concept; E2 session middleware | learn only; not concurrency limiter |
| P22 | [OpaDotNet.Extensions](https://github.com/me-viper/OpaDotNet.Extensions/tree/8d990382ef147545ac47d8e0966fbbc5c3ca37a9) | policy integration example; E2 YARP sample project; E1 package | learn external policy evaluation; validate |
| P23 | [Extensions.Yarp.Grpc](https://github.com/HighTech-Innovators/extensions.yarp.grpc/tree/27fa796fd42c257f7a16dcdd192cbf2ae0bce19f) | gRPC reflection aggregation; E2 project references; E1 features | learn; license gate |

- P18: FastGateway main .NET 11 / YARP 2.3.0; native AOT defaults in project, not independently validated. Worker receives and applies snapshots then ACKs version; ClusterConfigApplier persists config, writes certificate files, reconciles runtimes and restarts affected servers when listener/rate rules change. No atomic fleet rollout, zero downtime or high-availability master established. Protocol test round-trips policy and secret material; not a failover test. Local fixed-window limiter uses zero queue, method/path/IP matching; not distributed quota. Review secret distribution, trusted peer transport, monotonicity, restart impact, master failure and actual release separately.
- P19: provider subscribes to change token and synchronously awaits store under lock; first fetch error throws, subsequent fetch errors retain prior config; null result throws. Need registry outages, stale endpoints, reload ordering, cancellation. Package is Nacos-specific, not generic coordination.
- P20: development proxy scope, old YARP and .NET targets; not management.
- P21: cookie/session admission PoC; existing session bypasses new-session check, not a hard request-concurrency limit. No enterprise adoption.
- P22: older sample references YARP and general OPA middleware; current NuGet package has no direct YARP dependency. Use as an external policy integration pattern, not proven current YARP extension.
- P23: reflection aggregation and allowed-service filtering are documented, not full implementation reviewed. README CPAL-1.0 requires license-specific review; metadata NOASSERTION is not absence of license.
- P16: InDatabaseStoreConfigProvider subscribes to reload notifications, reads DB and replaces change token; catches fetch error and returns even before first snapshot. No license or exact YARP version established.
- P17: project references YARP 2.0.0 and DiffPlex 1.7.1 on net7.0; readme describes comparative forwarding; no license established.

Catalog total: 23 project/integration records, not 23 production-ready products. P05–P09 represent distinct ecosystem integrations, including official components from shared repos. Additional discovery leads are recorded separately.
