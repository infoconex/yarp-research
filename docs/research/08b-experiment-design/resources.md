# Proposed resource, cost and execution schedule

Before any local operation confirm no other experimental containers running, actual CPU/RAM/cgroup, Docker Compose project inventory, physical backing free storage, retained cache, and resource token. Do not stop another activity or delete volumes. 8A.1 preparation approached 4 GiB with reclaim pressure; no OOM does not establish spare capacity. No live host check performed in 8B.

| Phase | Aggregate CPU | RAM | Real free disk | Controls |
|---|---:|---:|---:|---|
| Prepare | 2 | 4 GiB | >=40 GiB | 0 extra swap, 256 PIDs, 40 min incl cold OS bootstrap |
| Small correctness | 2 | 4 GiB | >=40 GiB | 0 extra swap, 256 PIDs; separately approved subset only |
| Full local scientific | 4 | 8 GiB | >=40 GiB | 0 extra swap, <=512 aggregate PIDs; engine >=6 CPU /12 GiB recommended plus host reserve |

Full profile: generator .75 CPU/1 GiB; proxy total 2 CPU/4 GiB (single or two x1 CPU/2 GiB); sinks .75 CPU/2 GiB; controller/collector .5 CPU/1 GiB. Split roles without increasing totals; enforce individual caps and record inspect. Preserve aggregate proxy budgets for shared vs split. Same profile for paired comparison; no extrapolation of 2 CPU/4 GiB correctness to full performance. If insufficient, hold full science and request approved subset/alternate engine. OS bootstrap narrow exception only; all SDK/restore/build inside prepare caps. Evidence raw <=2 GiB per package; incremental synthetic bytes/no payload files. Stop on host pressure invalidating measurement, OOM, budget or lost evidence.

| Order | Package | Core case ceiling | Total wall cap | Traffic cap (both legs) | ZIP cap |
|---|---|---:|---:|---:|---:|
| 0 | Existing 8A.2 | existing | existing 120 min | existing | existing |
| 1 | 8C.1 | 140 min | 220 min | 80 GiB | 200 MiB |
| 2 | 8C.2 | 165 min | 270 min | 100 GiB | 250 MiB |
| 3 | 8C.3 | 130 min | 210 min | 40 GiB | 250 MiB |

Core ceilings total 700 minutes (11 h 40 min), 220 GiB generated internal traffic, 700 MiB ZIP, 6 GiB raw evidence plus caches. 40 min prepare, 15 min qualification included per package; rest case and reserve/export/cleanup. Budgets ceilings, not completion estimates. A02 four modes x120s x3 x2 =48 min before warmup, 60 min group; A05 two modes x180s x3 x2=36 min before warmup, 45 min group; R07 two modes x60s x3 x2=12 min before warmup, 20 min group. R07 scheduled 72k requests plus warmup, recovery cap 120k. Count actual offered and forwarded bytes both legs, warmup, retries, rejected partials; pre-register exact variant count and feasibility. No silent narrowing if caps fail. Core cost proposed $0 incremental provider charges; illustrative electricity 11.67h x 0.15kW x $0.20/kWh = $0.35, not measured and excludes labor/host/storage. Engineering planning allowance 8–16h per package for implementation/qualification, not a commitment. No cloud spend approved; multi-host/K8s/geo costs unknown, separate proposal and owner spend/teardown approval.

Serial default on constrained engine; wait for verified 8A.2 release or independently approved separate engine. 8C.1 -> 8C.2 -> 8C.3 preferred learning order only, not scientific dependencies. Separate engines can parallelize with qualified profiles and no shared bottleneck contaminating measurements. Separate execution authorization for each; central coordinator resource reservation/release. No other lab runs concurrently on same engine; scoped Compose down without -v, export/check checksums before release. Retain caches and historical evidence, no global prune.