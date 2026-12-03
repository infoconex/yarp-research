# Runtime configuration and operational contracts

![Lifecycle and failure](assets/configuration-lifecycle.svg)

## Native lifecycle
IProxyConfigProvider.GetConfig returns routes, clusters, token and revision; immutable nested collections required. InMemoryConfigProvider atomically exchanges snapshot then signals old token (E02/E03), not a durable ordered command queue. Concurrent writers can coalesce intermediate versions; multiple providers supply a vector, not a global snapshot. ConfigurationConfigProvider adapts IConfiguration (P1/D1). IProxyConfigFilter transforms before registered IConfigValidator checks; manager coordinates aggregate duplicate IDs, cluster references and resolution. Missing cluster may deliberately match and return 503 (E01/E06). Add policy validation for protected routes, egress addresses, transforms and referential integrity, using equivalent host registration. Validity is not connectivity or health.

InitialLoadAsync throws on failure; initial active health runs in background after application. ReloadConfigAsync loads changed providers concurrently, stores new LatestConfig before application; failed provider retains prior snapshot and LoadingFailed emitted. Another provider can still apply. Loaded event represents assembled list; Applied can occur even with sourcesChanged false. Central token avoids overlapping source callbacks; subscriptions renewed after processing; five-minute polling for failed loads or inactive change callbacks, not a recovery SLA (load still checks HasChanged). Callback exceptions outside apply try may interrupt re-registration; Applied callback exceptions can report apply failure after mutation. Use bounded nonthrowing listeners, asynchronous export and heartbeat, test exact behavior.

ApplyConfigAsync aggregates validation errors before mutation. Then sequential UpdateRuntimeClusters (destination state mutation, handler factory, cluster model/listeners), UpdateRuntimeRoutes (transform and endpoint invalidation), CreateEndpoints (when initialized/changed). A later failure may leave earlier runtime changes; no general rollback. Invalid loaded candidate may remain LatestConfig; previous provider snapshot is not necessarily last successfully applied. Separate loading failure, validation rejection and apply-time failure. E01.

## Proposed interface contracts (not implementation)
| State | Required identity / proof |
|---|---|
| Desired | Durable publisher epoch + monotonic generation + canonical nonsecret digest; CAS, audit; rollback new generation referencing old content |
| Distributed | Intended instance set, authenticated delivery receipt; no activation assumption |
| Loaded | Instance ID + boot ID, provider revision vector, resolver generation, timestamp, errors |
| Validated | Candidate digest, host policy/compatibility identity; validation not activation |
| Applied-reported | Attempt ID, callback outcome; not effective runtime guarantee |
| Observed effective | Endpoint/cluster/policy fingerprints and targeted canary, match/mismatch/partial/unknown; lookup nontransactional |
| Healthy/eligible | Per-instance timestamped health, readiness, intent, freshness and capacity independently |
| Drained | Instance set and generation, admission barrier, outstanding ledger, deadline/forced/unknown |

Receipts carry schema, instance/boot, publisher epoch/generation, digest, source vector, resolver fingerprint, attempt, time, outcome and redacted reason. Reject stale writer epochs, idempotently handle duplicates, never infer distributed consensus from timestamps. Management outage should not block normal data path. Missing/expired telemetry is unknown, never green. Persist last verified desired and last observed effective separately; avoid leaking secrets in digest/export.

## Size-only reload and revision correlation
E05 stable Equals/GetHashCode omit MaxRequestBodySize, E19 main includes. RouteModel.HasConfigChanged (P1) may skip rebuild on size-only change. Hypothesis: Applied callback with old effective limit. Validate lowering, raising and unchanged size and cold boot. Consider controlled replacement/restart or validated change forcing rebuild; neither proven here. Early custom body middleware precedes limits (P1; handoff 6A).
E01/E20 ResolvedProxyConfig wraps Routes/Clusters/ChangeToken but no explicit RevisionId. E02 default uses weak table GUID per object. If a provider supplies A and nonempty destinations are resolved, listener sees wrapper identity rather than A (source inference). Discovery-only refresh can change wrapper and effective endpoints while desired config is unchanged. Track provider correlation separately; do not assume callback GUID matches durable revision. No proof of defect; check upstream overlap before proposing change.

## In-flight state and recovery
E06 captures route, cluster model and candidate lists; E07 reads live DestinationState.Model at selection. Old request may retain old route/client/list but see new address; removed objects survive if referenced. No fully immutable request graph; removing destination not proof of drain. Runtime lookup can change during enumeration (P1).

Last-known-good policy candidate: retain durable verified config, bound stale age and authorization; cold start with no trusted revision fails readiness. Security revocation/withdrawal overrides LKG. On partial or unknown application, quarantine instance, inspect effective state, reapply verified content under new generation or replace process, confirm actual policies and probes before rejoining. Rollback does not reverse forwarded work. In-place reload minimizes deployment disruption but race exposure; immutable replacement improves generation boundaries at capacity/drain cost. Neither adopted.
