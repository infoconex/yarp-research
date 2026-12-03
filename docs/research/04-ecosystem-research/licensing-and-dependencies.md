# Licensing and dependency assessment

| ID | Observed license | Principal dependencies / boundaries |
| --- | --- | --- |
| P01 | Apache-2.0 community | SQLite; writable configuration files |
| P02 | MIT | Redis optional; SQLite; gRPC |
| P03 | MIT | PostgreSQL; Redis; EF Core; Node |
| P04 | MIT | PostgreSQL; Nuxt |
| P05 | MIT | Aspire AppHost; proxy container |
| P06 | MIT | ServiceDiscovery and Abstractions >=11.0.1 |
| P07 | MIT | Kubernetes API; monitor; ingress |
| P08 | commercial production | Duende BFF; identity/token services |
| P09 | MIT | EventSource consumers; separate exporter needed |
| P10 | MIT | React; in-memory or JSON storage |
| P11 | not verified | Angular; LiteDB; JWT; Serilog |
| P12 | MIT | EF SQLite; Blazor; ACME; Roslyn scripting |
| P13 | MIT | Razor; Kubernetes extensions separate |
| P14 | MIT | Kubernetes; Consul; optional middleware |
| P15 | MIT | Swashbuckle 10.1.1; OpenApi.Readers 1.6.28; IdentityModel.AspNetCore 4.3.0 |
| P16 | not verified | ABP 7; Blazor |
| P17 | not verified | IHttpForwarder comparison pattern |

MIT/Apache-2.0 permit broad reuse subject to conditions; preserve required notices and check component-specific terms. YA-RP-UI premium is distinct from community licensing. Duende production licensing is commercial; do not classify as OSI open source. Unknown license means no permission inferred. Do not copy P11/P16/P17 until resolved. Review AGPL or commercial transitive components if encountered. No complete SBOM, vulnerability scan, package signature verification or dependency resolution performed. Review credentials, database encryption/backups, Redis transport/auth, control APIs, script execution (P12), telemetry redaction, browser asset chain and build provenance before adoption.
