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

## Follow-up license and dependencies

- P18: Apache-2.0; React; SQLite; MessagePack; JWT; vendored Certes; certificates and tunnel transport.
- P19: MIT; nacos-sdk-csharp 1.3.10.
- P20: MIT; ASP.NET Core SPA dev server.
- P21: MIT; Azure DataProtection; Application Insights; session tracker.
- P22: MIT; OPA WASM; compilation; DotNext.
- P23: CPAL-1.0 README; metadata NOASSERTION; gRPC reflection; ASP.NET Core; CPAL attribution/other obligations.
P10 UI references external unpkg React 18 and Babel scripts from privileged admin HTML, not fully local or immutable; production reuse requires vendoring/pinning and CSP/integrity review. P18 distributes PFX and configuration including secret-bearing settings; assess confidentiality, peer auth and rotation; review vendored ACME license and transitive notices. CPAL for P23 is not equivalent to MIT; review attribution and network-use obligations with counsel. No license grant inferred for P11/P16/P17. No claim of absent CVEs; dependency scanning deferred to authorized adoption/experiment. This is a screening assessment, not legal advice.
