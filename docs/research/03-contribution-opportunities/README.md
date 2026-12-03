# Activity 3 — Open issues, pull requests and contribution opportunities

**Status: Complete — owner accepted and formally closed 2026-12-03.** 2026-12-03. Owner approved structure, research sequence and prioritization. Stable YARP 2.3.0 (4154b6d1eaa0712597e3482f817b400b55268cae); upstream main 6ec4b30efe64088fc6861da0f27e5e69addc8221; Activity 1 accepted closure d381a24b9526a84fb214ee0521f0366f91697c4f.

## Executive summary
Recommend focused upstream correctness and operational contributions, not a fork or broad new core features. Current backlog: 185 open issues, 10 open PRs (3 drafts), 26 bug-labeled issues, 152 issues older than Dec 2024. All items inventoried, five original candidates directly refreshed and source/test/documentation assessed, all 10 PR discussion timelines read. Open does not mean verified defect.

- **First validation candidates:** #3083 passive health timer generation/deadline; #1750 effective cluster accounting and separate passive-health correctness hypothesis. Both stable and main show relevant source patterns. Existing destination-count balancing not implicated by cluster counter alone; separate mixed-reference paths affect passive health, RoundRobin counter identity and affinity policy inputs. These source-derived functional hypotheses merit explicit staged tests, not an assumption of observed failure.
- **Next contributions:** #1683/#1096/#1598/#2721 diagnostics (not broad replay), #2855 privacy-oriented log redaction, #2986/#1548/#1109 response rewrite designs, #2255 health metrics, #2838 documentation.
- #2291 structured direct-forwarder transforms already described in current docs; do not duplicate. #3060 overlaps open #3073. #275 Autofac portion already merged #3063. Existing PR collaboration preferable to duplication.
- Maintainer interest varies; published guide favors narrow fixes and extensibility. Merged is not released. Main 140 ahead / 2 behind stable tag; public release gap remains.
- Broad body routing, admission, distributed health, recovery, management, TLS and deployment topics require further extension/architecture assessment; do not start implementation.
- No independent defect reproduction, tests, code or upstream communication. See limitations before acceptance.

## Report
- [Backlog assessment](backlog-assessment.md)
- [Passive health scheduling #3083](candidates/3083-passive-health-reactivation.md)
- [Cluster reassignment #1750](candidates/1750-cluster-reassignment.md)
- [Response header rewrites #2986](candidates/2986-response-header-rewrites.md)
- [Performance diagnostics #1096](candidates/1096-performance-diagnostics.md)
- [Request replay #2721](candidates/2721-request-stream-replay.md)
- [Additional candidates and bug-label triage](candidates/additional-opportunities.md)
- [Open PRs, maintainer feedback and recent merges](pull-request-assessment.md)
- [Prioritized register](opportunity-register.md)
- [Proposed validation plans](validation-plans.md)
- [Contribution strategy and multidisciplinary review](contribution-strategy.md)
- [Evidence and limitations](evidence.md)

## Owner acceptance and formal closure

- **Decision date:** 2026-12-03.
- **Accepted assessment revision:** [973af4990218743acc617e149806830155d91d19](https://github.com/infoconex/yarp-research/commit/973af4990218743acc617e149806830155d91d19).
- **Disposition:** Approved and closed, including contribution recommendations and documented limitations.
- **Scope:** Bounded research assessment only. Source-derived hypotheses remain unverified by independent reproduction. The proposed validation plans, including V1 and V2, remain proposals, not authorizations.

Owner instruction:

> I approve the final Activity 3 assessment, contribution recommendations and documented limitations. Record acceptance, commit and verify formal closure within the Activity 3 directory only. Do not begin experiments, implementation or subsequent activities.

All assessment findings, evidence, diagrams, datasets and limitations remain preserved at the accepted revision. Historical pending-acceptance wording in supporting documents describes their preparation state; this README records the controlling closure decision. Activity 4 findings consumed by Activity 3 were preliminary at the cited research revision; reconcile the final ecosystem assessment before selecting new extension implementations.

No experiments, implementation, upstream contact, issue creation, PR submission, fork or subsequent activities are authorized by this acceptance. Each remains subject to its separate approval gate. No shared or other activity documents are changed by this closure.
