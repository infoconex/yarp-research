# Activity 8A — Upstream correctness validation planning

**Status: planning ready for owner review; execution NOT authorized; no reproduction, build, installation, code, test, benchmark or fix performed.** Assessment date 2026-12-03.

Two independently executable packages:
- [8A.1 — Passive health reactivation](8a-1-passive-health.md), A3-V1 / A2-V6, [#3083](https://github.com/dotnet/yarp/issues/3083).
- [8A.2 — Cluster reassignment](8a-2-cluster-reassignment.md), A3-V2 / A2-V7, [#1750](https://github.com/dotnet/yarp/issues/1750).

[Baseline, evidence, common protocol and review](baseline-and-method.md) applies independently to each; [8A.1 traceability](data/passive-health.csv) and [8A.2 traceability](data/cluster-reassignment.csv) are planned assertions, not results. Each specification includes its own objective, controls, evidence and acceptance gate.

## Findings
Both upstream issues remain open. Latest non-prerelease GitHub release v2.3.0 and upstream main match approved commits. #3083 reporter supplies reproduction and timing; source corroborates duplicate one-shot timer registration and stale callback risk. Existing TestTimeProvider advances time separately from callback delivery. #1750 original report concerns counters/logging; source also suggests effective-cluster mismatches in health, RoundRobin, affinity. Auth is a host endpoint boundary, not automatically reapplied by proxy feature replacement. Draft #3040 overlaps passive recording, not a proven fix; its reassignment tests inspected use route+cluster. See separate hypotheses, not a combined confirmed defect.

## Review and approval
- [x] Accepted A1–4 closure records and ancestry checked; stable/main refs and issue/PR status refreshed.
- [x] Separate scenarios, negative controls, assertions, resource caps, stop conditions, traceability and SVGs specified.
- [x] Reproduction distinguished from design; no production or upstream action.
- [ ] Owner accepts planning revision and explicitly approves 8A.1 environment, scope and criteria.
- [ ] Owner accepts planning revision and explicitly approves 8A.2 environment, scope and criteria.
- [ ] Each execution chat independently validates environment/SDK/artifact hashes and current overlap; stops if unavailable or approval missing.

Only the planning directory is owned here. Execution artifacts belong in experiments/passive-health/ or experiments/cluster-reassignment/ after separate approval. Use [8A.1 execution prompt](../../coordination/prompts/8a-1.md) and [8A.2 execution prompt](../../coordination/prompts/8a-2.md). No dependency between packages; 8B independent. Coordinator owns shared status/closure. Findings feed 6C/7B/8C.3 as bounded evidence only after execution and acceptance. Do not infer production readiness or authorize fixes/submissions. Unresolved contract questions and environment availability recorded in each plan.
