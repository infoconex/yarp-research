# Streaming lab candidate harness

**Source candidate integrated; qualification and science NOT RUN.** [Current memory review](../preparation-memory-review.md), [timing review](../operational-timing-review.md) and [audit](static-audit-04.json). Earlier reviews remain historical. Operational elapsed durations are planning estimates; scientific timing and non-time safeguards remain controlling.

- C# role implementations, configured routing, streaming/fixtures, TLS, bounded parsing, phase gates, cancellation and transport evidence.
- [Frozen qualification trials](qualification-trials.json), [qualification topology](compose.qualification.json), [entry](entry.py), [qualification host adapter](../tools/Invoke-Qualification.ps1).
- [Accepted workload](workload-plan.json), [S02 expectations](fixtures/s02-expectations.json), [schedule materializer](orchestration/plans.py), [science authority](orchestration/science_authority.py), [trial controller](orchestration/science_trial.py), [science host adapter](../tools/Invoke-Science.ps1).
- [Preparation](preparation/README.md), [orchestration](orchestration/README.md), [evidence](evidence/README.md). Earlier subsystem notes may describe prior revisions; the consolidated review controls current source status.

[Release status](release-status.json) enables gated qualification candidate progression, not execution permission. Scientific source presence does not grant scientific execution. No commands during suspension; new exclusive reservation and reviewed preflight required.
