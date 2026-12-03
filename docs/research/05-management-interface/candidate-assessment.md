# Comparative candidate assessment

Evidence IDs refer to [pinned source index](evidence.md); [capability matrix](data/candidate-comparison.csv) preserves bounded capability-level claims, not product-wide assurance.

## UI — YA-RP-UI

Embedded/standalone editor; AttachModeConfiguration.feature asserts file editing, read-only custom provider items, backup restore and rejection of deleting a referenced cluster. ProxyConfigService.ApplyAsync validates before local lock, writes back attached files or calls provider.Update then Persist. ValidateAsync checks duplicates, fixed-provider collisions and references. Local lock not CAS for concurrent operators or external file writers; update before persistence creates divergence hypothesis. WaitForReloadAsync not proof of atomic runtime application. Authentication.feature asserts anonymous API 401, login antiforgery, local return URLs and no configured credentials handling; not complete mutation protection. Package docs describe SQLite request logs, percentiles, IP blocking and retention; not durable change audit or fleet metrics. Strong local UX extension candidate; custom-provider items locked, remote adapter unproved. Apache community code; commercial premium separate.

## ST — ReverseProxy.Store stable

InStoreConfigProvider.GetConfig subscribes to change token and calls UpdateConfig under lock. First failed store load throws; later fetch failures retain previous config. Mutable storage, not preview revision semantics. Stable net9/YARP 2.3.0; WebApi maps proxy and API together. UseAuthorization alone does not prove endpoint authorization. Consider storage adapter only; do not attribute preview draft, immutable history, transactional rollback, RBAC or audit.

## RP — ReverseProxy.Store preview

RevisionedProxyConfigProvider.ReloadAsync serializes reload; verifies revision, rejects older revision, detects same-number different hash, materializes full document, atomically swaps provider state and signals prior token. Applied means provider state, not YARP activation. Tests assert invalid startup throws, new revision changes token, duplicate ignored and invalid revision retains previous provider state. ConfigRevisionService.RollbackAsync validates target document and expected active ID, creates increasing revision, operation, outbox and audit and updates active pointer inside serializable transaction; finalization follows commit. RevisionsController CanView/CanPublish explicit. A4 Program role/cookie/antiforgery/publish limit review; no complete endpoint coverage. Redis reconciliation begins only after successful subscription (A4); cold boot authoritative store dependency, missed event/DB outage untested. Same WebApi host maps proxy and control endpoints; separate SPA not plane separation. PostgreSQL/Redis dependencies, preview maturity and source/release gap. Strongest durable revision pattern, not selected.

## BY — ByProxy

ConfigurationService candidate revisions, commit-confirm, confirm timeout and reversion; pending confirmation recovered on startup. Program admin port and role/cookie/antiforgery; ListenAny default true. Same process, no independent failure domain. A4 source notes soft restart/revert and custom C# DNS scripts; evaluate interruption and elevated code boundary. No fleet activation proof. Useful commit-confirm UX pattern; not a selected deployment.

## YA — YarpAdmin

IYarpConfigurationStore, local CRUD tests; constructor starts LoadAsync without awaiting; mutation event emitted before awaited persistence. Concurrent dictionaries not atomic whole-document update. MapYarpAdmin maps controllers and UI endpoints with no explicit RequireAuthorization in inspected mapping, RequireAuthentication default false, AllowConfigurationChanges true. Host fallback may protect, not a confirmed vulnerability. HTML includes remote React major-version and unversioned Babel scripts; privileged browser supply-chain risk. Store tests assert basic CRUD not auth/atomic apply. No fleet readiness, rollback or durable audit established. Lightweight editor comparator; security/lifecycle gaps weigh against fleet foundation.

## FG — FastGateway

ClusterNodeAgentService.HandleConfigAsync applies payload then records SyncedVersion and ACKs. ClusterConfigApplier.ApplyAsync writes certificates, replaces persisted config, refreshes caches and reconciles server/stream runtimes sequentially. WriteCertFiles catches and logs errors; ACK does not guarantee all cert writes. Listener/rate changes can close/restart gateways, while route/upstream updates reload. ClusterProtocolTests round-trips policy and synthetic secret settings, not recovery. JWT management advertised; peer identity, replay, rotation, master HA, drain not proven. A4 local fixed-window limiter zero queue, not global quota. Main net11 differs from published v2.15.0. Learn receipt pattern; full L4/tunnel/cert gateway imposes larger scope.

## AN — Aneiang.Yarp

Gateway dashboard, policies, discovery, health/metrics/history/rollback advertised. AneiangProxyConfigProvider swaps config and signals token; actual fleet activation not proven. GatewayControlPlaneSecurityValidator.StartAsync only rejects unauthenticated production registration when registration and RequireAuthInProduction enabled. DashboardAuthFilter scopes dashboard namespace, skips login/logout, authorizes or redirects/401; configured modes, role granularity and CSRF coverage unverified. ConfigChangeAuditLog.Record queues bounded 200 entries, persists asynchronously via Task.Run, redacts fields and logs persistence failures; not durable transactional audit. A4 Redis limiter request-time shared counter keyed route/IP, fails open on missing dependency/malformed response; not globally coordinated local budget; distributed cache issue #7. Consider individual plugin reuse only.

## SA — Sail (additional candidate)

README advertises separate management UI/API and proxy, MongoDB change streams, gRPC, policies. Compose and separate Sail/Program.cs and Sail.Proxy/Program.cs substantiate distinct deployable hosts. ProxyConfigProvider combines independent route/cluster watches using 100ms throttle and empty initial dictionaries; GetConfig returns empty snapshot if none; replaces snapshot then signals token. Whole-revision validation, durable local cache, cold readiness and reconnect correctness unknown. Management Program maps HTTP/gRPC APIs without visible auth middleware there; endpoint/production policy not audited, no vulnerability claim. Compose publishes DB port with sample credentials; not hardened example. Proxy maps runtime endpoint and custom middleware; proxy traffic authentication not administration authentication. RouteApiTests file empty; other policy tests exist by tree only. MIT metadata, net9; exact YARP version and artifact mapping unresolved. Separate hosts make valuable comparator, but security, revision and maintenance gates remain.

## Other solutions

A4 SharpyProxy WIP (net7/YARP2.0), YARP Gateway UI license unresolved, NetCorePal older YARP dashboard, Kite shallow lead: learn only; no copying unverified license. GitOps with versioned configuration, controlled CI validation, deployment controller and existing metrics/identity is viable no-custom-UI baseline; Git commit desired state, not runtime activation. Kubernetes reconciliation and Envoy/Kong patterns inherited from A4, not drop-in YARP UIs. No universal market absence or proven demand.