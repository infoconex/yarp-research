# Activity 4A — GitHub Community Discussions Assessment

**OPEN — corpus collection complete; substantive engineering assessment in progress.** 2026-12-04 UTC. Authorized [2d995560](https://github.com/infoconex/yarp-research/commit/2d995560b0fd1ea23ee689c5d89b3ca584635e68); [controlling prompt](../../coordination/prompts/4a.md).

All 352 API-visible discussions, five categories, 530 comments, 780 replies and 337 marked answers retrieved and reconciled; independent category/state/answer filters match, no inventory drift observed. Replaced all 54 misdecoded records using corrected API collection. No additional owner collection needed. Not an atomic snapshot or claim about invisible/deleted content. 42 unique threads now have an explicit narrative disposition (all Ideas, Show and tell, unanswered, and seven extension/routing threads); 310 lack comparable per-thread review. No full-corpus substantive review claim yet.

![Coverage summary](assets/coverage.svg)

## Emerging findings

- Health selection defaults to panic fallback when all unhealthy; HealthyAndUnknown filters unhealthy, but still allows unknown startup state (#2709/#1144); pinned source and tests inspected.
- Declarative rate-limiter creation requested; native route references named policy (#2684); source verified.
- Explicit plugin/handler, route-specific module and aggregation demand (#1935/#2633), not evidence of marketplace demand.
- Configuration composition and incremental updates need a host/provider contract (#2182/#2566/#1572); verified historical route-preview prototype (#880), health reporting (#1124/#1870), YARPad candidate with pinned source inspection (#3034), and drain completion (#2869/#2942) complement management feasibility.
- Early backend rejection/502 (#2968/#1501) and workload reports remain leads, not new reproductions.
- Historical response rates are strong but creation volume has declined; 2026 has just three discussions. No adoption or SLA inference.

## Research files

[Coverage](coverage.md) · [Collection validation](stage2-collection-validation.md) · [Inventory](data/discussions.csv) · [Methodology](methodology.md) · [Engagement](engagement.md) · [Claims and decisions](claims.md) · [Themes](themes.md) · [Semantic review register](data/semantic-review.csv) · [Opportunities](opportunities.md) · [Reconciliation](reconciliation.md) · [Review](review.md) · [Collection scripts](scripts/README.md).

[Stage 1 validation](stage1-inventory-validation.md) and [five-thread qualification](stage2-qualification.md) record the completed initial checks. Existing accepted research and Activity 8C unchanged. No software implementation, experiments, upstream communication or formal closure. All routine corrections apply in place; only material accepted-result changes require separate disposition. Raw corpus private.
