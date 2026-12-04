# Extended idle host memory baseline

Owner-provided read-only Windows performance counter output, December 3 Pacific 21:43:35–21:44:51 (76 seconds elapsed, 60 samples; intervals include CIM overhead). Values rounded to two decimals by collection command. [Sample transcription](extended-memory.csv). No independent host inspection.

- Available physical memory 4.71–5.34 GiB, increasing from 4.71 to 5.34 GiB; last 26 samples 5.32–5.34 GiB.
- Committed memory 14.19–14.42 GiB.
- Page input nonzero in 7/60 samples, maximum 333/s; page output nonzero in 1/60 samples, maximum 450/s. No sustained paging pattern shown; isolated page-in and page-out activity is not proof of pagefile thrashing.
- Conservative subtraction of 4 GiB container cap from rounded available physical memory leaves 0.71–1.34 GiB before unmeasured incremental VM/host overhead; this is screening arithmetic only, not predicted memory usage. Earlier five-sample minimum 4.30 GiB remains evidence of variability. Commit headroom is not physical reserve.

Disposition: idle baseline more favorable, but not a qualified memory reserve under load. Proceed with read-only project and retained volume inventory, then verify archive integrity and actual engine storage; establish adequate host reserve and guardrails before any capped preparation. No changes to approved resource caps or scientific criteria. No container launch, cache mutation, host settings change or scientific execution. Central qualification-only reservation confirmed active at eec7ebd09747011a6bba7dc3f3613bcec2a25884. Initial preflight evidence retained unchanged.
