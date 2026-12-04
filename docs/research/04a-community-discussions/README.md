# Activity 4A — GitHub Community Discussions Assessment

**CLOSED — owner accepted and formally closed 2026-12-04.** 2026-12-04 UTC. Authorized [2d995560](https://github.com/infoconex/yarp-research/commit/2d995560b0fd1ea23ee689c5d89b3ca584635e68); [controlling prompt](../../coordination/prompts/4a.md).

All 352 API-visible discussions, five categories, 530 comments, 780 replies and 337 marked answers retrieved and reconciled; independent category/state/answer filters match, no inventory drift observed. Replaced all 54 misdecoded records directly. No further owner data collection needed. Not an atomic snapshot or claim about invisible/deleted content.

**352/352 narrative-level per-thread assessments**, including all categories, states and relevant response-chain prose. Completed remaining 254 previously excerpt-screened threads (948 comment/reply records), corrected dispositions directly, and reconciled exact inventory IDs. Embedded code/logs/screenshots and unrelated external links are not comprehensively audited; material claims checked against pinned source, selected tests/docs and issue metadata. No test execution or independent human peer review.

![Coverage summary](assets/coverage.svg)

## Main findings

- Stable 2.3.0 defaults to HealthyOrPanic; HealthyAndUnknown filters unhealthy but allows Unknown. A separate final random fallback when multiple destinations remain is intentional (#196). Strict readiness and isolation require explicit invariants.
- Declarative rate-limiter creation requested; routes name registered framework policies (#2684/#609). Per-client fairness and destination capacity protection are different controls; no global coordinator established.
- Explicit extension demand (#1935/#2633); host-registered middleware, transforms, policies and handlers preferred to a fork or speculative plugin marketplace.
- Configuration composition and incremental updates need a host/provider contract (#2182/#2566/#1572); route preview prototype (#880), health reporting (#1124/#1870), YARPad candidate with pinned source inspection (#3034), and drain completion (#2869/#2942) complement management feasibility.
- Body streaming and inspection remain custom; early backend rejection/502 (#2968/#1501), cancellation/partial responses and workload reports are bounded leads, not new reproductions. Accepted validation remains controlling.
- Historical response rates strong but creation volume declined; 2026 has only three discussions. Neither support SLA nor adoption inferred.

- Full-chain review additionally verifies request-transform short circuit (historical restriction superseded), initial-probe completion versus readiness, old-snapshot notification, HTTP/2 stream queuing/custom-client defaults, and destination-level affinity. See claims and themes.
- First substantive-response coding: 330/352, median 4.69 hours among qualifying threads; analytical judgment, not solution rate or verified historical maintainer SLA.

## Research files

[Coverage](coverage.md) · [Collection validation](stage2-collection-validation.md) · [Inventory](data/discussions.csv) · [Methodology](methodology.md) · [Engagement](engagement.md) · [Claims and decisions](claims.md) · [Themes](themes.md) · [Semantic review register](data/semantic-review.csv) · [Opportunities](opportunities.md) · [Reconciliation](reconciliation.md) · [Review](review.md) · [Collection scripts](scripts/README.md).

[Stage 1 validation](stage1-inventory-validation.md) and [five-thread qualification](stage2-qualification.md) record completed initial checks. Existing accepted research and Activity 8C unchanged. No software implementation, experiments or upstream communication. Raw corpus private.

## Owner acceptance and formal closure

- **Decision date:** 2026-12-04 (Pacific).
- **Accepted assessment revision:** [0a6ab2bceee019e0c5a738ab0bf34395f4f48351](https://github.com/infoconex/yarp-research/commit/0a6ab2bceee019e0c5a738ab0bf34395f4f48351).
- **Disposition:** Approved and formally closed, including findings, contribution recommendations, reconciliation and documented limitations.
- **Owner instruction:** “I approve” — explicit acceptance in the Activity 4A chat immediately following the clarification that acceptance applies to the final assessment here and closure precedes the coordinator handoff.
- **Scope:** Documentary assessment only; no implementation, experiments, production adoption, upstream submissions or subsequent activities authorized. All accepted predecessor records and resource restrictions unchanged. No independent human review, comprehensive security audit, test execution, or verified historical maintainer authority is claimed. Raw corpus remains private; no evidence deleted or republished.
- **Central integration:** Pending coordinator handoff. Proposed deltas in [reconciliation.md](reconciliation.md) and [opportunities.md](opportunities.md) are inputs for coordination, not changes to accepted predecessor decisions or experiment specifications.
