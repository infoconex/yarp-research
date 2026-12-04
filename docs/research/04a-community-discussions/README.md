# Activity 4A — GitHub Community Discussions Assessment

**OPEN — complete returned-corpus inventory and per-thread screening; bounded engineering assessment, awaiting owner disposition of remaining depth limitation.** 2026-12-04 UTC. Authorized [2d995560](https://github.com/infoconex/yarp-research/commit/2d995560b0fd1ea23ee689c5d89b3ca584635e68); [controlling prompt](../../coordination/prompts/4a.md).

All 352 API-visible discussions, five categories, 530 comments, 780 replies and 337 marked answers retrieved and reconciled; independent category/state/answer filters match, no inventory drift observed. Replaced all 54 misdecoded records directly. No further owner data collection needed. Not an atomic snapshot or claim about invisible/deleted content.

**352/352 per-thread dispositions** with topic, paraphrase, evidence and linked work; 98 narrative-level (42 category/priority and 56 additional focused narrative review), 254 excerpt-screened (body/answer and selected reply excerpts; not full-chain narrative review). Every response message additionally included in automated late-correction/scope/resolution keyword scan; not equivalent to substantive reading. All Ideas, Show and tell, and unanswered threads narrative-reviewed. No claim of exhaustive full-depth review.

![Coverage summary](assets/coverage.svg)

## Main findings

- Stable 2.3.0 defaults to HealthyOrPanic; HealthyAndUnknown filters unhealthy but allows Unknown. A separate final random fallback when multiple destinations remain is intentional (#196). Strict readiness and isolation require explicit invariants.
- Declarative rate-limiter creation requested; routes name registered framework policies (#2684/#609). Per-client fairness and destination capacity protection are different controls; no global coordinator established.
- Explicit extension demand (#1935/#2633); host-registered middleware, transforms, policies and handlers preferred to a fork or speculative plugin marketplace.
- Configuration composition and incremental updates need a host/provider contract (#2182/#2566/#1572); route preview prototype (#880), health reporting (#1124/#1870), YARPad candidate with pinned source inspection (#3034), and drain completion (#2869/#2942) complement management feasibility.
- Body streaming and inspection remain custom; early backend rejection/502 (#2968/#1501), cancellation/partial responses and workload reports are bounded leads, not new reproductions. Accepted validation remains controlling.
- Historical response rates strong but creation volume declined; 2026 has only three discussions. Neither support SLA nor adoption inferred.

## Research files

[Coverage](coverage.md) · [Collection validation](stage2-collection-validation.md) · [Inventory](data/discussions.csv) · [Methodology](methodology.md) · [Engagement](engagement.md) · [Claims and decisions](claims.md) · [Themes](themes.md) · [Semantic review register](data/semantic-review.csv) · [Opportunities](opportunities.md) · [Reconciliation](reconciliation.md) · [Review](review.md) · [Collection scripts](scripts/README.md).

[Stage 1 validation](stage1-inventory-validation.md) and [five-thread qualification](stage2-qualification.md) record completed initial checks. Existing accepted research and Activity 8C unchanged. No software implementation, experiments, upstream communication or formal closure. Raw corpus private.
