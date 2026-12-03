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

## Expanded candidate comparison

![Coverage](assets/management-interface-coverage.svg)

| ID | Routes | Clusters/destinations | Policies | Dynamic config | Validation/recovery | Health | Metrics/logs | Deployment/revisions | Audit | Auth | Multi-instance | Independent management plane |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| P01 | E3 | E3 | E2 | E2 | E1 | E1 | ? | E1 | ? | E3 | ? | No evidence |
| P02 | E1 | E1 | E1 | E1 | E1 | E1 | E1 | E1 | ? | E2 partial | E1 | ? |
| P03 | E3 | E3 | E1 | E3 | E3 | E1 | E1 | E2 | E2 | E2 | E2 | Shared host in sample |
| P04 | E2 | E2 | ? | E2 | ? | ? | ? | ? | ? | ? | ? | ? |
| P10 | E2 | E2 | E1 | E2 | ? | ? | E1 | ? | ? | E1 optional | ? | ? |
| P11 | E2 | E2 | E1 | E2 | E1 | E1 DB only | E1 | E1 | E1 | E1 | ? | ? |
| P12 | E1 | E1 | E1 | E2 | E2 confirm/revert | ? | ? | E2 | ? | E2 roles | ? | ? |
| P13 | ? | ? | ? | ? | ? | ? | ? | ? | ? | ? | ? | ? |
| P16 | E1 | E1 | ? | E1 | ? | ? | ? | ? | ? | ? | ? | ? |

E1 documented; E2 source inspected; E3 relevant tests inspected; ? unknown, not absent. E3 does not imply pass. P13 and P16 remain shallow leads. P03 provider tests cover invalid startup, change token, duplicate revision and retaining last known good on invalid update. Source shows cold start requires DB read, periodic reconciliation begins after successful subscription. Need test notification loss, database unavailable at cold start, partitions and invalid revisions. Preview 3.0.0-preview.1 published on NuGet Aug 2026; do not conflate with 2.3.0 stable. P10 storage and P11 provider concerns are detailed in catalog. P12 commit-confirm pattern warrants study, but no fleet management or independent plane proven. Basic CRUD is crowded; independent secure multi-instance administration is a hypothesis, not an established market absence.

## Shortlist security and lifecycle source review

- YA-RP-UI: `YARPASUI.Tests/Features/Authentication.feature` defines anonymous UI/API rejection, login CSRF checks, invalid credential rejection, local-only return URLs, logout and no session when authentication not configured. E3 inspected scenarios, not execution. This does not establish all mutation endpoints are CSRF-protected or enterprise identity/RBAC support.
- ReverseProxy.Store: `ReverseProxy.WebApi/Program.cs` configures ASP.NET Identity roles, CanView/CanEdit/CanPublish/CanAdminister policies, secure cookies outside development, global MVC antiforgery and publish rate limiting. The same host maps controllers and reverse proxy. `Application/Configuration/ConfigRevisionService.cs` RollbackAsync uses serializable transaction, checks expected active revision, validates old document, creates a new increasing revision, records operation/outbox/audit and updates active state atomically in the transaction. E2 source; no proof every controller enforces every intended policy, or that data-plane restart survives DB loss. Distinguish durable commit from eventual per-instance activation.
- ByProxy: `Program.cs` RunApp maps administration by local listener port and includes role authorization and cookie sessions; default initial Admin:ListenAny is true. Proxy and admin branches share process; not an independent plane. Soft restart startup failure can revert unconfirmed config. Confirm/rollback is valuable but does not prove zero downtime.
- YarpAdmin: `YarpAdmin/Controllers/YarpAdminController.cs` exposes route/cluster CRUD, apply and import. Controller itself has no Authorize attribute; host or global filters may enforce authorization. No vulnerability claim; authentication must be demonstrated in intended integration before use. Multi-operation import and persistence atomicity require verification.

Shortlist remains P01/P03/P10/P12, with P02 policy comparison. P03 is strongest inspected revision/authorization pattern, P01/P10 strongest embedded-editor candidates, P12 useful commit-confirm and certificate workflow. None demonstrated an independently deployable, highly available fleet management plane in inspected configuration.
