# Bounded adjacent technology references

| Technology | Pattern | Relevance |
| --- | --- | --- |
| [Envoy RLQS 1.40](https://www.envoyproxy.io/docs/envoy/v1.40.0/configuration/http/http_filters/rate_limit_quota_filter) | Reports usage periodically; central assignments; local enforcement with expiration/fallback | Study global coordination without a network round trip for each steady-state request; previous versions marked WIP; verify extension maturity |
| [Kong hybrid mode](https://developer.konghq.com/gateway/hybrid-mode/) | Separate control/data planes, secured communications | Compare management failure isolation, configuration distribution and trust |
| [Kong decK](https://developer.konghq.com/deck/) | Declarative configuration and validation | Compare operator and GitOps workflows |
| [HAProxy Runtime API](https://www.haproxy.com/documentation/haproxy-runtime-api/) | Runtime control, changes not necessarily persisted | Distinguish runtime mutation from authoritative durable state |
| [Traefik providers](https://doc.traefik.io/traefik/providers/overview/) | Watch providers and throttle refresh | Consider convergence, event bursts and provider boundaries |
| [NGINX control](https://nginx.org/en/docs/control.html) | Configuration reload with graceful worker lifecycle | Compare rollback and draining without assuming identical YARP semantics |

No product selection, licensing comparison or benchmarking of adjacent proxies; patterns only. RLQS is not a YARP implementation or evidence of strict global limits under partitions. Test expiry, quota reallocation, oversubscription and fail-open/closed policies if later authorized.
