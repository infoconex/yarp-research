# Extension-point catalog

![Extension boundary](assets/extension-architecture.svg)

All entries are assessed against stable 2.3.0 unless marked otherwise. Framework features gated by target: endpoint rate limiting/output cache net7+, request timeout net8+. Main targets net10.0 and changes some contracts; see version analysis. Public APIs are not a guarantee that every property is safe to mutate. Supported means intended/documented customization; public composition uses available public contracts; higher risk means observed implementation-dependent behavior. No extension implemented or compatibility tested.

## 1. Middleware

**Classification:** Supported. **Contract:** `IReverseProxyApplicationBuilder / MapReverseProxy(Action)`.

- Registration/execution: Host registers Use or UseMiddleware inside callback; include default policy stages explicitly.
- Lifetime/concurrency: Application middleware instance shared; use request-local context/scoped dependencies at invocation; no parallel context mutation.
- Limitations/maintenance: Initial feature exists; terminal forwarder cannot be followed by normal downstream middleware; body size ordering and response HasStarted.
- Source: [src/ReverseProxy/Routing/ReverseProxyIEndpointRouteBuilderExtensions.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Routing/ReverseProxyIEndpointRouteBuilderExtensions.cs). Test location: [test/ReverseProxy.Tests/Model/ProxyPipelineInitializerMiddlewareTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Model/ProxyPipelineInitializerMiddlewareTests.cs) (source inventory; assertion inspection subset in evidence).

## 2. Configuration provider

**Classification:** Supported. **Contract:** `IProxyConfigProvider.GetConfig / IProxyConfig`.

- Registration/execution: Register provider singleton; publish replacement snapshot then signal prior token; LoadFromConfig or InMemoryConfigProvider.
- Lifetime/concurrency: Thread-safe publication; immutable nested collections; synchronous GetConfig; manager reloads async.
- Limitations/maintenance: Own store and failure/retry semantics; multiple providers not global transaction.
- Source: [src/ReverseProxy/Configuration/IProxyConfigProvider.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IProxyConfigProvider.cs). Test location: [test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs) (source inventory; assertion inspection subset in evidence).

## 3. Configuration filtering

**Classification:** Supported. **Contract:** `IProxyConfigFilter.ConfigureClusterAsync / ConfigureRouteAsync`.

- Registration/execution: AddConfigFilter<T>; apply during cluster/route verification before runtime application.
- Lifetime/concurrency: Singleton; async; avoid IO on request path or unsafe side effects.
- Limitations/maintenance: Not per-request classifier; deterministic across revisions; can fail config.
- Source: [src/ReverseProxy/Configuration/IProxyConfigFilter.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IProxyConfigFilter.cs). Test location: [test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs) (source inventory; assertion inspection subset in evidence).

## 4. Validation

**Classification:** Public composition. **Contract:** `IConfigValidator.ValidateRouteAsync / ValidateClusterAsync`.

- Registration/execution: Resolve from DI; default ConfigValidator aggregates validators and transform validation.
- Lifetime/concurrency: Singleton; validation context dependent on registered policies.
- Limitations/maintenance: Not complete multi-object or deployment validation; do not replace default validation casually.
- Source: [src/ReverseProxy/Configuration/IConfigValidator.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IConfigValidator.cs). Test location: [test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs) (source inventory; assertion inspection subset in evidence).

## 5. Config notifications

**Classification:** Public composition. **Contract:** `IConfigChangeListener (loaded/applied and failure callbacks)`.

- Registration/execution: Register listener with DI; invoked by config manager during load/reload.
- Lifetime/concurrency: Shared service; keep callbacks bounded and nonthrowing.
- Limitations/maintenance: Loaded is not applied; callbacks are not distributed acknowledgements.
- Source: [src/ReverseProxy/Configuration/IConfigChangeListener.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IConfigChangeListener.cs). Test location: [test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs) (source inventory; assertion inspection subset in evidence).

## 6. Route matching

**Classification:** Framework composition. **Contract:** `ASP.NET Core MatcherPolicy / RouteMatch / endpoint conventions`.

