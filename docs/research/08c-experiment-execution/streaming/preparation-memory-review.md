# Reduced preparation memory — focused repository review

Authority: [owner-approved amendment](https://github.com/infoconex/yarp-research/blob/6b76fd303be612b6e8d2fcd482ac1bedbd79e30b/docs/coordination/8c-preparation-memory-amendment.md), central main 6b76fd303be612b6e8d2fcd482ac1bedbd79e30b. Previous complete implementation bbdeb33627916e90aa51219e796d0cd6813c8742; all four old tokens retired. [Host-reserve failure](execution/20261205t032601812z/review.md) and [transcription](execution/20261205t032601812z/failure-summary.json) retained. No local operation in this revision.

## Minimal implementation and focused validation

| Check | Static result |
|---|---|
| Disabled candidate Compose | Preparation CPU 2, memory=memory+swap=2g, 256 PIDs; unchanged runtime role allocations |
| Runnable qualification Compose | Parsed JSON compared against prior version; only preparation mem_limit/memswap_limit changed to 2g |
| Input manifest | Parsed JSON compared against prior; only limits.prepare.memory changed to 2147483648; qualification memory 4294967296 and zero extra swap retained; pins/artifacts unchanged |
| Effective preparation cgroup | memory.max exact 2*GIB; memory.swap.max and memory.swap.current exact zero; CPU quota, PID 256, OOM and guest disk guards unchanged |
| Host Docker inspection | Existing mem_limit 2g branch resolves 2GB; actual HostConfig.Memory and MemorySwap checked equal; CPU/PIDs validated. Full 4 GiB aggregate engine minimum unchanged |
| Host pressure | Same 40 GiB backing floor and 1 GiB host reserve; split combined error into explicit disk/memory errors without changing stop predicates. Keep 5 GiB fresh host screen, paging/queue stops, command/stall safeguards |
| Preparation build | Existing --disable-parallel restore, -m:1 builds and BuildInParallel=false retained; no optimization added |
| Authority | Retire fourth token in PowerShell preflight/receipt/launcher, Python authority and C# launch guard; deny prior failed run ID in launcher; fresh grant, receipt and cleanup gates unchanged |
| Qualification and science | No changes to scientific Compose, workloads, role allocations, trials or scientific timing criteria; science disabled |

Static checks use exact one-occurrence source replacements and parsed JSON equivalence. No Docker, PowerShell, .NET, compile, cgroup emulation or actual resource test performed for this change; historical synthetic watchdog tests not rerun. Historical acceptance/preflight records retain former limits with current overlays, not rewritten observations. Complete implementation-and-documentation snapshot is to be bound by central coordination; verify actual guarded path diff before launch.

The reduced memory cap is a hypothesis for improving host headroom; it is not a guarantee. A 2 GiB cgroup could cause OOM or build failure, and Windows/WSL overhead is outside that cap. Stop on pressure or failure and preserve evidence. Do not silently raise limits or automatically retry. Reported cleanup confirmed for prior run; exact current inventory, per-container peak and OOM not available. No qualification/scientific requests expected from Prepare-only launch; no measured traffic ledger available. Raw owner evidence retained locally, not independently inspected. No product finding or scientific go/no-go recommendation yet.

## Next action

[Renewed request](reservation-request.md): central review and fresh exact exclusive reservation, then fresh inventory and storage/cache review, capped preparation. Successful preparation and scoped cleanup must be reviewed before qualification. No additional owner acceptance of approved memory change or local work before grant. Science requires distinct later approval and reservation.
