# Incremental YARP release exploration

This branch contains the results of six independent experiments. The work explores a community-operated candidate pipeline for upstream YARP source. All experiments keep publication disabled.

| Experiment | Finding |
|---|---|
| [EXP-01](exp-01/results.md) | Official 2.3.0 source built and scoped tests passed. |
| [EXP-02](exp-02/results.md) | Pinned 3.0 development source built and scoped tests passed. |
| [EXP-03](exp-03/results.md) | A separately named package loaded in a small consumer compiled against 2.3.0. |
| [EXP-04](exp-04/results.md) | Version metadata was set and a packaged proxy forwarded HTTP. |
| [EXP-05](exp-05/results.md) | A local Linux container forwarded HTTP. |
| [EXP-06](exp-06/results.md) | The combined candidate pipeline passed and excluded a duplicate symbols package. |

## Run a candidate

Follow [EXP-06](exp-06/README.md). The script produces a local package and manifest and builds a local container image. CI discards temporary outputs after printing the manifest.

## Open decisions

- Verify signing and choose an independent publisher identity.
- Resolve symbols and investigate reproducible builds.
- Define support, security scanning and servicing ownership.
- Decide whether to authorize a public preview and the publishing workflow.

No experiment changes `main`. Integration into `main` and public distribution remain owner decisions.
