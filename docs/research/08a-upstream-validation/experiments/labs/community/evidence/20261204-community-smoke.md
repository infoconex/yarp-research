# Community foundation qualification — observed evidence

**Disposition: infrastructure qualification passed, accepted with documented evidence limitations. No YARP tests.** Validated revision 93d06245b93ca56cc6db8d7001a519b7eb83c7db; clean detached checkout and later empty git status. Local execution by owner; coordinator reviewed owner console output and independently reopened the uploaded archive. Dates UTC December 4, 2026 (December 3 Pacific).

## Archive and identity

- Archive community-lab-smoke.zip SHA-256 `9fa4a8b161dcf0b182142ed34bb72803e85ad55a00677c3b16358edd4aee91a8`. ZIP test passed; 25 files including root .gitkeep, four run manifests of checksums, 20/20 listed SHA-256 comparisons independently recalculated. Four run directories. Raw archive remains local; no workstation paths or binary inputs published.
- Input SHA-256 `2908b24c7e42c68bb29068f09172255fbe0f3721de7003c59772fcbccff16de2` (recomputed for all three exported inputs.json files). Lab script SHA-256 reported by each manifest `feaff4d4c584b036642a8598030192c4dfa30dffc3c2356f4e5d4827c0d17958`.
- Pinned base ubuntu@sha256:168a88cc61bdd95c8f871e3903d4e0a525e340c2b28a70dadd6d1503ecc7c391. Actual inspect image ID same for both retained service containers: sha256:4b1abf8afbea0a2ae097d791351edd5fbec97f4a2b26043def2742fc5c884401. Cold build (no-cache) 13/13 steps, 284.9 s reported Compose total (269.8 s build progress); image built successfully. BuildKit generic OS bootstrap exception accepted; no claim of service-capped BuildKit.

## Run observations

| Run directory | Phase | Manifest status | Wall seconds | Peak cgroup memory bytes |
|---|---|---|---:|---:|
| 20261204T004441-6b5905afab83 | Cold prepare | PASS | 91.410 | 3941335040 |
| 20261204T004441-6b5905afab83 | Cold runner | PASS | 29.776 | 1334988800 |
| 20261204T005810-126c848c6d64 | Warm prepare | PASS | 83.924 | 3121741824 |
| 20261204T005810-126c848c6d64 | Warm runner | PASS | 3.423 | 62799872 |
| blocked-ccca410888b3 | Missing preparation | FAIL (expected) | 0.017 | 14581760 |
| 20261204T010409-e3ff35bcf7c9 | Negative-control prepare | PASS | 90.490 | 3908804608 |
| 20261204T010409-e3ff35bcf7c9 | Intentional fail | FAIL (expected) | 35.217 | 1335898112 |

All seven manifests show zero OOM, OOM kill and max memory events; resource limits 2 CPU/4 GiB/zero extra swap/256 pids. All three preparation manifests contain identical five archive SHA-512 values and installed toolchain fingerprints. Cold log records five downloads (command and effective URL); both warm prepare logs each record five CACHE VERIFIED and no effective download URLs. All 72 recorded subprocess commands in three offline probe logs returned 0 (24 per run). Cold/warm runner and negative-control runner each report all four actual framework selections, matching accepted lanes. Negative control deliberately fails after probes; missing preparation fails before probe and returns 1 in owner console. Exact host exit code of intentional fail not captured, so nonzero process propagation for that particular command is not independently observed; manifest error and successful probe log verified. No rerun required by accepted decision.

| Lane | Selected SDK | Microsoft.NETCore.App / Microsoft.AspNetCore.App |
|---|---|---|
| S-unit | 10.0.100-preview.3.25125.5 | 8.0.11 |
| M-unit | 12.0.100-alpha.1.26555.106 | 10.0.15 |
| S-functional | 10.0.100 | 10.0.15 |
| M-functional | 12.0.100-alpha.1.26555.106 | 10.0.15 |

Actual loaded corelib and ASP.NET Hosting paths match each lane's isolated workspace and runtime. Archive bytes verified by executed preparation; coordinator recomputed exported evidence checksums, not raw SDK archive hashes. Not a YARP product build or a VSTest/MTP runner qualification.

## Actual environment and cleanup (owner console)

Docker Desktop 4.100.1 (247138), Engine/client 29.9.3, Compose 5.7.1, Windows AMD64 client / Linux AMD64 engine, Ubuntu 24.04.5 LTS, kernel 6.18.58.1-microsoft-standard-WSL2. Engine 8 CPUs / 8168050688 bytes RAM. Actual service inspect NanoCpus=2000000000, Memory=MemorySwap=4294967296, PidsLimit=256, nonprivileged UID:GID 10001:10001, CapDrop ALL, no-new-privileges:true, no published ports, two project named volumes only (/state and /evidence), runner network none; connected prepare uses project bridge. No Docker socket or host bind mounts. Inspect was taken after later service recreations, not each historical container. Each run separately records cgroup checks and offline preflight where applicable.

Owner confirmed Docker disk image on D: (556.64 GiB reported free); C: 241.56 GiB free. Container free bytes reported ~1 TB, not physical backing size. Compose down removed two service containers and project network; both named volumes remain. Test-Path for exported cold runner.json returned True; not full post-cleanup rehash. No global prune. Clean checkout verified after runs. Archive verified before cleanup.

## Boundaries

The highest observed preparation memory peak was 3.67 GiB, including cgroup-accounted cache; no evidence that YARP restore/build fits or fails under cap. No claims of general compatibility across platforms, immutable APT dependency resolution, exhaustive egress audit, all-case experimental success or upstream reproduction. Host metadata manually provided; no Docker access by coordinator. Accept exact foundation and documented exceptions only; actual package build, graph, control and time/resource budget qualification remains required.
