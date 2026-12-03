# Proposed requirements and gaps

Must = prerequisite for secure fleet management claim, Should = valuable increment, Later = defer. Local-only editor does not need all fleet capabilities but still needs security. No approved stack/architecture or experiment criteria. Full [requirements dataset](data/requirements.csv).

| ID | Priority | Requirement | Current gap |
|---|---|---|---|
| R01 | Must | Routes/clusters/destinations import/export/diff; preserve unknown extensions | CRUD common; lossless roundtrip unknown |
| R02 | Must | Runtime-equivalent validation and policy registry; per-version compatibility | UI and RP partial; runtime DI/security unverified |
| R03 | Must | Immutable revisions, CAS, atomic audit/outbox | RP preview; stable different |
| R04 | Must | Actual per-node effective revision/hash/boot ID and distinct readiness | Provider result/worker ACK insufficient |
| R05 | Must | Canary/batches, pause, validated forward-only rollback | RP rollback/BY confirmation partial |
| R06 | Must | Warm independence; verified local cache or cold unready; stale rules | ST/RP store dependency; SA empty startup |
| R07 | Must | Default-deny admin; scoped viewer/editor/publisher/admin/workload identity | Role controls partial; YA/SA coverage unresolved |
| R08 | Must | CSRF/token audience/session/CORS/browser asset safeguards | UI login only; RP/BY partial; YA CDN |
| R09 | Must | Destination/transform/egress restrictions, secret references, no arbitrary scripts | FG secret payload; BY scripts; no comprehensive policy |
| R10 | Must | Durable redacted change audit, export and retention | RP transaction; AN async audit |
| R11 | Must | Read-only node health: active/passive/eligible/unknown/panic with age | Fleet health unproven |
| R12 | Should | Explicit admission stop/drain/in-flight deadline | Removal not drain; no end-to-end proof |
| R13 | Should | Bounded metrics/diagnostics/errors/correlation; external telemetry | UI logs and AN metrics docs; fleet aggregation gap |
| R14 | Must | Separate admin/public traffic network/process/resources where feasible | SA separate hosts; other shared/embedded |
| R15 | Must | Versioned management contract, capability negotiation and supported runtime | Stable/main and candidate targets differ |
| R16 | Should | Declarative GitOps adapter/single writer/drift detection | No-build comparator; conflicting writers |
| R17 | Should | Scoped policy registry; local versus global admission semantics | AN Redis fail-open; FG local |
| R18 | Later | Certificate/discovery/deployment integrations | BY/FG certificate workflows; scope expansion |

## Minimum valuable scope hypothesis

Read-only inventory and desired-versus-effective node state; routes/clusters/destinations and policy capability view; whole-document draft/validate/diff/publish/rollback with roles and durable audit; node receipt and last-known-good reconciliation. Evaluate one existing host first, not an approved delivery sequence; add fleet staging only when verified. Integrate existing telemetry instead of replacing monitoring. Avoid new identity system, full gateway, global policy engine, secret store, certificate automation, L4 tunnels, WAF, billing, deployment platform. A read-only UI or GitOps adapter alone may be enough. No confirmed demand or reuse effort estimate.