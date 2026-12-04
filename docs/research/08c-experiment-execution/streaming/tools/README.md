# Windows host tooling

Source-authored, reviewed for requesting qualification; not compiled or executed. No workstation operations during suspension.

- Get-Preflight.ps1: read-only inventory after fresh central grant and current clean main.
- New-ReviewedPreflightReceipt.ps1: actual inventory and independent archive/backing/guest storage review; hash-bound receipt, 15-minute freshness, explicit reviewed host reserve, paging and CPU pressure stops. Do not infer values from historical observations.
- Invoke-Qualification.ps1: two-phase adapter; fresh grant binds exact implementation, actual reviewed preflight, pinned preparation, one-use admission, 18 frozen qualification trials, scoped lifecycle and bounded export.
- Invoke-Science.ps1: separate future entrypoint, requires exact successful qualification and archive, owner science go/no-go and distinct scientific central grant, reviewed fresh preflight and unchanged qualified source. Not authorized.
- Host-Lifecycle.ps1: shared scoped lifecycle and guard implementation; not standalone.

Preserve existing cache/evidence. Never bypass admission or automatically retry. See [current review](../harness/static-review-04.md).
