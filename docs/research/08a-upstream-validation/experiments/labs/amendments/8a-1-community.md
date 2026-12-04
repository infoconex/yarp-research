# 8A.1 — Portable Docker amendment (proposed)

**NOT ACCEPTED; execution paused.** Owner approved design direction [f6e369e4267b9fcc521d1955bf522bb63cf14d10](https://github.com/infoconex/yarp-research/commit/f6e369e4267b9fcc521d1955bf522bb63cf14d10) but not the final details. Previously accepted and resumed under earlier contract at 77bcbfc665435d1915413d95bbb0023ae2149837; paused by owner decision. Prior stage 1 probe and acquisition evidence unchanged; exact SDK execution and actual YARP builds/tests NOT RUN.

Read [common community delta](community-contract.md) together with [prior package proposal at e3b0d6bc4108b5f9fceacd9c5ef5c0c3603a9905](https://github.com/infoconex/yarp-research/blob/e3b0d6bc4108b5f9fceacd9c5ef5c0c3603a9905/docs/research/08a-upstream-validation/experiments/labs/amendments/8a-1.md), [original accepted spec](https://github.com/infoconex/yarp-research/blob/f10f04cc715b5a4b0db77db598da924c522473db/docs/research/08a-upstream-validation/8a-1-passive-health.md) and original common method. Only explicit environment/workflow delta changes; original scientific criteria control. For 8A.2 acceptance must cover the previous proposed 2 CPU/4 GiB profile as well as the new delta; no earlier acceptance implied.

## Retained constraints

- Native AMD64, 2 CPUs / 4 GiB / no extra swap / 256 pids / >=25 GiB free, serial phases and packages. Record actual host/OS/kernel/image identity and runtime binding. Generic OS BuildKit bootstrap exception and connected egress relaxation are explicitly proposed as in common delta; no uncapped SDK or YARP build.
- Exact original stable/main refs, four lane SDK/runtime versions, TFMs, native runners and released package 2.3.0 remain unchanged; five SHA-512 pinned archives acquired automatically. No substitutions.
- PH01–PH15; seed 3083; three fresh repetitions per applicable deterministic row/lane; 5s gates, 30s scenario caps, one infrastructure retry only; 90 min total; 40/30/20 min restore-build/deterministic/functional; <=1,000 requests/lane; max 4 in-flight; <=200 MiB compressed evidence.
- Preserve named controls, PH07 fallback, virtual time schedules, timer IDs/queued callbacks, active/passive and strict/panic cases, separate hypotheses and exact original acceptance rules.
- Preserve historical preflight and NOT RUN evidence. New evidence per run, exact commands, source and toolchain hashes, graph, raw logs, event traces, assertions and checksums. No production source modifications, new cases, fixes or upstream activity.

## Implementation handoff

Once accepted and explicitly resumed, the package owner implements a real package-owned Compose prepare/runner entry point in `docs/research/08a-upstream-validation/experiments/passive-health/`, building on [shared infrastructure](../community/README.md). Current package entry point only runs the infrastructure probe; **it does not execute YARP**. Replace the infrastructure-only command with exact approved runner, staged connected preparation, controlled resource/timing limits and offline execution; do not build product in BuildKit. Ensure standalone clean-checkout user instructions, cache validation, failures and durable evidence. Run original controls only after qualification. No owner-specific file paths/SDK install required. Keep central common infrastructure and other packages unchanged.

## Separate approvals

- [ ] Revised foundation validated locally and accepted.
- [ ] Owner accepts this amendment plus common delta (and for 8A.2 previous proposed profile) at exact revision.
- [ ] Owner explicitly resumes this package; serial engine available.
- [ ] Actual SDK/restore/build/resource/runner/control qualification successful.
- [ ] Original approved experiments executed and results separately accepted.

No experimental assertions executed or claimed by this amendment. All previous evidence unchanged.
