# Prioritized contribution opportunity register

Priority is recommended sequencing for validation/design, not defect severity or probability of merge. High value means broad correctness/reliability/privacy or substantial operational clarity; medium value means narrower scenarios. Low effort implies documentation or limited code/tests; moderate means localized design/concurrency/compatibility work; high means cross-layer behavior and substantial testing. Evidence levels: report/discussion, source-corroborated pattern, or independently reproduced (none here). Acceptance outlook uses published maintainer signal, scope and review burden, not statistical probabilities. PR collaboration ranks separately from new work.

![Contribution disposition](assets/contribution-path.svg)

| Rank | Candidate | Value | Complexity | Evidence | Maintainer/acceptance | Delivery and burden |
|---:|---|---|---|---|---|---|
| 1 | Passive health scheduling (3083) | High | Moderate | Source corroborated | No reply; Plausible; uncertain | Core regression/fix; Low–moderate |
| 2 | Effective cluster accounting and passive health (1750) | High | Moderate–high | Source corroborated; health effect hypothesis | Historical triage; Plausible if split | Core regression/fix; Moderate |
| 3 | Forwarding diagnostic clarity (1683;2721;1598;1096) | High | Low–moderate | Source + maintainer | Explicit historical interest; Plausible | Docs/test/narrow diagnostic; Low |
| 4 | Outbound URL log redaction (2855) | High | Moderate | Source + maintainer | Conditional interest; Plausible with compatibility | Core privacy design; Low–moderate |
| 5 | Cookie and redirect rewrites (2986;1548;1109) | Medium–high | Moderate | Feature gap + maintainer | Conditional interest; Design dependent | Sample/extension or core; Moderate |
| 6 | Health transition metrics (2255) | Medium–high | Moderate | Source screen + discussion | Explicit priority request; Design dependent | Instrumentation/extension; Moderate |
| 7 | Service discovery docs (2838) | Medium | Low | Discussion + docs | Explicit docs suggestion; Plausible | Docs/example; Low |
| 8 | Existing PR collaboration (3073;3040;3057;3058) | Varies | Varies | Open PR/changed files | Mixed; Uncertain | Review/test existing work; Low if narrow |
| 9 | Add absent body safely (2867) | Medium | Moderate–high | Source + discussion | Conditional interest; Design dependent | Docs/extension first; Moderate |
| 10 | Informer reliability (2364;1932;1736) | High conditional | High | Reports + source hypothesis | Limited; related merged fix; Uncertain | Reassess/validation first; Moderate–high |
| 11 | Strict deployment validation (797) | Medium–high | Moderate | Source + conflicting discussion | Mixed; Core change risky | Optional validator/extension; Moderate |
| 12 | Admission, warmup, body routing, shared health/drain (393;394;470;210;2405;2225) | High conditional | High | Proposals + platform docs | Extension favored for body routing; Extension route | Independent extension; Moderate–high |
| 13 | Already covered/overlapping work (2291;275;3060) | Low incremental | Low | Docs or existing PR | Existing work; Avoid duplication | Defer/monitor; Low |
| 14 | General automatic retry/replay (2721;56) | High conditional | High | Guard + reports | Mixed; low urgency; Uncertain | Defer replay design; High |

[Full qualitative register](data/opportunity-assessments.csv) includes reproducibility and validation-plan mapping. Backward compatibility and security gates:
- #3083: preserve unchanged-state behavior, active scheduler, disposal and race handling; no public API change expected.
- #1750: retain route semantics, snapshot consistency and endpoint authorization; verify passive policy, RoundRobin state and session affinity separately.
- Diagnostics: preserve error classification and status, avoid breaking consumers of messages/tags, never expose bodies or secrets.
- #2855: protect secrets by default or explicitly agreed policy; preserve useful log structure and documented opt-out if needed; no claim of vulnerability.
- #2986: opt-in, header parsing and redirect/cookie security matrix.
- #2255: additive metrics, bounded cardinality and cost; no raw URLs/customer identifiers.
- #2838: documented factory behavior and service-discovery semantics, avoid enabling redirects/cookies or unsafe default client.
- Existing PRs: respect author scope and approval; targeted compatibility/CI review.
- #2867: preserve synchronization and default streaming, bounded body generation.
- Controller: prove no missed/duplicated events or unhealthy config replacement; platform and cert security.
- Optional config validation and admission extensions: do not change deliberately permitted states or bypass host auth; define limits/recovery, no distributed guarantees.

Recommended first owner-approved experiment package: V1 and V2 only (V2 explicitly staged: accounting, passive health, RoundRobin, then affinity contract). Documentation/privacy/metrics can be independently authorized later. General replay and broader distributed behavior remain separate research.