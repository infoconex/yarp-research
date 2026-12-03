# Current backlog inventory

Snapshot 2026-12-03. Upstream main baseline 6ec4b30efe64088fc6861da0f27e5e69addc8221. GitHub lists 185 open issues and 10 open PRs; 3 PRs are drafts. Three issue collection pages returned 100, 95, 0 records (includes PRs). Unique IDs reconcile with separate search counts. 41 repository labels. 152 issues predate 2024-12-01. This agrees with Activity 1's counts; age and label are not severity or defect confirmation.

## First-pass topical screen

![Open issue categories](assets/backlog-categories.svg)

Every issue title screened with ordered regex rules; first match wins, not a semantic classification. Rules in order: health/load balancing: health|load balanc|round robin|slow start|warm.up|draining|weight cluster|affinity|iphash; kubernetes/deployment: kubernetes|ingress|helm|operator.framework|container|docker|aspire|service mesh|dapr|project tye; security/identity: certificat|authorization|authenticat|ssl|tls|whitelist|harden|sni|sensible data; observability/performance: telemetry|metrics|logging|diagnos|perf|benchmark|cpu|trace|dashboard|logger; streaming/forwarding: stream|websocket|grpc|http2|http3|http/|forwarder|retry|payload|body|request.*cancel|shutdown|transport|connection|dns|data rate|fastcgi|tunnel; configuration/routing/transforms: route|routing|config|transform|header|cookie|redirect|queryparam|cluster|path|proxy_redirect|%2f; documentation/examples: doc|sample|guide|faq|how to|howto; overload/resource isolation: throttl|queue|limit|overload. Unmatched titles require manual review. Counts are mutually exclusive; overlapping concerns are expected. No claim that the body of every report was validated.

| Category | Issues |
|---|---:|
| health/load balancing | 25 |
| kubernetes/deployment | 33 |
| other/manual review | 31 |
| streaming/forwarding | 29 |
| configuration/routing/transforms | 40 |
| security/identity | 10 |
| observability/performance | 7 |
| documentation/examples | 8 |
| overload/resource isolation | 2 |

## Labels (nonexclusive)

| Label | Open issues |
|---|---:|
| Type: Idea | 90 |
| Type: Bug | 26 |
| Type: Documentation | 24 |
| Kubernetes Ingress Controller | 22 |
| Type: Enhancement | 15 |
| help wanted | 14 |
| User Story | 8 |
| Type: Feedback | 7 |
| Type: Tracking | 6 |
| Container | 5 |
| Type: Task | 4 |
| External: AspNetCore | 4 |
| single_exe | 4 |
| tenet-performance | 4 |
| Priority:1 | 4 |
| samsp_list | 3 |
| Operator Framework | 3 |
| Deployment cookbook | 3 |
| needs-author-action | 2 |
| Needs design | 2 |
| Priority:2 | 2 |
| Type: Question | 1 |
| External: Runtime | 1 |
| Partner Blocking: Island Gateway | 1 |
| sample-needed | 1 |
| Service Fabric integration | 1 |
| Type: Discussion | 1 |
| ASP.NET Schedule | 1 |
| Priority:0 | 1 |

## Milestones and releases

Direct milestones endpoint rejected. Initial shorthand search "3.0" returned zero because exact milestone title is "YARP 3.0"; corrected using issue/PR metadata and exact-title searches (incomplete_results=false). Milestone #29 has 4 open (3 issues: #3060, #2997, #2821; 1 PR: #3073) and 80 closed (12 issues, 68 PRs, not all necessarily merged); no due date. Five distinct milestone records observed across open issues/PRs: YARP 3.0, Backlog, Container Milestone 1, YARP 3.x, v.Next. See [milestones.csv](data/milestones.csv). Not complete historical milestone inventory. Stable 2.3.0 remains newest listed GitHub release (2025-02-27). Distinguish merged source from release availability.

## Datasets

- [All open issues](data/open-issues.csv)
- [All open PRs](data/open-pull-requests.csv)
- [Milestone query results](data/milestones.csv)

Source: [open issue collection](https://api.github.com/repos/dotnet/yarp/issues?state=open&per_page=100), [open PR collection](https://api.github.com/repos/dotnet/yarp/pulls?state=open&per_page=100), [labels](https://api.github.com/repos/dotnet/yarp/labels), [search](https://github.com/dotnet/yarp/issues?q=is%3Aissue+is%3Aopen). Live pagination is not transactional; reconcile counts, do not infer historical transitions. No experiments.

## Detailed screening

All titles and labels inventoried; all 26 bug-labeled report body excerpts inspected; selected related issue bodies/comments examined. [Additional opportunities](candidates/additional-opportunities.md) accounts for all 26 bug-labeled reports and other priority areas. No claim of complete semantic review of 185 full comment threads. [PR assessment](pull-request-assessment.md) covers all 10 open PRs. [Contribution register](opportunity-register.md) is qualitative, separate from title categories.
