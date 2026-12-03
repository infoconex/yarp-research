# Activity 8A — Upstream correctness validation planning

**Status: Activity 8A planning complete — owner accepted and formally closed 2026-12-03. Both 8A.1 and 8A.2 explicitly authorized for separate execution chats, subject to their approved specifications and preflight gates. No reproduction, build, installation, code, test, benchmark or fix performed in Activity 8A planning.** Assessment date 2026-12-03.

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
- [x] Owner accepts planning revision and explicitly approves 8A.1 environment, scope and criteria.
- [x] Owner accepts planning revision and explicitly approves 8A.2 environment, scope and criteria.
- [ ] Each execution chat independently validates environment/SDK/artifact hashes and current overlap; stops if unavailable or approval missing.

Only the planning directory is owned here. Execution artifacts belong in experiments/passive-health/ or experiments/cluster-reassignment/ in the separately authorized execution chats. Use [8A.1 execution prompt](../../coordination/prompts/8a-1.md) and [8A.2 execution prompt](../../coordination/prompts/8a-2.md). No dependency between packages; 8B independent. Coordinator owns shared status/closure. Findings feed 6C/7B/8C.3 as bounded evidence only after execution and acceptance. Do not infer production readiness or authorize fixes/submissions. Unresolved contract questions and environment availability recorded in each plan.

## Owner acceptance, execution authorization and formal planning closure

- **Decision date:** 2026-12-03.
- **Accepted planning revision:** [f10f04cc715b5a4b0db77db598da924c522473db](https://github.com/infoconex/yarp-research/commit/f10f04cc715b5a4b0db77db598da924c522473db).
- **Disposition:** Activity 8A planning accepted and formally closed, including both specifications, environments, acceptance criteria and documented limitations.
- **8A.1:** Explicitly authorized for separate execution under the accepted passive-health specification, common protocol and resource/stop limits.
- **8A.2:** Explicitly authorized for separate execution under the accepted cluster-reassignment specification, common protocol and resource/stop limits.
- **Execution status:** Both authorized, not started by this closure. Each execution chat must verify this controlling record, exact accepted revision, artifact identity, environment and upstream overlap before writing or running its approved harness. Material substitutions or scope changes require separate owner approval. The packages may run independently with resource isolation.

Owner instruction:

> I accept the Activity 8A planning assessment at commit f10f04cc715b5a4b0db77db598da924c522473db, including the specifications, environments, acceptance criteria and limitations. I explicitly authorize separate execution chats for both 8A.1 and 8A.2. Record acceptance and authorization, commit and verify formal planning closure. Do not execute experiments in this chat.

This record controls historical pending-approval wording in the preserved planning specifications. Acceptance does not establish defect reproduction or resolve limitations. No production implementation, fix design, upstream contact/submission, architecture commitment, or formal acceptance of experimental results is authorized. Shared status reconciliation remains with central coordination. No experiment execution or changes to experiment directories are part of this closure.

