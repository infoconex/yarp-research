# Streaming lab candidate harness

**Execution disabled. Source integration incomplete.** [Current source review](static-review-03.md) and [static audit](static-audit-03.json); earlier reviews retained historically.

- C# role implementations, configured routing, streaming/fixture generation, TLS, bounds, phase barriers and transport telemetry.
- [Frozen qualification trials](qualification-trials.json), [qualification topology](compose.qualification.json), [qualification-only entry](entry.py) and [Windows host adapter](../tools/Invoke-Qualification.ps1).
- [Preparation](preparation/README.md), [orchestration](orchestration/README.md), [evidence](evidence/README.md). Some earlier subsystem notes describe prior revisions; the consolidated review controls current status.
- [Accepted workload mapping](workload-plan.json), [S02 expectations](fixtures/s02-expectations.json), [scientific schedule materializer](orchestration/plans.py). No science entrypoint; full scientific integration still required.

[Release status](release-status.json): both launch flags false. No build, restore, qualification or science performed. No command should be run while reservation suspended. No new grant until full static review completed.