- Registration/execution: Register custom ASP.NET Core policy through DI; endpoint conventions supply metadata; inspect order.
- Lifetime/concurrency: Policies reused; candidate matching is request-specific.
- Limitations/maintenance: No native body match; route rematching not implicit; do not depend on YARP internal matcher metadata.
- Source: [src/ReverseProxy/Routing/ProxyEndpointFactory.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Routing/ProxyEndpointFactory.cs). Test location: [test/ReverseProxy.Tests/Routing/ProxyEndpointFactoryTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Routing/ProxyEndpointFactoryTests.cs) (source inventory; assertion inspection subset in evidence).

## 7. Destination filtering

**Classification:** Supported. **Contract:** `IReverseProxyFeature.AvailableDestinations / GetReverseProxyFeature`.

- Registration/execution: Custom middleware before balancing; narrow list.
- Lifetime/concurrency: Per-request feature; referenced state live; no mutation of shared destination collections.
- Limitations/maintenance: Filtering after balancing sees restricted list; empty list may return 503; honor configured health behavior.
- Source: [src/ReverseProxy/Model/IReverseProxyFeature.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Model/IReverseProxyFeature.cs). Test location: [test/ReverseProxy.Tests/LoadBalancing/LoadBalancerMiddlewareTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/LoadBalancing/LoadBalancerMiddlewareTests.cs) (source inventory; assertion inspection subset in evidence).

## 8. Request reassignment

**Classification:** Public, higher risk. **Contract:** `HttpContext.ReassignProxyRequest(ClusterState) or (RouteModel, ClusterState)`.

- Registration/execution: Invoke early inside initialized proxy pipeline.
- Lifetime/concurrency: Request-local feature replacement; target state shared.
- Limitations/maintenance: Does not rerun host authorization/rate metadata; cluster-only overload accounting mismatch #1750; verify route and affinity semantics.
- Source: [src/ReverseProxy/Model/HttpContextFeaturesExtensions.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Model/HttpContextFeaturesExtensions.cs). Test location: [test/ReverseProxy.Tests/Forwarder/HttpForwarderTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Forwarder/HttpForwarderTests.cs) (source inventory; assertion inspection subset in evidence).

## 9. Request/response transforms

**Classification:** Supported. **Contract:** `ITransformProvider.ValidateRoute/ValidateCluster/Apply; ITransformFactory.Validate/Build; HttpTransformer`.

- Registration/execution: AddTransforms<T>/callback; AddTransformFactory<T>; configure route transform entries; direct uses ITransformBuilder.
- Lifetime/concurrency: Providers/factories singleton; compiled transforms reused across requests; per-request data local.
- Limitations/maintenance: Headers, path, query, status/trailers; body wrapping requires careful preservation/length; do not capture scoped state in shared transforms.
- Source: [src/ReverseProxy/Transforms/Builder/ITransformProvider.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Transforms/Builder/ITransformProvider.cs). Test location: [test/ReverseProxy.Tests/Transforms/Builder/TransformBuilderTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Transforms/Builder/TransformBuilderTests.cs) (source inventory; assertion inspection subset in evidence).

## 10. Load balancing

**Classification:** Supported. **Contract:** `ILoadBalancingPolicy.Name/PickDestination`.

- Registration/execution: Add singleton implementation; select named cluster LoadBalancingPolicy; UseLoadBalancing.
- Lifetime/concurrency: Policy reused; counters are live approximate samples; synchronous selection.
- Limitations/maintenance: Not a reservation or limit; zero/one bypass custom selection; selection race.
- Source: [src/ReverseProxy/LoadBalancing/ILoadBalancingPolicy.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/LoadBalancing/ILoadBalancingPolicy.cs). Test location: [test/ReverseProxy.Tests/LoadBalancing/LoadBalancerMiddlewareTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/LoadBalancing/LoadBalancerMiddlewareTests.cs) (source inventory; assertion inspection subset in evidence).

## 11. Active health

**Classification:** Supported. **Contract:** `IActiveHealthCheckPolicy.Name/ProbingCompleted`.

