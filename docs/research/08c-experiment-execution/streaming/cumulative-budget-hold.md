# Replacement grant — cumulative deadline review / HOLD

**Historical assessment; superseded by the [owner-approved operational timing amendment](https://github.com/infoconex/yarp-research/blob/9b934fc91600245da66bd611e46c239d0fdd469b/docs/coordination/8c-operational-timing-amendment.md). All three historical reservations retired. Remaining elapsed-time balances below no longer control execution. See [current review](operational-timing-review.md). Original observations retained.**

Verified main and central grant `ed20bc08733dfddb19c821828eccf6f14f8af77b`; reviewed implementation `4ea65cb0b6f7d4b433b33e956546d9447c39b5ec` is an ancestor with zero protected-source/data changes. Canonical reservation record blob 59060a48253d6c8f877322f82c1405a69e31f57c. Exactly one active row, 8C1-QUAL-20261204-03, preflight/preparation/qualification only; both prior tokens suspended. Updated central prompt read. All five accepted data blob SHAs match owner acceptance. Central grant expressly requires cumulative accounting, demonstrable enforcement with reviewed controls, and hold rather than modify bound source or reset budget.

## Cumulative ledger

| Item | Accepted ceiling | Prior recorded consumption | Remaining maximum |
|---|---:|---:|---:|
| Preparation wall seconds | 2400 | 278.9211778 | 2121.0788222 |
| Package wall seconds | 37800 | 278.9211778 | 37521.0788222 |
| Qualification generated attempts / bytes | 256 / 17179869184 | 0 recorded | unchanged |
| Overall generated attempts / bytes | 9000 / 279172874240 | 0 recorded | unchanged |

Source: [failed attempt evidence](execution/20261204t202655z/failure-summary.json), [accepted budget](budget-acceptance.md), [replacement central grant](https://github.com/infoconex/yarp-research/blob/ed20bc08733dfddb19c821828eccf6f14f8af77b/docs/coordination/resource-reservations.md). The only recorded executed preparation is the failed attempt; earlier inventories and source reviews did not execute preparation or generated workloads. The phase wall charge includes prior cleanup. Remaining values are maxima, subject to other chargeable work; no new preparation/qualification charge incurred in this review. No scientific traffic or requests recorded. Dependency download/build traffic is distinct from generated workload per central grant.

## Blocking source findings

1. [Invoke-Qualification.ps1:79](https://github.com/infoconex/yarp-research/blob/4ea65cb0b6f7d4b433b33e956546d9447c39b5ec/docs/research/08c-experiment-execution/streaming/tools/Invoke-Qualification.ps1#L79) starts a fresh stopwatch and hardcodes Prepare=2400 seconds, Qualify=900 seconds. No accepted remaining-time parameter or cumulative ledger binding. The same file invokes bootstrap at line 94 with Remaining, not the cumulative remaining balance.
2. [Host-Lifecycle.ps1:2–8](https://github.com/infoconex/yarp-research/blob/4ea65cb0b6f7d4b433b33e956546d9447c39b5ec/docs/research/08c-experiment-execution/streaming/tools/Host-Lifecycle.ps1#L2-L8) derives remaining time from current stopwatch and limit. At line 118 CreateRoles passes that remaining time as LAB_SECONDS. This propagates the reset allowance, not the accepted cumulative ceiling.
3. [Host-Lifecycle.ps1:138–156](https://github.com/infoconex/yarp-research/blob/4ea65cb0b6f7d4b433b33e956546d9447c39b5ec/docs/research/08c-experiment-execution/streaming/tools/Host-Lifecycle.ps1#L138-L156) uses NoWatch for scoped stop/log capture/down and D() uses NoWatch for inspect/list operations; Invoke-Qualification.ps1 lines 161–166 disable monitoring for final cleanup and record elapsed wall after cleanup. Even shortening the nominal phase timer alone would not establish the cleanup-inclusive limit. Terminating a PowerShell or Docker CLI process externally is not proof that engine-side work stopped or cleanup ran. Do not bypass reviewed controls with an ad hoc timeout, modify local source, or alter the receipt/clock.

## Disposition

**HOLD before fresh local preflight or any launch.** No owner-local commands, new receipt, new run ID, Docker resource changes, or further experimental charge. No scoped cleanup needed for this review because no new resources acquired. Previous run cleanup and retention unchanged. Central record still active; request coordinator suspension or explicit disposition. No shared state or bound source changed.

Recommended next revision (requires central disposition and renewed exact source binding): bind cumulative prior consumption and remaining phase/package budget to new authority/receipt; enforce shortened work deadline with explicit conservative cleanup allowance inside remaining preparation ceiling, propagate reduced remaining time to all Docker operations and in-container preparation, handle deadline/cleanup failure fail-closed and retain evidence; verify with synthetic deadline and failure-path tests without experimental workload, then obtain fresh grant and review live inventory. Any actual asynchronous engine-side cancellation and cleanup behavior remains a qualification uncertainty; do not claim hard real-time guarantee. No cap expansion, budget transfer or science authorization. Preserve original artifacts and retired tokens.
