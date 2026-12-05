# 8C.1 — operational timing simplification and readiness review

**Repository-only source remediation complete; qualification reservation requested, not granted.** Reviewed implementation [9f4bb816b64fa75e78f8a7832c0f8c2e30fbdd0b](https://github.com/infoconex/yarp-research/commit/9f4bb816b64fa75e78f8a7832c0f8c2e30fbdd0b), parent [9b934fc91600245da66bd611e46c239d0fdd469b](https://github.com/infoconex/yarp-research/commit/9b934fc91600245da66bd611e46c239d0fdd469b). Controlling [owner-approved timing amendment](https://github.com/infoconex/yarp-research/blob/9b934fc91600245da66bd611e46c239d0fdd469b/docs/coordination/8c-operational-timing-amendment.md), December 4, 2026 Pacific. Supersedes the cumulative elapsed-time hold, not the earlier failed observation or any scientific requirement.

## Scope and implementation

The abandoned cumulative-ledger drafts were never attached to main. No elapsed entitlement, time-budget receipt, remaining-time arithmetic or time-only reauthorization was introduced. All three historical reservations are retired. No owner-local operation, Docker action, restore, .NET compilation, qualification or science occurred in this review.

| Area | Reviewed change |
|---|---|
| Host lifecycle | Independent CLI command timeouts, bounded inspection and cleanup; no phase-time Remaining propagation. Phase/group stopwatches report actual elapsed time. |
| Preparation | Separate command watchdog (1,200 seconds) with bounded subprocess diagnostics and resource checks; OS bootstrap CLI timeout 1,800 seconds; preparation progress messages, no cumulative or 2,400-second phase timer. |
| Qualification and science source | Independent per-trial safety watchdog (7,200 seconds container, 7,500 seconds host wait), not a phase/group allowance. Existing event/staging waits and scientific timing predicates retained; elapsed phase/group totals are reporting, not acceptance tests. Science authorization unchanged. |
| Cleanup | Independently attempt scoped stop, diagnostics, down and container/network absence checks even after failure; preserve volumes. Uncertain CLI/engine termination blocks further launch/export and prevents completed status. Export reports its own final cleanup. |
| Authority | Three retired tokens rejected, failed run identity refused; exact grant/revision/preflight and prepared marker/evidence gates retained. Qualification also checks successful preparation host completion and cleanup. |
| Planning | Duration estimates retained as reference; projected overestimate reported as planning deviation rather than a feasibility rejection. Scientific approval still requires owner review, qualified controls and an applicable grant. |
| Non-time safeguards | Existing CPU/RAM/PID/swap/storage/pressure, request and generated-byte reservations, stream concurrency, evidence caps, isolation and workload invariants retained. C# reservation primitive no longer checks phase time. |

Practical watchdog choices are delegated engineering decisions, not scientific thresholds: each external preparation command has an independent timeout; long preparation/admission/export roles have a 30-minute no-progress watchdog based on observed log changes, and individual trial watchdogs are deliberately independent of the old estimates. They can produce an inconclusive safety stop, never a pass. A blocked system call, process-tree termination, BuildKit daemon cancellation or delayed Windows/Docker response is not proven by static review. If termination cannot be established, stop and retain evidence; no retry or release by inference. Logs are a coarse progress signal, not proof of application progress. The estimates may be revised from observed wall/throughput values.

## Focused verification

Five synthetic subprocess unit tests passed in an isolated assistant Linux environment using exact Git blob-matched copies of command_guard.py and test_command_guard.py: independent commands, nonzero exit diagnostics, resource-guard failure, invalid timeout and stalled-command timeout. Runtime 2.601 seconds. Test command: python -m unittest -v preparation.test_command_guard (from isolated package parent). No Docker, SDK, restore, experimental network or scientific workload. Earlier four diagnostic tests are historical; not rerun here.

Reviewed the preparation, host lifecycle, qualification, science admission/trial, evidence export and reservation source changes. Static comparison confirms only 22 files under this activity changed in the implementation commit. All five accepted CSV blobs, input manifest, pinned compiler correction, project file, qualification and science Compose, workload/trial catalogs, release flags and failed-run evidence remain unchanged. This is source inspection and focused synthetic testing, not integrated runtime validation.

Changed source paths: tools/{Get-Preflight,Host-Lifecycle,Invoke-Qualification,Invoke-Science,New-ReviewedPreflightReceipt,Test-Schedule}.ps1; harness/{BudgetLedger,Program}.cs; harness/preparation/{build,inputs,command_guard,test_command_guard}.py; harness/orchestration/{authority,collector,prepared,qualify,science_authority,science_trial}.py; harness/evidence/{export,feasibility,science_export,seal}.py.

## Qualification readiness and limitations

- Corrected compilation NOT RUN; both pinned SDK/runtime/product lane builds, archive provenance, graph/lock identities, marker/negative controls, effective isolation/cgroups, evidence integrity and live resource/pressure behavior require real qualification. The prior ASPDEPR004 is a harness diagnostic, not a YARP finding.
- Windows PowerShell/Docker lifecycle, daemon-side shutdown, end-to-end command/cancel, raw/ZIP export and full Python/C# integration have not been executed here. The synthetic subprocess tests do not establish those properties; no independent human review. Preserve all retained resources and original failed-run diagnostics.
- Prior preparation elapsed 278.9211778 s including cleanup, no qualification/scientific traffic; retain as historical observation, not a debit. 40/15/550/25/630 minute planning figures remain reference estimates only; actual phase/group durations and material deviations will be reported in evidence review.
- No known remaining *timing-policy* blocker in reviewed delta. This is readiness to request coordinator review and a fresh qualification reservation, not a guarantee of runtime success or a grant.

See [renewed request](reservation-request.md). Central review and fresh exclusive qualification grant, then reviewed fresh preflight, then preparation. Review prepared evidence and cleanup before qualification. Science requires successful qualification, explicit owner go/no-go and separate scientific authority. No scope, scientific criteria, pin, non-time limit, production/upstream or next-activity changes.
