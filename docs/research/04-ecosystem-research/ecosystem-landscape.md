# Ecosystem landscape

![Landscape](assets/ecosystem-landscape.svg)

![Relationships](assets/ecosystem-relationships.svg)

The ecosystem has embedded administration libraries, complete gateway applications, revision/configuration providers, discovery/orchestration integrations, security/BFF components and telemetry/API documentation extensions. These are not interchangeable. A package referencing YARP is not automatically an extension usable with an independently hosted proxy.

| Layer | Candidates | Relationship |
| --- | --- | --- |
| Core | YARP | HTTP forwarding, routing, cluster abstraction |
| Management | P01 P03 P04 P10 P11 P12 P13 P16 | Host-embedded, full proxy or configuration provider |
| Policies | P02 P14 | Gateway middleware and optional dependencies |
| Platform | P05 P06 P07 | Orchestration, destination resolver, ingress monitor |
| Security | P08 | BFF/token-aware forwarding; commercial production terms |
| Telemetry/documentation | P09 P15 | Event consumption and OpenAPI aggregation |
| Migration | P17 | Documentation lead; comparison forwarding |
| Adjacent | Envoy, Kong, Traefik, HAProxy, NGINX | Patterns, not YARP dependencies |

See [catalog](project-catalog.md) and [inventory](data/ecosystem-inventory.csv). No production adoption inferred from downloads/stars.

## Final discovery expansion

P18 FastGateway adds a complete management/gateway application with master/worker configuration synchronization; P19 Nacos provider, P20 SPA dev proxy, P21 session admission PoC, P22 external policy integration, P23 gRPC reflection. These are six additional catalog records; 23 total. See current [inventory](data/ecosystem-inventory.csv). The original layer diagram is a conceptual layer summary, not an exhaustive list of all IDs. Additional package leads in discovery log do not imply verified integration or a separate product count.
