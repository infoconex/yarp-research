# YARP Research Plan

**Owner-approved [execution simplification](coordination/8c-execution-simplification.md) (2026-12-05):** independent runs have fresh per-run bounds, no historical debits; routine diagnosed corrections/restarts within standing authority require no repeated owner or coordinator approval. Exact binding, resource isolation, fresh reviewed preflight, safety and separate science authorization retained. 8C.1 8C1-QUAL-20261205-06 active for preparation/qualification only; 8C.2/8C.3 remain unauthorized.

**Owner-approved [preparation memory reduction](coordination/8c-preparation-memory-amendment.md) (2026-12-04):** 2 CPU/2 GiB/256 PID preparation, no extra swap, for all 8C packages; 4 CPU/4 GiB qualification/science unchanged. 8C.1 2 GiB preparation succeeded; partial qualification inconclusive; 8C1-QUAL-20261205-06 standing preparation/qualification authorized. Science unauthorized.

**Owner-approved [operational timing amendment](coordination/8c-operational-timing-amendment.md) (2026-12-04):** operational phase/group/package durations are planning estimates only; cumulative time enforcement removed. Scientific timing criteria, non-time resource limits, safety controls and separate authorization gates remain. Five former 8C.1 tokens retired; 8C1-QUAL-20261205-06 active for preparation/qualification only.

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
| 4A | GitHub Community Discussions Assessment | Systematic historical and current public discussion coverage, evidence-based community demand, decisions, engineering gaps and contribution opportunities. | Complete — owner accepted, closed and integrated 2026-12-04 |
| 5 | Management web interface opportunities | Assess whether a secure, extensible web interface would provide meaningful community value before committing to development. | Complete — owner accepted |
| 6 | Native capabilities and engineering gaps | Determine what YARP supports natively, through configuration, through custom extensions or with external dependencies. | Complete — 6A–6C accepted and reconciled |
| 7 | Enterprise reliability and deployment architectures | Evaluate scalable, secure, resilient deployment designs, including resource isolation, overload protection and geographic redundancy. | Complete — 7A–7B accepted and reconciled |
| 8 | Prototypes, experiments and validation | Test critical assumptions with reproducible experiments, benchmarks, failure injection and measurable acceptance criteria. | Open — 8A and 8B accepted and reconciled; 8C1-QUAL-20261205-06 active for standing preparation/qualification; science not authorized |

Parent activities are retained. On 2026-12-03 the owner approved the refined workstreams, parallel execution strategy and autonomous bounded research authorization below. The first-wave research launches are historical; use the current workstream status and readiness gates below. Experimental execution, implementation, architectural commitments, upstream submissions and formal acceptance retain separate approval gates.

## Accepted activity baselines

Reconciled against the individual owner acceptance records and closure commits on 2026-12-03. Activities 1–7 research assessments are complete and owner accepted (6 and 7 through accepted child workstreams); Activity 8 remains open. See [verified predecessor and experiment readiness records](coordination/experiment-readiness.md). Limitations, unresolved risks and validation requirements remain open as documented. Activities 5–8 retain their parent objectives; the approved refinement below governs workstream scope and gates.

