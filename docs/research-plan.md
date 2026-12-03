# YARP Research Plan

## Purpose

Understand YARP's capabilities, limitations, maintenance health and suitability for production-grade reverse proxy solutions. Use evidence-driven research to identify reusable open-source improvements and opportunities to contribute upstream.

This is a living research plan for an independent, vendor-neutral and industry-independent engineering project.

- Upstream: [dotnet/yarp](https://github.com/dotnet/yarp)
- Research: [infoconex/yarp-research](https://github.com/infoconex/yarp-research)
- Research branch: `main`

## Research activities

| # | Activity | Objective | Status |
| --- | --- | --- | --- |
| 1 | Upstream project health and sustainability | Assess maintenance, support, development direction, community engagement and long-term viability. | Complete — owner accepted 2026-12-03 |
| 2 | Source code architecture and extension points | Understand the request pipeline, configuration model, implementation, tests and supported customization mechanisms. | Complete — owner accepted 2026-12-03 |
| 3 | Open issues, pull requests and contribution opportunities | Investigate unresolved defects, proposed features and practical upstream contributions in depth. | Complete — owner accepted 2026-12-03 |
| 4 | Existing YARP ecosystem and extensions | Identify existing libraries, tools, integrations and management solutions; assess compatibility, maintenance and gaps. | Complete — owner accepted 2026-12-03 |
| 5 | Management web interface opportunities | Assess whether a secure, extensible web interface would provide meaningful community value before committing to development. | Planned |
| 6 | Native capabilities and engineering gaps | Determine what YARP supports natively, through configuration, through custom extensions or with external dependencies. | Planned |
| 7 | Enterprise reliability and deployment architectures | Evaluate scalable, secure, resilient deployment designs, including resource isolation, overload protection and geographic redundancy. | Planned |
| 8 | Prototypes, experiments and validation | Test critical assumptions with reproducible experiments, benchmarks, failure injection and measurable acceptance criteria. | Planned |

The sequence is provisional and may be refined as evidence emerges. Activity 1 includes a preliminary review of issues and pull requests; activity 3 is a deeper investigation of selected contribution opportunities. Approval of this plan does not authorize subsequent activities, product development or upstream submissions.

## Accepted activity baselines

Reconciled against the individual owner acceptance records and closure commits on 2026-12-03. The status of Activities 1–4 is complete; limitations, unresolved risks and experiment proposals remain open as documented. Activities 5–8 retain their approved scope and require separate authorization.

| Activity | Closure record | Closure commit |
| --- | --- | --- |
| 1 | [Upstream project health and sustainability](research/01-upstream-project-health/README.md) | [d381a24](https://github.com/infoconex/yarp-research/commit/d381a24b9526a84fb214ee0521f0366f91697c4f) |
| 2 | [Source code architecture and extension points](research/02-source-code-architecture/README.md) | [860ede3](https://github.com/infoconex/yarp-research/commit/860ede3620db68487221723edb0b066632a65d65) |
| 3 | [Open issues, pull requests and contribution opportunities](research/03-contribution-opportunities/README.md) | [13bd620](https://github.com/infoconex/yarp-research/commit/13bd620f9be3c1e50ec1027f38d7ec28549b37cb) |
| 4 | [Existing YARP ecosystem and extensions](research/04-ecosystem-research/README.md) | [4228747](https://github.com/infoconex/yarp-research/commit/4228747866d21e018e7f20a396595ae4ccd3ffea) |

Historical pending-acceptance or unstarted wording in accepted activity documents describes the earlier preparation state, not current project status. No scope, execution sequence, experiment or implementation is approved by this reconciliation.

## Activity 1 — Upstream project health and sustainability

**Status:** Complete — owner accepted and formally closed 2026-12-03. See the [accepted Activity 1 assessment and closure record](research/01-upstream-project-health/README.md). The acceptance covers the bounded assessment, recommendations and documented limitations; it does not authorize production deployment, experiments, implementation, upstream submissions or subsequent activities.

### Objective

Determine whether YARP is actively maintained, sustainable and a reasonable long-term foundation for production-grade reverse proxy solutions. Identify preliminary upstream contribution opportunities and areas requiring further investigation.

Do not assume that Microsoft ownership guarantees active maintenance or long-term support. Distinguish project maturity from declining maintenance.

### Current baseline

- Verify both repositories and capture the upstream default branch, relevant commit identifiers and assessment date.
- Identify current stable and prerelease YARP versions, compatible and supported .NET versions, release history and release cadence.
- Investigate official support and lifecycle policies, repository ownership, governance, documented roadmap and maintainer announcements.
- Distinguish published commitments from interpretations of activity.

### Development activity

Analyze the preceding 36 months, emphasizing the most recent 12 months, relative to the assessment date.

- Measure monthly commit activity and release cadence.
- Identify active contributors and maintainers, distinguishing Microsoft and community participation only where verifiable.
- Evaluate the significance of code changes, feature development, maintenance, dependency updates and security fixes.
- Review automated testing and CI/CD activity.
- Evaluate changes in development velocity, distinguishing substantive engineering from automated and administrative changes.

State the time window, data sources, counting rules and any limitations. Avoid double-counting changes; identify partial months and incomplete historical data.

### Issues and pull requests

- Examine trends in opened and closed issues and opened and merged pull requests.
- Assess backlog age, first substantive maintainer response, resolution and merge times, and community contribution acceptance.
- Identify unresolved defects, stalled proposals and security, performance and reliability concerns.
- Review representative individual issues and pull requests to evaluate the substance of maintainer engagement.
- Report sample sizes, selection criteria and measurement definitions. Distinguish bots, human responses, maintainer responses and contributor responses where supported by evidence.
- Distinguish closing an issue from fixing a defect and merging a pull request from releasing the change.

### Project sustainability

Assess maintainer availability and concentration, dependence on individual contributors, documented Microsoft commitment, alignment with .NET and ASP.NET Core, backward compatibility, security maintenance, documentation, community engagement and available adoption indicators.

Identify risks arising from support uncertainty, declining activity or abandonment. Separate observed facts from interpretations; do not infer internal organizational plans or commitments from public activity alone.

### Preliminary contribution opportunities

Identify potential fixes, features, performance and reliability improvements, documentation, tests and examples. Review existing proposals and maintainer feedback before recommending work.

Evaluate community value, technical complexity, evidence of maintainer interest, likelihood of acceptance and long-term maintenance implications. Prefer upstream contributions over maintaining forks where practical.

Do not submit upstream issues or pull requests or implement proposed changes during this assessment.

### Multidisciplinary review

Consider software architecture, .NET engineering, open-source maintenance, networking, infrastructure, Kubernetes, SRE, security, performance and production operations. Challenge assumptions, compare alternative interpretations and disclose uncertainty.

### Deliverables

- Executive summary and current project baseline.
- Development activity and release analysis, with charts where useful.
- Issue, pull request, maintainer and contributor assessment.
- Project sustainability assessment and risk register.
- Prioritized preliminary contribution opportunities.
- Evidence and source references, including relevant dates, versions, commit identifiers and links.
- Unresolved questions, limitations and recommended next research activities.

### Completion questions

1. Is YARP actively maintained?
2. Is meaningful development continuing?
3. Are maintainers responsive to community contributions?
4. Are there significant unresolved production risks?
5. Is YARP a reasonable long-term engineering investment?
6. Where could we contribute meaningful improvements?
7. What should we investigate before making production commitments?

Provide evidence-supported answers, identify uncertainty and distinguish a general sustainability assessment from validation of production suitability for a particular workload.

### Completion and approval

Present findings, evidence, risks, limitations and recommendations for review. Propose an appropriate structure for assessment artifacts before creating additional files or directories. Preserve approved findings in this repository. Obtain owner acceptance before marking the activity complete or starting another activity.

## Scope of subsequent activities

The following scopes are provisional; each activity requires separate approval before execution.

### Activity 2 — Source code architecture and extension points

Map the request-processing pipeline, routing, configuration, clusters, destinations, load balancing, health checks, forwarding, transforms and relevant extension interfaces. Trace representative requests through version-specific source and tests. Identify supported extension mechanisms and implementation constraints.

### Activity 3 — Open issues, pull requests and contribution opportunities

Build on the preliminary upstream assessment. Investigate selected defects and proposals, reproduce problems when appropriate, inspect existing tests and maintainer feedback, and prioritize contribution candidates. Seek approval before implementation or upstream submission.

### Activity 4 — Existing YARP ecosystem and extensions

Survey existing libraries, tools, deployment integrations and management interfaces. Evaluate maintenance, licensing, version compatibility, functionality, security and usability. Identify gaps and opportunities for reuse rather than duplicating existing solutions.

### Activity 5 — Management web interface opportunities

Explore routes, clusters, destinations, traffic policies, dynamic configuration, validation, health, metrics, diagnostics, deployments, auditing and access control. Evaluate existing solutions first. Consider separation of management and data planes, secure administration, simplicity and extensibility. Do not commit to a product, technology stack or implementation before feasibility and scope are approved.

### Activity 6 — Native capabilities and engineering gaps

Investigate HTTP, REST and SOAP proxying; content-based routing and body inspection; efficient streaming of requests of 100 MB or more; admission control; rate and concurrency limits; backpressure; resource isolation; distributed policies; health-based routing; service discovery; authentication; authorization; and observability. Classify each capability by native support, configuration, custom extension or external dependency. Verify version-specific behavior.

### Activity 7 — Enterprise reliability and deployment architectures

Compare Windows and Linux containers, Kubernetes, Azure Local, hybrid cloud and other deployment options as appropriate. Evaluate active-active and geographic redundancy, distributed policies with local enforcement, resource isolation, failover, maintenance, recovery and network partitions. Consider scalability, reliability, security, latency, cost, operational complexity and backward compatibility.

### Activity 8 — Prototypes, experiments and validation

Define hypotheses, configurations, workloads, acceptance criteria and reproducible procedures for approved experiments. Test streaming, routing, overload protection, isolation, performance and failure scenarios where relevant. Record results and limitations, distinguishing laboratory findings from production readiness.

## Research standards and governance

- Prioritize official documentation, source code, tests, releases, GitHub data and maintainer discussions.
- Verify claims against applicable YARP, .NET and dependency versions; cite source files, classes, methods and other supporting evidence where useful.
- Clearly distinguish verified facts, assumptions, hypotheses, experimental findings, interpretations and recommendations.
- Never claim verification, testing or completeness that has not been established. Disclose blockers, missing data and decisions made without explicit guidance.
- Favor simplicity, failure isolation, graceful degradation, recovery and minimal distributed complexity. Evaluate alternatives and trade-offs.
- Use clear technical diagrams and charts where they improve understanding.
- Keep public research vendor-neutral and industry-independent. Do not publish confidential information, proprietary architecture or private business context.
- Verify repository state before changes. Obtain owner approval for significant decisions, new repository structures, subsequent research activities, experiments, implementation and upstream contributions.
- Maintain this plan as a living document. Update activity status and scope as approved decisions and verified findings warrant.

See [visualization guidelines](visualization-guidelines.md) for project-wide report and graphic conventions.
