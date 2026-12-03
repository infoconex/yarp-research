# Repository and component architecture

![Component boundaries](assets/repository-components.svg)

The stable recursive Git tree returned 1,223 entries, not 1,223 source files. The response was not truncated. YARP is an ASP.NET Core library; the host chooses application middleware, hosting and services. The following inventory maps project roles, not an assertion that every project is publicly shipped.

| Component | Role and dependencies |
| --- | --- |
| src/ReverseProxy/Yarp.ReverseProxy.csproj | Library; Microsoft.AspNetCore.App framework reference, System.IO.Hashing; conditional System.Collections.Immutable and Microsoft.Bcl.TimeProvider; AOT-compatible flag except net6.0. |
| src/Application/Yarp.Application.csproj | Executable named yarp; net8.0/net9.0, Windows/Linux x64/arm64; package references to Yarp.ReverseProxy and Microsoft.Extensions.ServiceDiscovery(.Yarp), not a project reference to core. |
| src/Kubernetes.Controller/Yarp.Kubernetes.Controller.csproj | Ingress toolkit library; core project reference, KubernetesClient, YamlDotNet; IsShipping=false. |
| src/TelemetryConsumption/Yarp.Telemetry.Consumption.csproj | In-process telemetry extension library; project reference to core. |
| test/ReverseProxy.Tests | Unit tests; core exposes internals to test assemblies. |
| test/ReverseProxy.FunctionalTests | Functional tests. |
| test/Kubernetes.Tests | Separate controller tests. |
| test/Tests.Common | Shared test support. |
| samples/ | Basic proxy, auth, code/config/filter, direct forwarding, transforms, metrics/Prometheus, Kubernetes ingress, HTTP.sys delegation, Let's Encrypt and sample server. |
| testassets/ | BenchmarkApp, code/config/direct proxy, test client/server. |

Build: YARP.sln, Directory.Build.props/targets, TFMs.props, eng/Versions.props, Azure PR/release pipelines and packaging projects under eng/yarpapppack. Core target frameworks net6.0/net7.0/net8.0; dev TFM net9.0 and test TFMs net6 through net9 in stable checkout. Target assets are not runtime support guarantees. See Activity 1 for runtime lifecycle; validate serviced .NET 10 candidate separately. No build executed.

Core source folders: Configuration (records, validation and provider), Management (DI, manager and state lookup), Routing (endpoint factory and matcher policies), Model (route/cluster/destination state, request feature), Health (active/passive and availability), LoadBalancing, SessionAffinity, Transforms, Forwarder (HTTP protocol adapter), Limits (request body limit), ServiceDiscovery (destination resolution), Delegation (HTTP.sys), Utilities and WebSocketsTelemetry. Core public API surface is a subset of these namespaces; public model objects are not unrestricted mutability contracts.

Evidence: [src/ReverseProxy/Yarp.ReverseProxy.csproj](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Yarp.ReverseProxy.csproj); [src/Application/Yarp.Application.csproj](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/Application/Yarp.Application.csproj); [src/Kubernetes.Controller/Yarp.Kubernetes.Controller.csproj](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/Kubernetes.Controller/Yarp.Kubernetes.Controller.csproj); [src/TelemetryConsumption/Yarp.Telemetry.Consumption.csproj](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/TelemetryConsumption/Yarp.Telemetry.Consumption.csproj); [TFMs.props](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/TFMs.props); [stable tree](https://github.com/dotnet/yarp/tree/4154b6d1eaa0712597e3482f817b400b55268cae). Inventory is source/project based; complete assembly dependency graph, package contents, all transitive dependencies, build provenance and exhaustive public API enumeration were not independently validated.