| Activity | Closure record | Closure commit |
| --- | --- | --- |
| 1 | [Upstream project health and sustainability](research/01-upstream-project-health/README.md) | [d381a24](https://github.com/infoconex/yarp-research/commit/d381a24b9526a84fb214ee0521f0366f91697c4f) |
| 2 | [Source code architecture and extension points](research/02-source-code-architecture/README.md) | [860ede3](https://github.com/infoconex/yarp-research/commit/860ede3620db68487221723edb0b066632a65d65) |
| 3 | [Open issues, pull requests and contribution opportunities](research/03-contribution-opportunities/README.md) | [13bd620](https://github.com/infoconex/yarp-research/commit/13bd620f9be3c1e50ec1027f38d7ec28549b37cb) |
| 4 | [Existing YARP ecosystem and extensions](research/04-ecosystem-research/README.md) | [4228747](https://github.com/infoconex/yarp-research/commit/4228747866d21e018e7f20a396595ae4ccd3ffea) |
| 4A | [GitHub Community Discussions Assessment](research/04a-community-discussions/README.md) | [39fda256](https://github.com/infoconex/yarp-research/commit/39fda256f78fb5d13093974f49a8edec139f19b8) |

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

Activities 2–4 below describe accepted historical scope. Activities 5–8 retain these parent objectives; the approved workstream refinement governs execution.

### Activity 2 — Source code architecture and extension points

Map the request-processing pipeline, routing, configuration, clusters, destinations, load balancing, health checks, forwarding, transforms and relevant extension interfaces. Trace representative requests through version-specific source and tests. Identify supported extension mechanisms and implementation constraints.

### Activity 3 — Open issues, pull requests and contribution opportunities

Build on the preliminary upstream assessment. Investigate selected defects and proposals, reproduce problems when appropriate, inspect existing tests and maintainer feedback, and prioritize contribution candidates. Seek approval before implementation or upstream submission.

### Activity 4 — Existing YARP ecosystem and extensions

Survey existing libraries, tools, deployment integrations and management interfaces. Evaluate maintenance, licensing, version compatibility, functionality, security and usability. Identify gaps and opportunities for reuse rather than duplicating existing solutions.

### Activity 4A — GitHub Community Discussions Assessment

Owner accepted and closed Activity 4A on 2026-12-04. [Accepted assessment 0a6ab2bceee019e0c5a738ab0bf34395f4f48351](https://github.com/infoconex/yarp-research/commit/0a6ab2bceee019e0c5a738ab0bf34395f4f48351), [formal closure 39fda256f78fb5d13093974f49a8edec139f19b8](research/04a-community-discussions/README.md). Complete API-visible corpus: 352 discussions, five categories, 530 comments, 780 nested replies and 352 narrative dispositions. [Integrated findings](coordination/consolidation.md#activity-4a--accepted-community-discussions-integration) reconcile 13 accepted predecessor assessments. Source-verified health/selection fallback, readiness and admission distinctions, configuration activation/drain observation, extension contracts, YARPad and historic route preview, HTTP/2 queuing and streaming diagnostics extend existing research without altering accepted conclusions. No new implementation, experiments, contribution submission or resource dependencies. Owned directory: `docs/research/04a-community-discussions/`.

### Activity 5 — Management web interface opportunities

Explore routes, clusters, destinations, traffic policies, dynamic configuration, validation, health, metrics, diagnostics, deployments, auditing and access control. Evaluate existing solutions first. Consider separation of management and data planes, secure administration, simplicity and extensibility. Do not commit to a product, technology stack or implementation before feasibility and scope are approved.

### Activity 6 — Native capabilities and engineering gaps

Investigate HTTP, REST and SOAP proxying; content-based routing and body inspection; efficient streaming of requests of 100 MB or more; admission control; rate and concurrency limits; backpressure; resource isolation; distributed policies; health-based routing; service discovery; authentication; authorization; and observability. Classify each capability by native support, configuration, custom extension or external dependency. Verify version-specific behavior.

### Activity 7 — Enterprise reliability and deployment architectures

Compare Windows and Linux containers, Kubernetes, Azure Local, hybrid cloud and other deployment options as appropriate. Evaluate active-active and geographic redundancy, distributed policies with local enforcement, resource isolation, failover, maintenance, recovery and network partitions. Consider scalability, reliability, security, latency, cost, operational complexity and backward compatibility.

### Activity 8 — Prototypes, experiments and validation

Define hypotheses, configurations, workloads, acceptance criteria and reproducible procedures for approved experiments. Test streaming, routing, overload protection, isolation, performance and failure scenarios where relevant. Record results and limitations, distinguishing laboratory findings from production readiness.

## Approved remaining workstreams

Owner approval recorded 2026-12-03. See [coordination index](coordination/README.md), [dependencies](coordination/dependency-matrix.md), [rules](coordination/coordination-rules.md) and [consolidation](coordination/consolidation.md). The seven first-wave research/planning chats are authorized within bounded scope when launched; 7A and 7B have later reconciliation gates. 8A.1 and 8A.2 may run independently only after explicit experiment approval. 8B follows accepted 5–7 and does not depend on unrelated upstream experiments. 8C packages require separate approved specifications and execution authorization. Owner acceptance is never inferred. Shared status is reconciled by coordination.

| Workstream | Scope | Status |
|---|---|---|
| 4A | [GitHub Community Discussions Assessment](coordination/prompts/4a.md) | CLOSED — owner accepted and integrated |
| 5 | [Management interface feasibility](coordination/prompts/5.md) | CLOSED — owner accepted |
| 6A | [Protocols, routing and streaming](coordination/prompts/6a.md) | CLOSED — owner accepted |
| 6B | [Traffic management and admission](coordination/prompts/6b.md) | CLOSED — owner accepted |
| 6C | [Runtime configuration and operations](coordination/prompts/6c.md) | CLOSED — owner accepted |
| 7A | [Deployment foundations](coordination/prompts/7a.md) | CLOSED — owner accepted; predecessor reconciliation complete |
| 7B | [Enterprise reliability and geographic architecture](coordination/prompts/7b.md) | CLOSED — owner accepted; predecessor reconciliation complete |
| 8A | [Upstream validation planning](coordination/prompts/8a.md) | CLOSED — planning and both accepted packages integrated |
| 8A.1 | [Passive health validation execution](coordination/prompts/8a-1.md) | CLOSED — owner accepted; resource release recorded |
| 8A.2 | [Cluster reassignment validation execution](coordination/prompts/8a-2.md) | CLOSED — owner accepted; 132/132 completed; resource release recorded |
| 8B | [Enterprise experiment design](coordination/prompts/8b.md) | CLOSED — owner accepted all three specifications, criteria and environment/resource deltas |
| 8C.1 | [Streaming and classification experiments](coordination/prompts/8c-1.md) | OPEN — timing simplification reviewed; 8C1-QUAL-20261205-06 ACTIVE; full qualification pending; science NOT RUN/not authorized |
| 8C.2 | [Admission and isolation experiments](coordination/prompts/8c-2.md) | Specification accepted; implementation/qualification authorization pending; resource token and separate scientific go/no-go required |
| 8C.3 | [Configuration, health and recovery experiments](coordination/prompts/8c-3.md) | Specification accepted; implementation/qualification authorization pending; resource token and separate scientific go/no-go required; R08 evidence prerequisite met; amendment separately gated |


Historical initial hold: both 8A experimental packages were suspended. The shared Docker foundation is locally validated and formally owner-accepted 2026-12-03 for infrastructure only; [foundation acceptance](research/08a-upstream-validation/experiments/labs/acceptance.md) is complete; separate accepted Docker environment amendments and explicit owner resumption are mandatory before any YARP-specific experimental work. Original experimental criteria and toolchains are unchanged.

## Research standards and governance

- Prioritize official documentation, source code, tests, releases, GitHub data and maintainer discussions.
- Verify claims against applicable YARP, .NET and dependency versions; cite source files, classes, methods and other supporting evidence where useful.
- Clearly distinguish verified facts, assumptions, hypotheses, experimental findings, interpretations and recommendations.
- Never claim verification, testing or completeness that has not been established. Disclose blockers, missing data and decisions made without explicit guidance.
- Favor simplicity, failure isolation, graceful degradation, recovery and minimal distributed complexity. Evaluate alternatives and trade-offs.
- Use clear technical diagrams and charts where they improve understanding.
- Keep public research vendor-neutral and industry-independent. Do not publish confidential information, proprietary architecture or private business context.
- Verify repository state before changes. Obtain owner approval for material scope changes, new repositories, experiments, implementation, architectural commitments, upstream contributions and formal acceptance. Apply routine in-scope recommendations autonomously under the approved workstream authorization.
- Maintain this plan and all research artifacts as living documents representing our current best evidence-supported understanding. Within assigned ownership and authorized scope, autonomously correct inaccuracies in findings, documentation, research scripts and datasets; replace defective or superseded artifacts; improve methodologies and evidence collection; consolidate documentation; remove obsolete or unnecessary intermediate artifacts; and update dependent diagrams, charts, conclusions and recommendations.
- Prefer current canonical artifacts over redundant historical copies. Use Git history where sufficient; routine corrections require no separate approval, correction register or duplicate documentation. Preserve source references and original scientific evidence where needed for reproducibility, independent verification or materially significant conclusions, including required raw results and provenance.
- Evidence-supported routine corrections to previously accepted research are permitted without reopening the activity. Material changes to accepted conclusions, scientific criteria or architectural decisions require owner review and renewed acceptance. Distinguish material revisions pending review from accepted baselines and retain exact acceptance revisions.
- Maintain existing directory ownership, expected-HEAD concurrency safeguards, security and all separate authorization gates. Continuous improvement is not authority to execute experiments, change accepted specifications, acquire resources or implement unapproved product features. See the controlling [continuous improvement and correction policy](coordination/coordination-rules.md#continuous-improvement-and-correction) (owner approved 2026-12-04), applicable to all current and future workstreams.

See [visualization guidelines](visualization-guidelines.md) for project-wide report and graphic conventions.

Historical proposal: the [proposed package Docker environment amendments](research/08a-upstream-validation/experiments/labs/amendments/README.md) are ready for separate approval. Their candidate 2 CPU / 4 GiB profiles and historical SDKs are unqualified. No experiment execution authorized by amendment preparation; accepted original resource limits remain until explicit change.

Historical hold: community lab owner decision f6e369e pauses 8A.1 (earlier contract accepted) and keeps 8A.2 suspended. [Revised portable foundation](research/08a-upstream-validation/experiments/labs/community/README.md) and [common delta](research/08a-upstream-validation/experiments/labs/amendments/community-contract.md) await local validation and exact acceptance. No experiment runs.

**Historical 8A.1 reconciliation (superseded by readiness below):** Community foundation and both amendments accepted, sequential resumption authorized at 63c6f545d8452bf6e2088bcc0b4655a7420fdc6a. [8A.1 closure](research/08a-upstream-validation/experiments/passive-health/closure.md) af939a7fa44de62f4723119f01159439b9a89c57; accepted assessment 09c70d9ba7cff4ef277bfcd615855ea14b126398. 90/90 completed, 54 pass and 36 fail, 18 baseline controls pass; #3083 reproduced on both pinned baselines and controlled stale callback behavior demonstrated. Upstream comment deferred. Recorded successful cleanup/resource release satisfies the sequential condition for 8A.2; confirm live engine idle and qualify exact package before assertions. No new resumption approval needed. 8A.2 scientific results acceptance remains separate. 8A experimental integration open; 8A planning complete. See [consolidation](coordination/consolidation.md).


**Current readiness (supersedes earlier status):** 8A.2 [closure](research/08a-upstream-validation/experiments/cluster-reassignment/closure.md) 78f2bd4c0b954234ead080c1e938f8935d337e91, assessment 50a192796847bdec0e285cc2d1be0f74cebdd802, all 132 repetitions complete, 54 PASS/78 FAIL; #1750 reproduced on both pinned baselines, functional health and balancing consequences demonstrated. 8A parent integration complete, both child closures accepted; 8B accepted at 1174e56b42f1e487ad3bb3c01d0e6b00d182fc5a, closure 4ee268fae42f3c2a08feafe8d9a926e879ae98f1. Resource release recorded, not live availability; owner approved [constrained-resource amendment](coordination/8c-constrained-resource-amendment.md): 4 CPU/4 GiB science, 2 CPU/2 GiB prepare, >=40 GiB free, serial packages, no host upgrade or configuration change. Last owner observation 7.61 GiB engine, 15.70 GiB host, 4.85 GiB free; live reserve and workload feasibility unqualified. 8C.1 accepted workload/non-time budget at 6b01035ef876a3f4136ba995cf572f1a47773fa2; timing simplification source reviewed at 9f4bb816b64fa75e78f8a7832c0f8c2e30fbdd0b; prior qualified-attempt implementation binding 906459b58d3c04f3a83326c4dd416f0365133a6c; 8C1-QUAL-20261205-06 active for standing preparation/qualification under [central reservation](coordination/resource-reservations.md). Prior failed preparation INCONCLUSIVE, 278.9211778 s historical only. Non-time caps 260 GiB/9000 attempts; qualification 16 GiB/256 attempts within caps. Duration estimates only. New complete snapshot review, fresh grant and preflight required; preparation completed 268.52 s, stable 9/9 PASS, development startup failure, full qualification INCONCLUSIVE. Science requires separate go/no-go and applicable reservation. 8C.2/8C.3 remain unauthorized. Formal results acceptance remains separate. R08 evidence prerequisite met, amendment and execution not approved. No automatic launch, fix, upstream submission or extra experiments. Preferred sequence 8C.1 -> 8C.2 -> 8C.3. See [central readiness](coordination/experiment-readiness.md) and [upstream integration](coordination/upstream-validation-reconciliation.md).
