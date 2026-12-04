# Activity 8A.2 — Formal acceptance and closure

**Status: CLOSED — owner accepted.** December 3, 2026 (Pacific time).

## Owner decision

> I approve the final Activity 8A.2 scientific assessment, conclusions, recommendations and documented limitations at commit 50a192796847bdec0e285cc2d1be0f74cebdd802. Record acceptance, commit and verify formal closure within the Activity 8A.2 directory only. Preserve all evidence and retained caches. Do not initiate fixes, upstream submissions or subsequent activities.

Accepted assessment: `50a192796847bdec0e285cc2d1be0f74cebdd802`, [completed scientific assessment](execution/20261204T042136569Z-5dc92506/review.md), [case summary](execution/20261204T042136569Z-5dc92506/case-summary.csv) and [lane results](execution/20261204T042136569Z-5dc92506/lane-results.csv). This closure supersedes the pending-acceptance disposition in the immutable assessment; no results, criteria, conclusions or limitations are changed.

## Accepted results

All 132 approved repetitions across 44 case/lane combinations completed: 54 PASS, 78 FAIL, zero INCONCLUSIVE and zero NOT RUN; 24,834 scientific assertions (24,456 PASS, 378 FAIL). Failure labels consistent across three repetitions in each group. Original issue #1750 accounting and telemetry reproduced on both pinned versions (stable 2.3.0 at 4154b6d1eaa0712597e3482f817b400b55268cae and main development at 6ec4b30efe64088fc6861da0f27e5e69addc8221). Independent passive-health threshold, eligibility and reactivation-period consequences and coupled RoundRobin rotations demonstrated. Tested destination-count balancing and cleanup controls passed. Affinity and authorization findings remain contract characterizations; lifecycle spy observations do not establish real cross-generation health mutation. FAIL is a counterexample to a prospective invariant, not automatically a product defect. All accepted assessment limitations remain controlling. No universal production safety, failure-frequency or security vulnerability claim.

## Resource release and preservation

Reopened the final continuation ZIP yarp-8a-2-20261204T042136569Z-5dc92506.zip. SHA-256 independently recomputed as 82ca705eb42d7f051b8418aba22638841b7361e57364c6b250676185aded42ff, matching the accepted assessment; ZIP CRC check clean. Recorded host/prepare.state.after.json and host/runner.state.after.json show exited, Running=false, ExitCode=0 and OOMKilled=false. host/stop-service.exit.json and host/scoped-down.exit.json both report exit 0. The scoped-down command and stderr confirm removal of yarp-8a-2-prepare-1, yarp-8a-2-runner-1 and yarp-8a-2_default, without volume deletion. Host final record reports no problem, exit 0, cleanup complete at 2026-12-04T04:29:30.8524355Z. Execution resources were released at run completion; no additional host operation or destructive cleanup performed.

Preserve all original and continuation ZIPs, qualification records, historical blocked evidence, original and reconciled dispositions, named state/evidence volumes, archive and dependency caches, qualified graph lock, consumed continuation marker, shared seed and retained images. Raw evidence remains owner-local; no raw archives or private paths added to Git. Live engine state and continuing volume presence cannot be independently checked from this chat; fresh host preflight is required before another activity uses the engine. Recorded successful cleanup is the basis of resource release, not a new live inspection.

## Handoff boundary

Activity 8A.2 research and execution responsibilities complete. Accepted recommendations are available for separate research coordination and owner decisions; acceptance does not authorize implementation. No fixes, upstream comments/submissions, PR execution or subsequent activities initiated. No changes to shared infrastructure, central coordination records or other activity directories. Do not rerun the closed scientific package.
