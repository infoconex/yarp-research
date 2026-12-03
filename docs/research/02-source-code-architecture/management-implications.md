# Management and operational implications

![Management boundaries](assets/management-boundaries.svg)

Activity 5 input only. No management application, control plane, technology stack or deployment design selected.

| Capability | Existing YARP seam | What management would still need to own |
| --- | --- | --- |
| Routes, clusters, destinations, metadata | IProxyConfigProvider; immutable snapshots; built-in/configured providers | Desired state persistence, revision control, change approval, RBAC, audit |
| Validation | IConfigValidator; config filters; manager verifies aggregate input | Validate with equivalent runtime DI/policies; duplicate/cross-object checks; safe URL/network allowlists; distinguish syntax, semantic and live readiness |
| Dynamic updates | IChangeToken; IConfigChangeListener loaded/applied/failure | Per-instance applied revision, failures, retries, rollout/rollback controls |
| Runtime inventory | IProxyStateLookup, route/cluster models | Read-only DTOs, redact secrets, version/timestamp and explain non-atomic enumeration |
| Health | DestinationState.Health / active/passive; available list | Distinguish active, passive, Unknown, available/panic and operator intent; health is per instance |
| Traffic policies | Configured affinity/balancing/authorization/rate/timeout and custom host middleware | Policy registry, compatibility validation, capacity and overload semantics |
| Disable/drain | Config removes destinations or modifies routing; feature filters | Explicit new-admission stop, track in-flight work, deadline/abort policy, per-instance confirmation; removal is not a drain guarantee |
| HTTP clients | Per-cluster config / factory | TLS trust, client lifecycle, rotation and pool pressure; metadata-only callback change caveat |
| Observability | Logging, activity and event sources, error feature, optional telemetry package | Collection, aggregation, correlation, retention, cardinality, dashboards and alerting |
| Operational changes | Provider interface / local config lifecycle | Secure authenticated control path separate from public data path; rollout, recovery and failover semantics |

No built-in distributed management, persistence, UI or global control-plane contract was established by the inspected core. Activity 4 must assess existing solutions before Activity 5 recommends development. Do not expose live mutable runtime objects or internal fields through management endpoints. Config is security-sensitive: destinations and transforms can steer traffic or leak credentials; least privilege, audit, secret references, outbound allowlists and integrity controls needed. Config events do not replace transactional rollout receipts or prove health of backend.

Specific operational findings to investigate: 2.3 size-only reload equality omission; provider revision vs active revision; partial application failure; stale destination references and draining; strict health vs panic; connection reuse and metadata changes. Source: [src/ReverseProxy/Configuration/IProxyConfigProvider.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IProxyConfigProvider.cs); [src/ReverseProxy/Configuration/IConfigChangeListener.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IConfigChangeListener.cs); [src/ReverseProxy/Configuration/IConfigValidator.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IConfigValidator.cs); [src/ReverseProxy/Management/IProxyStateLookup.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Management/IProxyStateLookup.cs); [src/ReverseProxy/Management/ProxyConfigManager.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Management/ProxyConfigManager.cs); [src/ReverseProxy/Model/ClusterState.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Model/ClusterState.cs); [src/ReverseProxy/Model/DestinationState.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Model/DestinationState.cs); [diagnostics guide](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/diagnosing-yarp-issues).
