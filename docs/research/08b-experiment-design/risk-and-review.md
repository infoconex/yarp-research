# Risks, limitations and multidisciplinary review

| Risk | Severity | Treatment |
|---|---|---|
| Early read locks cap, malformed prefix or privilege bypass | High | S02/S03 pre-read guard, exact replay, final auth, fail closed |
| Full buffering or misleading resource claim | High | S04 paired slope and actual cgroups; no production extrapolation |
| Late malformed/ambiguous effect | High | S06 ledger/no replay; full validation at sink |
| Logical clusters mistaken for isolation | High | A02 equal budgets, processes/cgroups; shared engine remains |
| Count/expiry mistaken for active slot reclaim | High | A03/A04 disjoint generation rights; static first |
| Failover amplification, hidden rejection denominator | High | A05 offered counts, explicit rejects/retry budget |
| False applied ACK, partial activation | High | R01/R02 observed state/quarantine |
| Premature passive reactivation | High | R03 independent eligibility, no fix claim |
| Pending reassignment | High | R08 gate, core avoids it |
| Stale discovery/identity/revoked config | High | R04/R06 expiry, trust, revocation precedence |
| Missing drain ACK/duplicate work | High | R05 generation fence or unknown, forced vs graceful |
| SDK/dependency drift | High | Exact direct pins, lock/identity qualification, no silent substitutions |
| Engine pressure, egress or evidence loss | High | Resource token, caps, internal bridge delta, hash export |
| Variant combinatorics or workload exceeds caps | Medium-high | Exact pre-registration and feasibility gate; amend explicitly |
| Sparse repetitions and synthetic workloads | Medium-high | Report N/worst run; no incident-frequency or production SLA |
| UI/controller/geo claims overextended | Medium | R09/R10/A07 extended separate scope and pins |

## Integrated analytical review (not independent human reviewers)
Architecture: configured endpoints first, direct comparator extended; local safety and static rights before distributed complexity. .NET: actual runtime binding, first-read lock and size-only reload. Networking: per-leg protocol and TLS, reset vs status, slow consumers; app partition not actual network outage. Infrastructure: equal aggregate quotas and explicit host reserve; no shared-engine parallel execution. Kubernetes: real watch, placement, HPA, node loss and Windows/hybrid support cannot be inferred from Compose. Distributed systems: safety vs availability, no reclaim solely by expiry, fencing and unknown rights, synthetic authority not consensus. Security: selected endpoint and admin default deny, validated identity/egress, redaction and no secrets, internal bridge and preparation egress explicit. SRE: health/admission/eligibility distinct, deliberate panic, drain, expiry and controlled recovery. Performance: paired runs, open-loop denominator, memory slope, missed arrivals and instrumentation overhead. Maintenance/operations: verified runtime revisions, audit and cache, no silent graph changes, scoped teardown/evidence retention.

Autonomous choices: package structure, case group tiers, historical pins, synthetic workload, proposed thresholds and budgets, separate container profile and bridge delta, static/synthetic authority rather than product, serial order, no rerun of 8A.1, optional physical infrastructure. All criteria and profile await explicit owner acceptance. No installation, builds, harness, tests, benchmark, failure injection, live host check, exhaustive source/link audit or independent human review. Some lengthy accepted predecessor reports were sampled/tool-truncated. Full dependency lock, exact subcase enumeration, host capacity, measured cost and experimental feasibility await qualification; SVG authored/structural checks only, no independent visual renderer. No production readiness or external spend. Final audit adds explicit late-discriminator authority boundary, protected-demand success denominator and independent health-barrier limitation. These proposed criteria require owner acceptance; no executed result.