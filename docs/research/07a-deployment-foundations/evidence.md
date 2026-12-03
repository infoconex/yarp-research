# Evidence index

Snapshot 2026-12-03. Official documentation and upstream release/source records prioritized; E37–E38 are inherited pinned A2/A4 evidence, other entries retrieved or surfaced in official-source searches. Live docs can change; not exhaustive full-page or link audit. Claims of application compatibility are intentionally unresolved. No execution evidence.

| ID | Source | Scope |
|---|---|---|
| E01 | [.NET lifecycle](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) | Supported runtimes and dates; patch inconsistency with download page |
| E02 | [YARP release list](https://github.com/dotnet/yarp/releases) | Latest public GA 2.3.0; standalone image release mention |
| E03 | [Stable target frameworks](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/TFMs.props) | net6/7/8 assets |
| E04 | [Main target frameworks](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/TFMs.props) | net10 target |
| E05 | [Stable host project](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/Application/Yarp.Application.csproj) | Separate package references and RIDs |
| E06 | [ASP.NET images](https://github.com/dotnet/dotnet-docker/blob/main/README.aspnet.md) | Documented image variants; live tags |
| E07 | [Default Linux tags](https://learn.microsoft.com/en-us/dotnet/core/compatibility/containers/10.0/default-images-use-ubuntu) | Ubuntu default .NET 10 |
| E08 | [Windows version compatibility](https://learn.microsoft.com/en-us/virtualization/windowscontainers/deploy-containers/version-compatibility) | Kernel/image matrix |
| E09 | [Windows K8s](https://kubernetes.io/docs/concepts/windows/intro/) | OS-specific restrictions |
| E10 | [Windows resources](https://kubernetes.io/docs/concepts/configuration/windows-resource-management/) | Job object semantics |
| E11 | [Azure Local releases](https://learn.microsoft.com/en-us/azure/aks-hybrid-edge/local/aks-whats-new-local) | 2610 versions; 2019 retirement; KMS |
| E12 | [Windows pool feature](https://learn.microsoft.com/en-us/azure/aks-hybrid-edge/local/hyperconverged/howto-enable-windows-node-pools) | Opt-in and gMSA |
| E13 | [AKS Local support](https://learn.microsoft.com/en-us/azure/aks/aksarc/aks-on-azure-local-support-policy) | Lifecycle and 30-day boundary |
| E14 | [AKS platforms](https://learn.microsoft.com/en-us/azure/aks/aksarc/aks-platforms-compare) | Comparison; stale OS entries |
| E15 | [Connectivity](https://learn.microsoft.com/en-us/azure/aks/aksarc/connectivity-modes) | Semi-connected limitations |
| E16 | [Azure Local VM placement](https://learn.microsoft.com/en-us/azure/aks/aksarc/availability-sets) | Weak anti-affinity |
| E17 | [Azure Local reliability](https://learn.microsoft.com/en-us/azure/well-architected/service-guides/azure-local) | Physical placement and quorum |
| E18 | [Managed AKS versions](https://learn.microsoft.com/en-us/azure/aks/supported-kubernetes-versions) | Platform support policy |
| E19 | [Managed AKS FAQ](https://learn.microsoft.com/en-us/azure/aks/faq) | Windows 2019 retirement |
| E20 | [Managed AKS networking](https://learn.microsoft.com/en-us/azure/aks/concepts-network-azure-cni-overlay) | Windows NPM retirement |
| E21 | [Container resources](https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/) | Scheduling and limits |
| E22 | [Topology spread](https://kubernetes.io/docs/concepts/scheduling-eviction/topology-spread-constraints/) | Placement |
| E23 | [HPA](https://kubernetes.io/docs/concepts/workloads/autoscaling/horizontal-pod-autoscale/) | Metrics and scaling |
| E24 | [Probes](https://kubernetes.io/docs/concepts/workloads/pods/probes/) | Health semantics |
| E25 | [Pod termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-termination/) | Grace, endpoint state |
| E26 | [Disruptions](https://kubernetes.io/docs/concepts/workloads/pods/disruptions/) | PDB scope |
| E27 | [Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/) | Rolling behavior |
| E28 | [Generic host](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host) | Shutdown timeout |
| E29 | [Taints/tolerations](https://kubernetes.io/docs/concepts/scheduling-eviction/taint-and-toleration/) | Default unreachable toleration |
| E30 | [Services](https://kubernetes.io/docs/concepts/services-networking/service/) | VIP/headless/endpoint slices |
| E31 | [Network policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/) | CNI dependence |
| E32 | [MetalLB](https://learn.microsoft.com/en-us/azure/aks-hybrid-edge/local/hyperconverged/load-balancer-overview) | Local LB modes |
| E33 | [Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/) | Secret protection |
| E34 | [K8s security](https://kubernetes.io/docs/concepts/security/security-checklist/) | Least privilege |
| E35 | [YARP TLS](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/https-tls) | TLS termination and validation |
| E36 | [YARP client](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/http-client-config) | Cluster invokers |
| E37 | [A2 isolation source](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/ForwarderHttpClientFactory.cs) | Pinned A2 evidence; not independently rerun |
| E38 | [A4 discovery source](https://github.com/dotnet/extensions/tree/c209c80ca2acafdb8dfa417c3e1e55b902d32986/src/Libraries/Microsoft.Extensions.ServiceDiscovery.Yarp) | Pinned A4 evidence |
| E39 | [AKS local networking](https://learn.microsoft.com/en-us/azure/aks/aksarc/network-system-requirements) | IP pools and network prerequisites |
| E40 | [Ingress](https://kubernetes.io/docs/concepts/services-networking/ingress/) | Controller needed; Gateway direction |
| E41 | [YARP roadmap](https://github.com/dotnet/yarp/blob/main/docs/roadmap.md) | Support scope separate from runtime |