- Registration/execution: Register named singleton; configure cluster active policy; monitor schedules probes.
- Lifetime/concurrency: Shared background and per-destination state; threads can overlap with traffic/config.
- Limitations/maintenance: Probe result is not guarantee of business readiness; thresholds and lag.
- Source: [src/ReverseProxy/Health/IActiveHealthCheckPolicy.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Health/IActiveHealthCheckPolicy.cs). Test location: [test/ReverseProxy.Tests/Health/ConsecutiveFailuresHealthPolicyTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Health/ConsecutiveFailuresHealthPolicyTests.cs) (source inventory; assertion inspection subset in evidence).

## 12. Passive health

**Classification:** Supported. **Contract:** `IPassiveHealthCheckPolicy.Name/RequestProxied`.

- Registration/execution: Register named singleton; configure passive policy; UsePassiveHealthChecks wraps forwarder.
- Lifetime/concurrency: Shared policy invoked after next; per-destination history requires synchronization.
- Limitations/maintenance: Default transport failure classification not every HTTP 5xx; reactivation timing risk #3083.
- Source: [src/ReverseProxy/Health/IPassiveHealthCheckPolicy.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Health/IPassiveHealthCheckPolicy.cs). Test location: [test/ReverseProxy.Tests/Health/TransportFailureRateHealthPolicyTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Health/TransportFailureRateHealthPolicyTests.cs) (source inventory; assertion inspection subset in evidence).

## 13. Availability

**Classification:** Supported. **Contract:** `IAvailableDestinationsPolicy.Name/GetAvailalableDestinations (2.3 spelling)`.

- Registration/execution: Register singleton; configure AvailableDestinationsPolicy; invoked by ClusterDestinationsUpdater.
- Lifetime/concurrency: Policy shared, invoked under per-cluster update coordination; keep bounded.
- Limitations/maintenance: Default HealthyOrPanic may return all unhealthy; method renamed on main; explicit exclusion policy available.
- Source: [src/ReverseProxy/Health/IAvailableDestinationsPolicy.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Health/IAvailableDestinationsPolicy.cs). Test location: [test/ReverseProxy.Tests/Health/HealthyOrPanicDestinationsPolicyTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Health/HealthyOrPanicDestinationsPolicyTests.cs) (source inventory; assertion inspection subset in evidence).

## 14. Probe requests

**Classification:** Supported. **Contract:** `IProbingRequestFactory.CreateRequest`.

- Registration/execution: Replace default singleton before registration or explicit DI replacement; active monitor calls it.
- Lifetime/concurrency: Shared factory; create new messages; probe cancellation.
- Limitations/maintenance: Main adds async default method; credentials and probe destinations must be safe.
- Source: [src/ReverseProxy/Health/IProbingRequestFactory.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Health/IProbingRequestFactory.cs). Test location: [test/ReverseProxy.Tests/Health/DefaultProbingRequestFactoryTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Health/DefaultProbingRequestFactoryTests.cs) (source inventory; assertion inspection subset in evidence).

## 15. HTTP client factory

**Classification:** Supported. **Contract:** `IForwarderHttpClientFactory.CreateClient; ForwarderHttpClientFactory virtual methods`.

- Registration/execution: ConfigureHttpClient callback or replace DI factory; context has old/new config and metadata.
- Lifetime/concurrency: Shared factory; invoker reused across requests and active probes; manage handler lifespan.
- Limitations/maintenance: Default reuse checks HttpClientConfig only; metadata-only change may not rebuild; connection limit ≠ request limit; TLS validation.
- Source: [src/ReverseProxy/Forwarder/IForwarderHttpClientFactory.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/IForwarderHttpClientFactory.cs). Test location: [test/ReverseProxy.Tests/Forwarder/ForwarderHttpClientFactoryTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Forwarder/ForwarderHttpClientFactoryTests.cs) (source inventory; assertion inspection subset in evidence).

## 16. Session affinity

**Classification:** Supported. **Contract:** `ISessionAffinityPolicy.FindAffinitizedDestinations(Async)/AffinitizeResponse(Async)`.

- Registration/execution: Register named singleton; cluster SessionAffinity; UseSessionAffinity plus affinity response transforms.
- Lifetime/concurrency: Shared policy; request context local; crypto keys must be configured for compatible instances.
- Limitations/maintenance: Do not assume cookie or header implies shared health or user identity; authenticate before trusting client-controlled data.
- Source: [src/ReverseProxy/SessionAffinity/ISessionAffinityPolicy.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/SessionAffinity/ISessionAffinityPolicy.cs). Test location: [test/ReverseProxy.Tests/SessionAffinity/SessionAffinityMiddlewareTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/SessionAffinity/SessionAffinityMiddlewareTests.cs) (source inventory; assertion inspection subset in evidence).

