# Investigation baseline and governance

Snapshot: 2026-12-03. Owner approved the Activity 2 artifact structure, execution sequence and visualization approach after the read-only initiation.

| Reference | Verified value |
| --- | --- |
| Research initial main | d381a24b9526a84fb214ee0521f0366f91697c4f |
| Upstream stable tag | v2.3.0 — 4154b6d1eaa0712597e3482f817b400b55268cae |
| Upstream development main | 6ec4b30efe64088fc6861da0f27e5e69addc8221 |
| Latest GitHub release | 2.3.0, published 2025-02-27 |
| Development build configuration | 3.0.0-preview.1; not evidence of a released preview |

Sources: [stable release](https://github.com/dotnet/yarp/releases/tag/v2.3.0), [stable tree](https://github.com/dotnet/yarp/tree/4154b6d1eaa0712597e3482f817b400b55268cae), [development tree](https://github.com/dotnet/yarp/tree/6ec4b30efe64088fc6861da0f27e5e69addc8221), [accepted Activity 1](https://github.com/infoconex/yarp-research/tree/d381a24b9526a84fb214ee0521f0366f91697c4f/docs/research/01-upstream-project-health). Research and upstream branch heads and stable tag checked using GitHub API at initiation and execution start.

Activity 1 recommends conditional, extension-first investment, not production approval. Release delays, concentrated ownership, unreleased changes, security/dependency review, stream replay and workload-specific risks remain. Its accepted recommendations and limitations remain unchanged. The root README, research plan, visualization guidelines and all Activity 1 narrative documents were consulted; no shared files changed.

Unless otherwise indicated, source references and findings in this directory are pinned to the stable commit above. Main comparisons are explicitly identified. Current documentation may describe newer functionality; stable source takes precedence. Evidence categories: **source-verified** (read implementation or contract), **test evidence** (read upstream test source, not execution), **inference** (consequences reasoned from code), **hypothesis** (requires validation), **recommendation** (engineering judgment).

Research only. No build, test execution, experiments, extensions, upstream issues/PRs or subsequent activities authorized. Parallel Activities 3 and 4 may update main independently; all Activity 2 writes stay in this directory, use current tree and non-force guarded ref updates, and are verified after commit.

## Closure

Owner accepted the bounded assessment on 2026-12-03; Activity 2 is formally closed. See [owner acceptance and formal closure](README.md#owner-acceptance-and-formal-closure). All implementation, experiment and subsequent activity approval gates remain separate.
