# Thematic assessment — preliminary

## Plugin architecture and extension design

#1935 explicitly asks for global and per-route extensions; #2633 separately asks to add aggregation without modifying core. Stable WrapHandler source confirms a host-provided outgoing handler hook; Activity 2 supports ASP.NET Core middleware/transforms/DI. Handler lifetime and per-cluster versus route activation need contract review. A plugin contract may wrap existing extension points and avoid core fork, but demand for runtime binary loading, a marketplace or an ABI is unestablished. Prefer explicit host registration, versioned configuration and validation, explicit route applicability and ordering, trusted packages. In-process plugins share process privileges and resource failure domain; isolate untrusted or expensive workloads outside the process where necessary. These are engineering recommendations, not a selected architecture. #2947 provides a concrete documentation example: applicability check is not an invalidity signal. Protocol translation/aggregation may require distinct endpoints/services rather than assuming transparent proxy semantics. No production implementation proposed for approval here.

![Illustrative extension boundary](assets/extensions.svg)

## Management and community projects

YARPad #3034 is an additional comparator not found in accepted Activity 4 catalog. Its public repository metadata supports existence and license field only; author reports UI library/appliance with validation, profiles, identity and TLS. Before re-ranking existing candidates, inspect exact source/release, license text, dependencies, auth boundaries, config rollback, audit, runtime receipts, secrets and isolation. README lookup at master failed; inspect tree next. No adoption or quality conclusion. #2942 shows demand for drain visibility; #2559 shows configured lookup need. Closed Q&A listing mentions Grafana dashboard, not evaluated.

## Production and undocumented limitations

#2968: backend early rejection under Kubernetes and gateways reported; reading entire upload before validation reportedly avoids issue but increases resource consumption and weakens overload protection. Do not recommend unconditional buffering. Compare protocol and intermediary behavior; link open issue #1501. #2461: local success versus reported production truncation, maintainer suspected firewall rather than proxy; illustrates environment triage not another confirmed defect. #1178: historical SaaS adoption self-report and latency improvement, no representative measurement. #2869/#2942: destination removal and drain completion distinct; author workaround not proof. #2632: single-destination dynamic routing use case and code-based alternative; no general cluster-policy equivalence. #3082: container fallback demand not a release commitment or NuGet defect. #2740: historical docs link concern. See claims.md.

## Demand analysis boundary

Threads substantiate specific requests, not market prevalence or ranking by vote. Open listing leads include service discovery, WAF, rate policies, claims routing, Redis output caching, Windows, Kubernetes health and schema; review complete threads before claims. No verified global category/temporal frequencies. No production adoption count, uptime, severity distribution or performance estimate. No contradiction with previously accepted assessments established.
