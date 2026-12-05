# Coordination and governance

Central coordination owns root README, research plan, docs/coordination/ and shared validation register. Each chat owns only its assigned directory. 8A planning owns its root files but must not modify experiment subdirectories; 8A.1 and 8A.2 own distinct subdirectories. Each 8C package owns its own subdirectory; no sibling/shared writes except the narrow active-grant binding delegation in [execution simplification](8c-execution-simplification.md). Parent closure/status integration belongs to coordination; do not create placeholder closure records.

Owner authorization 2026-12-03: apply all in-scope recommendations without routine interaction. Choose artifact structure and evidence methods, correct issues, document decisions, commit scoped research and continue to bounded readiness. Explicit approval remains for material scope changes, experiment execution and criteria, implementation, production architecture/adoption, new repositories, upstream communication/submission and formal acceptance. Owner can batch-accept exact assessment revisions in coordination; then record closure with designated directory ownership and reconcile central statuses. No implied acceptance. If prerequisites missing, preserve independent work and stop at gate; no promises of background work.

## Continuous improvement and correction

**Owner approved 2026-12-04. Applies to all current, previously accepted and future research activities.** Research artifacts are living documents and should represent the project's current best evidence-supported understanding. This policy controls over earlier general artifact-preservation, correction and routine approval instructions in activity prompts and research records. It does not override directory ownership, scope-specific owner decisions, experimental specifications, resource reservations, security requirements or separate authorization gates.

### Autonomous maintenance

Within assigned directory ownership and already authorized scope, activities may autonomously:
- Correct inaccurate findings, documentation, research scripts and datasets; replace defective or superseded artifacts.
- Improve research methodologies, analytical procedures and evidence collection; correct derived calculations and regenerate dependent outputs.
- Reorganize and consolidate documentation; remove obsolete content and unnecessary intermediate artifacts.
- Update diagrams, charts, conclusions and recommendations as evidence improves, subject to the material-change boundary below.

Routine, evidence-supported corrections and improvements do not require separate owner approval, a correction register, a duplicate report, an appended correction note or a redundant historical version. Prefer fixing the canonical artifact in place and updating its dependent references, data, graphics and narrative together. Use ordinary meaningful Git commits and Git history for recoverable prior versions where sufficient. Do not retain superseded documents solely for procedural traceability. Verify supporting evidence, affected calculations, paths/links and downstream consistency as appropriate. A routine change does not automatically reopen an accepted activity or require renewed acceptance.

### Previously accepted research and material changes

Previously accepted artifacts are not frozen merely because they were accepted. Evidence-supported routine corrections within the owning activity are authorized. Preserve the exact previously accepted revision and owner decision as historical acceptance, not a claim that every later revision has been separately accepted.

Material changes to accepted conclusions, findings that alter an engineering recommendation or dependency, scientific criteria (including hypotheses, controls, workloads, thresholds, versions or execution budgets where acceptance depends on them), or accepted architectural decisions require explicit owner review and renewed acceptance. Bring the evidence and material impact to the owner promptly; identify affected accepted claims and downstream dependencies and distinguish the proposed/current evidence-supported correction from the last accepted conclusion. Do not present a material revision as owner accepted, silently change accepted experimental requirements, or continue relying on a known-invalid conclusion as established fact. Preserve the accepted baseline by revision and retain required evidence; record renewed acceptance only after explicit owner decision. No special correction register is required for routine maintenance; use a proportionate assessment of material impact when review is needed. When uncertain whether a change materially alters an accepted decision, disclose the uncertainty and seek review of that decision, not routine edits.

### Scientific evidence and preservation

Preserve original scientific evidence when needed for reproducibility, independent verification or materially significant conclusions: relevant raw measurements/logs, original outcomes (including adverse, failed or inconclusive results), manifests, exact input/configuration and dependency identities, checksums, run/acceptance references and any necessary provenance. Git history can replace redundant tracked historical copies only where it actually preserves the required evidence and usable reproducibility; it is not a substitute for untracked or owner-retained evidence, inaccessible external sources, necessary retained experiment state, or preservation obligations already imposed by an accepted scope or owner decision. Correct derived analysis without silently rewriting observations or misrepresenting earlier execution. Distinguish recalculation, reinterpretation, source verification and a new experiment; a new run must remain within authorized scope and the standing execution rules. Retain evidence and approvals sufficient to support material conclusions and exact accepted baselines. Remove redundant intermediate artifacts when they add no independent evidence or reproducibility value and removal respects explicit retention, security and ownership requirements.

### Boundaries

Existing ownership and concurrent-write safeguards remain mandatory. An activity may not modify another activity's owned files or central records except the explicit active-grant binding delegation; route cross-activity corrections to the responsible owner/coordinator. Coordination may maintain shared records within its authority. Routine maintenance of research scripts within approved scope is not authorization for new product implementation, executing scripts or experiments beyond existing approval, changing experimental criteria/budgets, local resource use, hardware/infrastructure changes, new repositories, upstream communication or submission, production architecture/adoption or formal acceptance. Respect the current reservation and all other existing gates. Apply the evidence and public vendor-neutral security standards below.

## Operational timing safeguards

**Owner-approved [operational timing amendment](8c-operational-timing-amendment.md) (2026-12-04):** operational phase/group/package durations are planning estimates only; cumulative time enforcement removed. Scientific timing criteria, non-time resource limits, safety controls and separate authorization gates remain. Historical timing holds superseded; consult current reservation and execution simplification.

Use proportionate command/hang detection, actual duration reporting, safe scoped cleanup and valid scientific timing controls. Do not treat elapsed planning estimates as hard limits or require cumulative accounting. Historical accepted scientific evidence is unchanged.

## Standing research execution

**Owner-approved [execution simplification](8c-execution-simplification.md) (2026-12-05):** independent runs have fresh per-run bounds, no historical debits; routine diagnosed corrections/restarts within standing authority require no repeated owner or coordinator approval. Exact binding, resource isolation, fresh reviewed preflight, safety and separate science authorization retained. 8C.1 8C1-QUAL-20261205-06 active for preparation/qualification only; 8C.2/8C.3 remain unauthorized.

This policy overrides conflicting repeated approval and cumulative-resource instructions. Initial scope decisions and separate science approval remain. After verified cleanup and diagnosis, independent fresh runs within an active grant are authorized without routine owner review. Active activity may update only its own current grant binding paragraph per narrow delegation; no other shared writes. Keep per-run caps, exact snapshot/grant, new run IDs, receipts, evidence and safe termination. Report engineering results incrementally.

## Git procedure
1. Verify current main HEAD and tree, permissions and accepted predecessor records.
2. Before every write retrieve fresh HEAD/tree; compare owned paths for unexpected changes and pin consumed revisions.
3. Build only owned changes against current tree; create commit with current HEAD parent.
4. Update main with expected SHA and force=false. On rejection, refresh, reconcile and rebuild. Never reset, force-push or overwrite concurrent changes.
5. Verify branch contains commit (HEAD may advance), changed paths and content. Record exact revision. Main unprotected at coordination snapshot; this procedure is required.

## Evidence
Official source/tests/docs/releases first; record versions, dates, sources, counting rules, assumptions, limitations and contradictions. Distinguish source inspection from execution and analytical review from human review. Use native/config/framework/existing extension/custom extension/external infrastructure/unresolved classifications; assign multiple layers where necessary. Use activity-qualified validation IDs. Follow ../visualization-guidelines.md. Use synthetic nonconfidential data. Never silently substitute test results or assume tool capabilities. No production traffic or unapproved infrastructure.
