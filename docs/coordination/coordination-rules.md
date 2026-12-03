# Coordination and governance

Central coordination owns root README, research plan, docs/coordination/ and shared validation register. Each chat owns only its assigned directory. 8A planning owns its root files but must not modify experiment subdirectories; 8A.1 and 8A.2 own distinct subdirectories. Each 8C package owns its own subdirectory; no sibling/shared writes. Parent closure/status integration belongs to coordination; do not create placeholder closure records.

Owner authorization 2026-12-03: apply all in-scope recommendations without routine interaction. Choose artifact structure and evidence methods, correct issues, document decisions, commit scoped research and continue to bounded readiness. Explicit approval remains for material scope changes, experiment execution and criteria, implementation, production architecture/adoption, new repositories, upstream communication/submission and formal acceptance. Owner can batch-accept exact assessment revisions in coordination; then record closure with designated directory ownership and reconcile central statuses. No implied acceptance. If prerequisites missing, preserve independent work and stop at gate; no promises of background work.

## Git procedure
1. Verify current main HEAD and tree, permissions and accepted predecessor records.
2. Before every write retrieve fresh HEAD/tree; compare owned paths for unexpected changes and pin consumed revisions.
3. Build only owned changes against current tree; create commit with current HEAD parent.
4. Update main with expected SHA and force=false. On rejection, refresh, reconcile and rebuild. Never reset, force-push or overwrite concurrent changes.
5. Verify branch contains commit (HEAD may advance), changed paths and content. Record exact revision. Main unprotected at coordination snapshot; this procedure is required.

## Evidence
Official source/tests/docs/releases first; record versions, dates, sources, counting rules, assumptions, limitations and contradictions. Distinguish source inspection from execution and analytical review from human review. Use native/config/framework/existing extension/custom extension/external infrastructure/unresolved classifications; assign multiple layers where necessary. Use activity-qualified validation IDs. Follow ../visualization-guidelines.md. Use synthetic nonconfidential data. Never silently substitute test results or assume tool capabilities. No production traffic or unapproved infrastructure.
