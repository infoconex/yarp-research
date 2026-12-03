# Preliminary sustainability assessment

![Assessment summary](assets/sustainability-summary.svg)

| Discipline | Initial finding | Assessment |
| --- | --- | --- |
| .NET | Newer runtime targets | Positive |
| Architecture | Extensible library, established codebase; detailed review deferred | Positive, provisional |
| Open-source maintenance | Declining commit activity | Concern |
| Networking | Recent HTTP/TLS maintenance | Positive |
| Security | Published policy and MSRC process | Positive; actual response history pending |
| Infrastructure | Cross-platform build configuration | Positive |
| Kubernetes | Recent controller recovery work | Positive |
| SRE/operations | Extended GA release gap | Concern |
| Performance | Regression results not evaluated | Unverified |
| Governance | No confirmed next release date | Concern |

Public evidence supports active maintenance and meaningful development. It does not establish long-term staffing, funding or release commitments. Product maturity, reduced resources, work shifting to .NET, and undisclosed priorities are competing explanations; no internal plans inferred.

Continue research, especially dependency on future upstream releases. Do not make an unconditional production commitment. Production suitability for any specific workload remains unvalidated. Final review and owner acceptance pending.

## Increment 2 interpretation

The October 26 maintenance statement ([#3064](https://github.com/dotnet/yarp/issues/3064#issuecomment-6422157133)) explicitly identifies core maturity and team capacity/competing priorities. Continued maintenance is supported by that statement and recent merged work; it is not a formal designation of maintenance-only mode. Selective development continues.

The CODEOWNERS change from two named reviewers to one, seven selected merges by the same code owner, and reduced issue/PR throughput elevate continuity and release-delivery risks. Other member approval and successful nonmember-associated contributions are counterevidence to total dependence on one engineer. Do not equate organization association with employer or staffing. Recommendation remains conditional continuation of research; not production authorization.

## Increment 3 — strategic adoption, security and production exposure

### Documented adoption

- [Azure App Service engineering case study](https://devblogs.microsoft.com/dotnet/bringing-kestrel-and-yarp-to-azure-app-services/), 2022: Microsoft reported completion of its frontend migration to Kestrel and YARP. The 200K+ dedicated cores figure describes the migration objective, not a current independently measured count. The article also describes per-scale-unit rollback and comparative health monitoring.
- [Microsoft AI gateway case study](https://devblogs.microsoft.com/dotnet/building-a-scalable-gateway-for-microsoft-ai/), 2024: Microsoft described CETO using .NET 8, Kestrel and YARP 2.1 across thousands of Windows and Linux servers, with custom modules and an internal feedback cycle.
- [Aspire integration](https://learn.microsoft.com/en-us/dotnet/aspire/proxies/yarp-integration) and [ASP.NET Core overview](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/yarp-overview) provide current public ecosystem evidence.
- [YARP project site](https://dotnet.github.io/yarp/) links both case studies.

![Microsoft AI gateway conceptual reconstruction](assets/microsoft-ai-gateway.svg)

The published cases support technical maturity and incentives to maintain underlying infrastructure. They do not establish current deployment counts, public release cadence, staffing, internal patches or future guarantees.

### NuGet adoption

[NuGet listing](https://www.nuget.org/packages/Yarp.ReverseProxy/2.3.0), retrieved 2026-12-03: approximately 96.7M total downloads, 44.337M for 2.3.0, 46.4K reported daily average, 198 dependent NuGet packages. These include repeated restore and CI traffic; not unique users or production deployments.

![NuGet adoption](assets/nuget-adoption.svg)

[Data](data/nuget-adoption.csv).

### Security maintenance

- [CVE-2022-26924](https://msrc.microsoft.com/update-guide/vulnerability/CVE-2022-26924), [release 1.0.1](https://github.com/dotnet/yarp/releases/tag/v1.0.1), [patched preview](https://github.com/dotnet/yarp/releases/tag/v1.1.0-rc.1.22211.2): denial of service; fixes published 2022-04-12.
- [CVE-2023-33141](https://github.com/dotnet/yarp/security/advisories/GHSA-jrjw-qgr2-wfcg): denial of service; patched 1.1.2 and 2.0.1 released 2023-06-22. Evidence of servicing both release lines.
- [Support policy](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/docs/roadmap.md) and [SECURITY.md](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/SECURITY.md) document security reporting and servicing intent.
- No advisory affecting 2.3.0 was identified in reviewed sources; this is not a clean security audit. Advisory collection API and web repository listing were inaccessible; individual advisory, release and package evidence used. No complete advisory inventory or dependency vulnerability scan.

![Security maintenance layers](assets/security-maintenance-layers.svg)

.NET servicing improves shared components but does not automatically fix YARP-owned or copied implementation code, as TLS parser synchronization PRs illustrate. Assess actual resolved dependency graph, runtime, image, and custom extensions independently. Do not classify these PRs as CVEs without evidence.

### Open reliability and performance reports

GitHub search on 2026-12-03: 185 total open issues, 26 labeled Type: Bug, 18 of those created before 2024-12-01. Four open issues labeled tenet-performance. Label selection can miss unlabeled defects; labels are not severity or reproduction evidence.

![Labeled bug backlog](assets/bug-backlog.svg)

| Issue | Potential relevance | Evidence and uncertainty |
| --- | --- | --- |
| [3083](https://github.com/dotnet/yarp/issues/3083) | Passive health premature reactivation | Reporter supplied reproduction; no independent confirmation |
| [2721](https://github.com/dotnet/yarp/issues/2721) | HTTP/2 connection shutdown and request body replay | Maintainer explains protocol race and thread safety; open; not permission to retry non-idempotent requests |
| [1750](https://github.com/dotnet/yarp/issues/1750) | Cluster reassignment observability | Triage acknowledges logging wrong original cluster; current version not tested |
| [2837](https://github.com/dotnet/yarp/issues/2837) | TCP CLOSE_WAIT and queue spikes | Report on 2.1 Windows App Service; connection timeout guidance; root cause not established |
| [1793](https://github.com/dotnet/yarp/issues/1793) | Stalled long-lived gRPC streams under high concurrency | Reporter comparison without proxy; maintainers discussed stream limits and investigation; current reproduction unknown |
| [2582](https://github.com/dotnet/yarp/issues/2582) | Downstream latency and CPU fluctuations | Maintainer questioned thread pool settings and referenced runtime reports; YARP defect not established |
| [2427](https://github.com/dotnet/yarp/issues/2427) | CPU comparison with nginx | Reporter notes runtime/thread-pool effects; needs-author-action label; not controlled benchmark |
| [3060](https://github.com/dotnet/yarp/issues/3060) | HTTP/1.1 upgrade method changed to GET | Open [PR 3073](https://github.com/dotnet/yarp/pull/3073), no merged fix established |

![Passive health scenario](assets/passive-health-reactivation.svg)

Reports are selected by engineering relevance, not random sample. No issue reproduced. Avoid premature retry of partially transmitted non-idempotent operations; require explicit semantics and validation.

### Operational implication

Use a supported release/runtime, extension-first design, version pinning, dependency inventory and vulnerability monitoring, regression/load/failure test gates, deployment rollback, and a documented escalation/contingency plan. Evaluate source-build capability as a contingency only; do not adopt daily builds or a permanent fork by default. Microsoft internal adoption does not transfer its operational support to external users. No implementation, tests or production deployment approved.

## Final multidisciplinary challenge and assessment

This is an analytical review through nine engineering perspectives, not a meeting or independent approval by human experts.

| Perspective | Challenge | Disposition / next condition |
| --- | --- | --- |
| Architecture | Could maturity explain fewer changes? | Yes, but 644-day release gap and actual main-only fixes remain independent concerns. Extension-first approach; verify supported seams in Activity 2. |
| .NET engineering | Does old target framework imply unsupported app? | No; distinguish TFM from runtime servicing. Validate 2.3 with serviced .NET 10; test migration to 3.0 separately. |
| Open-source maintenance | Is one CODEOWNER equivalent to abandonment? | No; observed other reviewers, community merges and explicit maintenance intent. Continuity and release authority remain uncertain. |
| Networking | Are all reported defects genuine? | No; selected source patterns corroborated, many reports may be environmental. Validate protocols, cancellation, and connection lifecycle. |
| Infrastructure | Does functioning CI guarantee publish readiness? | No; GitHub checks and pipeline definitions are evidence, private approval/build history absent. Verify build provenance and rollback. |
| Kubernetes | Does core maturity imply controller maturity? | No; controller watch and certificate issues warrant separate evaluation. |
| SRE / operations | Can we rely on upstream during incidents? | No 24/7 SLA; internal operational ownership, isolation, telemetry, failover and recovery gates required. |
| Security | Does no known 2.3 advisory mean safe? | No; scan resolved dependencies, host and images; monitor YARP and runtime; own emergency patch decision. |
| Performance | Can Microsoft scale claims predict our workloads? | No; historical case studies demonstrate feasibility, not independent throughput/latency guarantees. Benchmark realistic workload and failure conditions. |

### Alternatives considered

1. Stop investment: limits dependency risk but discards a mature .NET-native foundation and documented extensibility; evidence does not support abandonment.
2. Use unmodified stable library plus extensions (preferred conditional direction): independent innovation with lower upstream maintenance burden; validate extension capabilities and version-specific behavior.
3. Follow main/nightly as default: faster access to fixes but explicitly unsupported daily builds and compatibility/release risk; not recommended for production by default.
4. Maintain permanent fork now: full control but ongoing security, merge and release burden; premature.
5. Evaluate source-build or migration fallback only if a material unresolved risk arises: proportionate contingency; feasibility untested.

![Extension-first strategy](assets/extension-first-investment.svg)

### Contingency and go/no-go conditions

| Trigger | Proposed response |
| --- | --- |
| Normal maintenance / acceptable behavior | Pin supported release and runtime; monitor upstream; own deployment and regression gates |
| Required feature deprioritized | Prefer public extension; discuss upstream if shared benefit |
| Material unreleased correctness fix | Assess impact, seek guidance, consider temporary patch or alternative architecture |
| Applicable security vulnerability without timely supported fix | Escalate, mitigate exposure, evaluate isolated patch or replacement under approved incident policy |
| Sustained loss of review/release capacity or abandonment | Reassess cost and ability to maintain fork vs migrate |
| Failure to meet workload correctness, security, capacity or recovery criteria | Do not authorize production deployment until mitigated or select alternative |

No arbitrary monitoring threshold or calendar SLA is imposed without owner approval. A material fix/security need or evidence of reduced support should trigger a new risk review. Proposed later validation: pin YARP/runtime/dependencies, SBOM and dependency audit, source-build contingency, body streaming and cancellation, health/failover, admission isolation, dynamic configuration, multi-instance/partition behavior, load/latency and fault injection, rollback and incident response. Experiments and architecture choices require later approval.

### Final finding

Actively maintained, mature core, selective meaningful development, reduced public throughput and release predictability, concentrated review ownership. Positive ecosystem and historic Microsoft usage evidence does not establish future internal investment. Recommend continuing research and extension-oriented investment conditionally, not unconditional production authorization.
