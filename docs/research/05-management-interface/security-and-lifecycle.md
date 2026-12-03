# Security and configuration lifecycle

![Failure flow](assets/failure-flow.svg)

## Proposed lifecycle, not selected architecture

1. Inspect desired config and actual runtime separately. Draft whole config with base revision, stable IDs, schema version, canonical hash and extension metadata.
2. Validate syntax, duplicates/references, precedence/overlaps, runtime-equivalent DI policy registry and target version, destination/transform restrictions. Validate again on node; distinguish syntax, semantics and readiness. A2 stable size-only equality omission requires effective field verification.
3. Authorized publisher compare-and-swap base revision, commit immutable revision + audit + outbox; conflict returns latest version/diff. No raw credential bytes in snapshot. Store preview rollback offers source pattern, not fleet atomicity.
4. Authenticated delivery via push or pull (undecided); monotonic generation, content hash and integrity/authenticity, scoped environment and node, idempotent retries and reconciliation. Hash alone not authentication. Persist allowed last actually applied snapshot locally.
5. Distinguish desired, received, validated, provider-loaded, runtime-applied, readiness-verified, failed, stale/unreachable. A change token, provider Applied, worker ACK or DB active pointer alone is not proof of activation. Correlate node identity, boot ID, revision/hash, timestamps and stage; IConfigChangeListener and IProxyStateLookup read-only DTOs plus effective route/policy values and future approved readiness probes. Report mixed/unknown rather than infer atomic fleet activation.
6. Canary and bounded batches; explicit pause on errors/mixed revisions; rollback republishes historical content as newer revision after validating current policy/secret availability. Retain failed revision and receipts. Define allowed version skew and retry budget.
7. Drain is explicit stop-new-admission, local in-flight count and deadline/abort policy, then removal. Removal or HealthyOrPanic not strict drain. Long requests may outlive revision; preserve intended behavior. Distinguish operator intent, active/passive/unknown, eligible and panic.

## Threat model

| Boundary | Threat | Proposed safeguard |
|---|---|---|
| Browser/API | stolen session, CSRF, malicious scripts | External identity/SSO, MFA via IdP, short secure HttpOnly sessions, CSRF on mutations, strict CORS/origin or scoped bearer audience; pinned/integrity-controlled assets; negative endpoint tests |
| User authority | editor publishes elsewhere | default deny; viewer/editor/publisher/admin; environment/resource scope, separately scoped node identity, time-bounded break-glass audit |
| Configuration | SSRF, exfiltration, route shadowing | allowed schemes/ports/hosts/resolved addresses; explicit private target approvals, block metadata/link-local/unapproved loopback; DNS/redirect/IPv6 recheck and egress enforcement; allowed transform/policy IDs; no arbitrary execution |
| Secrets | leaked credentials in snapshots, diagnostics | secret references, scoped retrieval, rotation/revocation, TLS verification default, encrypt sensitive cache, redact headers/query/body, no raw live objects or keys |
| Node transport | impersonation/replay/stale updates | mTLS or workload identity, scoped authorization, signed/integrity-protected envelope, monotonic generation/boot ID, stale expiry |
| Store/audit | lost change evidence or tampering | transactional audit/outbox; append-only export, retention, protected backups; actor/action/time/reason/diff/result/correlation |
| Public data path | admin exposure or overload | separate network/listener/identity and ideally process/resource boundary; deny catch-all public route access; bounded admin queues and diagnostics; no per-request management dependency |
| Telemetry | leakage or cardinality overload | bounded metrics labels, sampling, redaction, retention, age/unknown display; external collector |

No candidate proven compliant: UI login tests not full CSRF; RP roles and rollback strongest inspected bounded control; BY listener not isolation; YA mapping/defaults and CDN; FG secret payload/partial certificate errors; AN limited guard/async audit; SA separate host but unverified admin auth. Source concerns, not exploited defects.

## Failure model

Warm outage: traffic may continue last validated actually active revision while local dependencies and credentials valid; define bounded stale policy by risk class (revocation versus ordinary change), display age. Cold boot: verified local snapshot within permitted age/environment or stay unready, never silently serve empty/unknown config. ST/RP cold store dependency and SA empty initial snapshot specifically motivate separate cases. DB, Redis, master, identity, telemetry and DNS failures have distinct impact; publishing should stop safely without disabling warm traffic unnecessarily. Mixed activation: pause and report actual state, controlled rollback/forward decision; no global atomic promise. Recovery authenticate, reconcile latest allowed generation, prevent stale overwrite/reconnect stampede, verify readiness before traffic. Geo partition authority/fencing deferred to 7B. No failure injection or runtime demonstration.