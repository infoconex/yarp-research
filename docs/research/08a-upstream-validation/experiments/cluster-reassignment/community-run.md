# Activity 8A.2 — Community execution package (historical commands)

**Scientific execution completed. Do not rerun.** [Combined scientific assessment](execution/20261204T042136569Z-5dc92506/review.md) verifies all 132 repetitions. The one-use continuation is consumed. Preserve the original ZIPs, state and evidence volumes and marker; owner acceptance and formal closure are recorded in [closure.md](closure.md). The instructions below describe the executed workflow, not a request for additional execution.

The [scenario baseline qualification review](qualification/scenario-controls-20261204T035946802Z-611f8170.md) verifies 44/44 control runs and unchanged exact dependencies. [First scientific execution review](execution/20261204T041050244Z-7d49ae33/review.md) records 52 conclusive repetitions and 80 NOT RUN. The explicit execution switch resumed only these 80 slots, requiring exact retained original evidence and identical C# and binary inputs. One bounded infrastructure continuation under original authorization; no new resumption approval required. Current revision must rerun exact identity, provenance, named controls, general loopback baselines (including default CR04 flag comparison) and 44 scenario-specific baseline-only cases before any scientific perturbation. Default invocation remains qualification only.

## Windows Docker Desktop

From the existing cluster-reassignment directory, with clean Git checkout, actual D: backing drive confirmed, no competing containers:

    git pull --ff-only
    .\run.ps1 -BackingDrive D -ReuseFoundationCache -Execute

Without -Execute, qualification only. The wrapper checks live native AMD64 engine, physical disk, actual resource/security/network envelope and no competing containers. It uses independent package state/evidence, optional read-only 8A.1 archive seed, exact original package provenance and unchanged graph guard. Keep both historical ZIPs and volumes. No global prune or down -v. If preparation or control gate fails, stop and return ZIP. No automatic retry. Never remove graph lock to get past a mismatch.

## Scientific evidence

132 independent repetitions in the combined evidence (52 retained, 80 completed in continuation; three for each of 44 case/lane combinations), actual pinned VSTest/MTP and loopback host. Stage order within native then functional phase, no parallel cases. 30-second case limit, 5-second gate, original caps (40min prepare, 40min unit, 40min functional, 120min total; qualification wall time conservatively charged to both scientific phases). 2000 synthetic requests per lane including traced baseline traffic and 32 extra unit request-equivalent allowance for uninstrumented named controls. Expected 283 unit / 441 functional requests per repetition of full lane schedule; cumulative two-run allowance includes 64 additional unit request equivalents for native controls and both qualification schedules. The previous full wall time is conservatively charged against new phase limits. Do not delete retained first-run evidence or the one-use continuation marker. Explicitly track actual request starts, cap failures, partial results, stop affected stage when invalid controls or missing instrumentation; no interpretation of a timeout as a defect. Expected invariant FAIL is a valid counterexample if complete native result and trace agree. CR13/14 unexpected failure stops affected stage. Record all raw results, no post-hoc tuning. A completed runner is not owner acceptance. Upload ZIP after successful or blocked run. Do not publish raw evidence, cookies or paths.

Scientific mode requires CR_MODE=execute and explicitly selected child scenario; normal/default mode is qualify. Use the Windows wrapper for the qualified environment. Other accepted native AMD64 Compose environments require equivalent bounded host commands, actual inspect/security checks, evidence export and scoped cleanup; see earlier revisions of this guide. No change to shared foundation or product source.