## 17. Affinity failure

**Classification:** Supported. **Contract:** `IAffinityFailurePolicy.Handle`.

- Registration/execution: Register named singleton; choose cluster failure policy.
- Lifetime/concurrency: Shared service; asynchronous request-local result.
- Limitations/maintenance: Redistribute or fail; no automatic delivery idempotency.
- Source: [src/ReverseProxy/SessionAffinity/IAffinityFailurePolicy.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/SessionAffinity/IAffinityFailurePolicy.cs). Test location: [test/ReverseProxy.Tests/SessionAffinity/SessionAffinityMiddlewareTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/SessionAffinity/SessionAffinityMiddlewareTests.cs) (source inventory; assertion inspection subset in evidence).

## 18. Destination resolution

**Classification:** Public composition. **Contract:** `IDestinationResolver.ResolveDestinationsAsync`.

- Registration/execution: AddDnsDestinationResolver or custom DI service; manager resolves during config load.
- Lifetime/concurrency: May run asynchronously for providers; honor cancellation; immutable results/change notifications.
- Limitations/maintenance: DNS discovery is not durable global configuration; verify stale records and resolver failures.
- Source: [src/ReverseProxy/ServiceDiscovery/IDestinationResolver.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/ServiceDiscovery/IDestinationResolver.cs). Test location: [test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs) (source inventory; assertion inspection subset in evidence).

## 19. Direct forwarding

**Classification:** Supported. **Contract:** `IHttpForwarder.SendAsync / MapForwarder`.

- Registration/execution: AddHttpForwarder; use explicit destination prefix and reusable HttpMessageInvoker; or MapForwarder helper.
- Lifetime/concurrency: Forwarder singleton; invoker shared; caller owns routing, lifetime and admission.
- Limitations/maintenance: No configured cluster selection, affinity, passive health or forwarding middleware counters automatically; validate URI/SSRF and errors.
- Source: [src/ReverseProxy/Routing/DirectForwardingIEndpointRouteBuilderExtensions.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Routing/DirectForwardingIEndpointRouteBuilderExtensions.cs). Test location: [test/ReverseProxy.Tests/Forwarder/HttpForwarderTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Forwarder/HttpForwarderTests.cs) (source inventory; assertion inspection subset in evidence).

## 20. Authentication / authorization

**Classification:** Framework composition. **Contract:** `ASP.NET Core auth middleware and IAuthorizationPolicyProvider; RouteConfig.AuthorizationPolicy`.

- Registration/execution: Configure schemes and policies; metadata from endpoint factory; host pipeline before endpoint.
- Lifetime/concurrency: Framework per-request principal; handlers per registered lifetime.
- Limitations/maintenance: No implicit downstream identity propagation guarantee; reassignment does not reauthorize; strip spoofable headers.
- Source: [src/ReverseProxy/Routing/ProxyEndpointFactory.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Routing/ProxyEndpointFactory.cs). Test location: [test/ReverseProxy.Tests/Routing/ProxyEndpointFactoryTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Routing/ProxyEndpointFactoryTests.cs) (source inventory; assertion inspection subset in evidence).

## 21. Rate / concurrency control

**Classification:** Framework composition. **Contract:** `ASP.NET Core RateLimiterPolicy / partitioned limiter; custom middleware`.

- Registration/execution: Register AddRateLimiter and UseRateLimiter after routing for endpoint policy; net7+; custom admission before expensive work.
- Lifetime/concurrency: Limiter instance/partition owned by host; permit released on completion/finally; local unless external coordination.
- Limitations/maintenance: Counters not admission; queue limits and overload behavior explicit; reflection-based named-policy validation may break on runtime change.
- Source: [src/ReverseProxy/Configuration/IYarpRateLimiterPolicyProvider.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IYarpRateLimiterPolicyProvider.cs). Test location: [test/ReverseProxy.Tests/Routing/ProxyEndpointFactoryTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Routing/ProxyEndpointFactoryTests.cs) (source inventory; assertion inspection subset in evidence).

