# 8A-2 — Community entry point

**Infrastructure only; experiment paused and harness not implemented.** From this directory:

```sh
docker compose up --build --force-recreate --exit-code-from prepare prepare
docker compose up --no-build --force-recreate --exit-code-from runner runner
docker compose cp runner:/evidence/. ./community-results/
```

These commands qualify the shared SDK/runtime foundation, not YARP assertions. See [shared instructions](../labs/community/README.md), [proposed community contract](../labs/amendments/community-contract.md) and [package amendment](../labs/amendments/8a-2-community.md). Stop after failed preparation. After owner acceptance and explicit resumption, the package chat must implement actual package-specific prepare/runner commands, source and dependency lock qualification, exact scenario harness and evidence enforcement before documenting any experimental execution. Do not execute YARP under this entry point yet. Historical evidence unchanged.
