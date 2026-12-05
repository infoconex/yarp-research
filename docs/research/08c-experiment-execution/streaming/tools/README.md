# Windows host tooling

Source-only; [current memory review](../preparation-memory-review.md) and [timing review](../operational-timing-review.md). No workstation operation before fresh central grant and reviewed preflight.

- Get-Preflight.ps1: read-only current clean main and live inventory after grant.
- New-ReviewedPreflightReceipt.ps1: hash-bound fresh reviewed inventory, archive/storage checks and operational pressure limits; 15-minute receipt freshness is an authority safeguard, not an experiment duration cap.
- Invoke-Qualification.ps1: preparation and 18 frozen qualification trials, exact authority and one-use marker, independent command/trial/stall guards, scoped cleanup and export; phase elapsed time reporting only.
- Invoke-Science.ps1: separate future entrypoint; exact successful qualification, owner science go/no-go, distinct grant and reviewed preflight. Not authorized.
- Host-Lifecycle.ps1: independent practical command timeouts, host resource checks, scoped stop/down/termination checks, no cumulative elapsed-time enforcement.

Preparation profile is 2 CPU/2 GiB RAM+swap/256 PIDs; effective Docker inspection and in-container cgroup checks must agree. Keep >=5 GiB fresh host available-memory screen, no page-outs, 1 GiB runtime host reserve and existing paging/queue guards. Qualification/science unchanged. Preserve evidence/cache; no automatic retry. Review host-final and export-final cleanup alongside other evidence.
