# Settled host memory — fresh reservation

Owner-provided read-only Windows counter transcription, 2026-12-04 Pacific 12:12:21–12:13:37, 60 samples in 76 seconds. [Samples](fresh-settled-memory-20261204.csv). Rounded GiB as reported. No independent host inspection.

Available 4.86–5.34 GiB; final 5.33 GiB; committed 13.55–14.35 GiB. Nonzero page input in 9/60 samples, maximum 130/s; zero page output throughout. Last 43 samples available 5.24–5.34 GiB. No sustained paging pattern in these observations. CPU pressure not sampled by this command; still required for reviewed operational stops.

Conservative subtraction of approved 4 GiB cap leaves 0.86 GiB at lowest sample, 1.33 GiB at final sample, before additional incremental host/VM costs. This arithmetic is not actual memory consumption or proof of under-load safety. Startup memory concern improved sufficiently to continue read-only storage/cache checks, not to launch preparation. Fresh phase-specific receipt with defensible host reserve and paging/CPU stop parameters remains mandatory. No fixed threshold changed. No experimental resources created. Central grant active as of fea92b11ff4ce5e5d793627a6e3af739baa97a0e; existing caches and evidence preserved.