## 22. Runtime inspection

**Classification:** Public composition. **Contract:** `IProxyStateLookup.TryGetRoute/GetRoutes/TryGetCluster/GetClusters`.

- Registration/execution: Resolve singleton from DI; project read-only DTOs.
- Lifetime/concurrency: Thread-safe enumeration can change mid-iteration; live model refs.
- Limitations/maintenance: Do not mutate Destinations outside test; no consistent aggregate revision guaranteed.
- Source: [src/ReverseProxy/Management/IProxyStateLookup.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Management/IProxyStateLookup.cs). Test location: [test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Management/ProxyConfigManagerTests.cs) (source inventory; assertion inspection subset in evidence).

## 23. Observability

**Classification:** Framework composition. **Contract:** `ILogger / ActivitySource / EventSource / IForwarderErrorFeature`.

- Registration/execution: Register host telemetry; listen to source and events; optional telemetry extension package.
- Lifetime/concurrency: Shared instrumentation; cardinality and privacy controlled; per-request correlation.
- Limitations/maintenance: Direct forwarding lacks ForwarderMiddleware invoke event; health/status not equivalent; sensitive headers/body excluded.
- Source: [src/ReverseProxy/Forwarder/ForwarderMiddleware.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/ForwarderMiddleware.cs). Test location: [test/ReverseProxy.Tests/Forwarder/StreamCopierTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Forwarder/StreamCopierTests.cs) (source inventory; assertion inspection subset in evidence).

DI registration evidence: [src/ReverseProxy/Management/ReverseProxyServiceCollectionExtensions.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Management/ReverseProxyServiceCollectionExtensions.cs); [src/ReverseProxy/Management/IReverseProxyBuilderExtensions.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Management/IReverseProxyBuilderExtensions.cs). Policy services registered as singleton implementations; named dictionaries constructed by middleware. Custom implementations must not capture scoped/request-local services in singleton constructors; use appropriate request services or scopes. Do not modify internal implementation classes, subclass internal policies, reflect private state or replace framework validators without an explicit compatibility rationale.

Additional contract references: [src/ReverseProxy/Transforms/Builder/ITransformFactory.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Transforms/Builder/ITransformFactory.cs); [src/ReverseProxy/Transforms/Builder/TransformBuilder.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Transforms/Builder/TransformBuilder.cs); [src/ReverseProxy/Transforms/Builder/StructuredTransformer.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Transforms/Builder/StructuredTransformer.cs); [src/ReverseProxy/Forwarder/ForwarderHttpClientFactory.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/ForwarderHttpClientFactory.cs); [src/ReverseProxy/Health/IDestinationHealthUpdater.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Health/IDestinationHealthUpdater.cs); [src/ReverseProxy/Health/ClusterDestinationsUpdater.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Health/ClusterDestinationsUpdater.cs); [src/ReverseProxy/Configuration/IConfigChangeListener.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/IConfigChangeListener.cs); [src/ReverseProxy/Routing/ProxyEndpointFactory.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Routing/ProxyEndpointFactory.cs).

Examples: [stable samples tree](https://github.com/dotnet/yarp/tree/4154b6d1eaa0712597e3482f817b400b55268cae/samples) includes ReverseProxy.Code, Config, ConfigFilter, Auth, Direct, Transforms, Metrics and Prometheus samples. Presence verified from tree; no sample execution or full review. Documentation: [extensibility](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/extensibility), [middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/middleware), [config-providers](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/config-providers), [extensibility-transforms](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/extensibility-transforms), [dests-health-checks](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/dests-health-checks), [rate-limiting](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/rate-limiting), [direct-forwarding](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/direct-forwarding), [diagnosing-yarp-issues](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/diagnosing-yarp-issues), [timeouts](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/timeouts). Docs may track later versions; source determines release applicability.

## Decision boundary

Prefer configured pipeline and public composition; use direct forwarding when existing matching/selection architecture is unsuitable and explicitly replace the responsibilities it bypasses. No reviewed requirement yet establishes mandatory core modification. Core change or fork requires a demonstrated gap, upstream discussion, regression tests, owner approval and maintenance plan. No claim that all future requirements can be met without core change.
