# Management interface landscape — increment 1

## Four source-confirmed candidates

| Project | Observed scope | Evidence / disposition |
| --- | --- | --- |
| [YA-RP-UI](https://github.com/advanced-software-solutions/yarp-ui/tree/e5b793798513622f901abdae3b8a70715b42dc53) | Embedded or standalone UI; route/cluster edits, config files, logs, IP blocking | E2/E3 for attach configuration; evaluate extension |
| [Aneiang.Yarp](https://github.com/AneiangSoft/Aneiang.Yarp/tree/6ba871a0f0304957d3f178931434f5e9fc6cf16b) | Gateway with dashboard/plugins, policy and discovery | E2 for package and Redis limiter; learn/assess reuse |
| [ReverseProxy.Store](https://github.com/fanslead/ReverseProxy.Store/tree/f5abe5b558074a92f16c6e9c11253b449c6a0eac) | 3.0 preview revision-based management plane | E2 Redis subscription and dependency; evaluate preview separately |
| [SharpyProxy](https://github.com/vfrz/SharpyProxy/tree/f843e2dd1b6ad1a38094ec34a72aa9a1fc493324) | Early Nuxt/EFCore-based UI | E2 basic config provider; learn, not adopt |

YA-RP-UI 0.4.1 targets net10.0 and pins YARP 2.3.0 plus Microsoft.Data.Sqlite 10.0.11. Apache-2.0 community code; commercial premium edition separate. ProxyConfigService holds IConfigValidator, InMemoryConfigProvider and IProxyStateLookup. Attach-mode feature scenarios explicitly test file edits, read-only database-backed items, backup/restore and rejection of deleting a referenced cluster. Endpoint extension maps Razor pages with dedicated auth policy; API authorization still merits full review. Documented local cookie credentials, SQLite logs, mutable file persistence; do not infer fleet management, RBAC or deployment separation. Source and feature inspected, tests not independently run.

Aneiang core net8/9 with YARP 2.3.0; MIT. Documentation describes dashboard, policy, auth, config history, health, metrics and rollback. Source confirms RedisRateLimitMiddleware resolves the route ID and client IP, awaits shared store then returns 429 on rejection. RedisLuaRateLimitStore supports fixed/sliding windows and token bucket; missing dependency/server and malformed results fail open. Not distributed concurrency or local budget enforcement. GatewayControlPlaneSecurityValidator checks production registration authentication when configured to require it; not proof of universal admin protection. Audit and validation source files exist; detailed behavior not yet verified. Open issue #7 asks for local cache updates in distributed deployments, directly relevant to fleet readiness.

ReverseProxy.Store 3.0 preview.1 main targets .NET 10, YARP 2.3.0, PostgreSQL/EFCore and Redis. Documentation describes immutable revisions, drafts, validation, ETag optimistic concurrency, transaction/outbox, forward-only rollback, auth and audit. RedisProxyConfigSubscriber.ExecuteAsync subscribes and starts periodic reconciliation after a successful subscription; it reloads authoritative config on notification, checks revision/hash, catches RedisException on subscription and retries. Do not infer periodic reconciliation during initial failed subscription or guaranteed convergence under partitions. Runtime and control API share WebApi host per README; dashboard is separate SPA host, not proof of data-plane independence. 2.3.0 release (2025-04-25) predates redesign; compare its source separately. Test project exists; no execution.

SharpyProxy README explicitly early WIP. CustomProxyConfigProvider reads enabled clusters/destinations/routes from EFCore and uses change token cancellation for refresh. The inspected route mapping only assigns hosts/path/cluster, cluster mapping only destination addresses; advertised authorization, health, audit etc. not established. Project net7.0, YARP 2.0.0, PostgreSQL/EFCore 7; open issues for auth, audit, tests and Docker. Learn only.

No production adoption verified for these four. Further per-capability assessment and dependencies pending.
