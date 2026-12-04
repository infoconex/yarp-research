# Activity 8A.1 — formal acceptance and closure

**Status: CLOSED — owner accepted.** December 3, 2026 (Pacific time).

## Owner decision

> I accept the Activity 8A.1 scientific results, hypothesis assessment, conclusions and documented limitations at commit 09c70d9ba7cff4ef277bfcd615855ea14b126398. Record acceptance, commit and verify formal closure within the Activity 8A.1 directory only. Preserve all evidence, retained state, caches and the deferred upstream comment. Release experiment resources. Do not initiate fix implementation, upstream submissions or subsequent activities.

Accepted assessment: `09c70d9ba7cff4ef277bfcd615855ea14b126398`, [scientific review](execution/20261204T022400710Z-14120431/review.md) and [case summary](execution/20261204T022400710Z-14120431/case-summary.csv). This closure record supersedes the pending-owner-acceptance disposition in that immutable assessment; it does not revise results or experimental criteria. Between accepted assessment and this closure, only the [deferred upstream comment draft](upstream/issue-3083-comment-draft.md) was added at 61b1ea459a6f90c4e7f6a331c9050ce5d5fa1f00.

## Accepted findings

90/90 completed, 54 case passes and 36 case failures; all 18 upstream baseline control results passed. H1 reproduced on both pinned baselines; H2 demonstrated under controlled stale callback delivery, not an empirical OS race-frequency claim. H3 existing same-state non-extension observed; H4 no live replacement contamination in tested scenarios, detached-state effects characterized; H5 actual loopback HTTP routing impact confirmed, including strict availability policy. Stable 4154b6d1eaa0712597e3482f817b400b55268cae (2.3.0), development 6ec4b30efe64088fc6861da0f27e5e69addc8221. All limitations and qualifications in the accepted assessment remain controlling. No correction or production incidence established.

## Resource release and preservation

Reopened the original scientific evidence ZIP, run 20261204T022400710Z-14120431. The recorded `host/stop-service.exit.json` and `host/scoped-down.exit.json` both report exit 0. The scoped-down stderr confirms both yarp-8a-1-runner-1 and yarp-8a-1-prepare-1 stopped and removed, and yarp-8a-1_default network removed. The command record confirms scoped Compose down without volume deletion. Host final record reports no problem, exit 0, cleanup complete at 2026-12-04T02:30:59.5860937Z. Thus execution resources were released at run completion. No further destructive cleanup or pruning performed. Preserve named state and evidence volumes, qualified graph, archive caches, shared seed, local images, all prior ZIPs, historical NOT RUN and qualification records, and deferred draft. The original ZIP remains owner-retained (SHA-256 61e02fe90d478a18702ed86898150dab0246afed792433d34955699465b95660). Live Docker engine state and continuing volume presence cannot be independently checked from the chat; verify no running experiment containers before another activity uses the engine. This record is based on recorded successful cleanup, not a fresh host operation.

## Handoff boundary

Activity 8A.1 research and execution responsibilities complete. Results available to research coordination; no additional experiments recommended within this activity. Upstream issue #3083 draft deferred and not authorized for posting. Fix design, implementation, upstream submissions and subsequent activities require their own controlling approvals and are not initiated here. No changes to shared infrastructure, other activity directories or coordination records.
