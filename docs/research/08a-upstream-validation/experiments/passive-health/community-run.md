# Activity 8A.1 — Community experiment package

**Implementation candidate — requires local product/runner qualification. No experimental outcomes yet.** [Owner acceptance and authorization](../labs/community/acceptance.md) at 63c6f545d8452bf6e2088bcc0b4655a7420fdc6a controls. Original specification f10f04cc715b5a4b0db77db598da924c522473db and accepted common delta 93d06245b93ca56cc6db8d7001a519b7eb83c7db are unchanged. Earlier generic preflight is historical evidence, not proof of YARP compatibility.

## Windows / Docker Desktop

Clone the repository, enter this directory, confirm the physical drive containing the Docker disk image (not necessarily the checkout drive), and use Windows PowerShell:

    .\run.ps1 -BackingDrive D

Replace D with the actual backing drive. This invokes standard Compose, builds only the shared generic OS bootstrap plus package files in BuildKit, runs connected capped preparation, then offline qualification of actual product/framework identities and upstream named controls. No PH01–PH15 unless -Execute is supplied. No host .NET. Evidence is preserved in ignored community-results and a ZIP in Downloads.

Optionally import the owner's accepted foundation archive cache (read-only historical state volume; only five hash-verified archives copied):

    .\run.ps1 -BackingDrive D -ReuseFoundationCache

Fresh contributors need no flag or pre-existing volume. Set PH_CACHE_VOLUME only if a different accepted seed exists. Once actual package qualification is reviewed, add -Execute to run the original matrix after automatic preflight; archive cache persists, actual preparation time counted. No further authorization required within scope. No concurrent packages.

## Standard Compose

Native AMD64, local Linux container engine, cgroup v2, Engine 24+ and Compose 2.24+ proposed minimum, enough engine headroom, at least 25 GiB actual backing space. Verify native architecture, clean checkout, no competing containers, physical backing disk and engine/image/inspect evidence. For a POSIX shell set and export PH_HOST_FREE_BYTES (actual backing free bytes), PH_SOURCE_REVISION (git rev-parse HEAD), PH_RUN_ID (new unique safe token), PH_START_EPOCH (UTC epoch seconds immediately before image build), PH_MODE (qualify or execute after qualification). Record actual host/time evidence and inspect created containers before starting:

    docker compose --profile bootstrap build prepare
    docker compose create --no-build --force-recreate prepare
    docker compose up --no-build --no-recreate --exit-code-from prepare prepare
    docker compose create --no-build --force-recreate runner
    docker compose up --no-build --no-recreate --exit-code-from runner runner

Target only named services. Never start foundation as a service. Stop after any preparation error. Verify actual 2 CPUs/4 GiB/no extra swap/256 pids, nonroot, no privilege, no extra mounts/ports, runner network none, expected image identity, and OOM/exit after completion. No consumed preparation replay. Export current run (replace RUN_ID):

    docker compose cp runner:/evidence/RUN_ID/. ./community-results/RUN_ID/
    docker compose --profile offline down

If preparation failed, copy from prepare. Preserve named volumes; no down -v or global prune. Host evidence, checksums and compressed cap remain mandatory.

## Layout

- Dockerfile/compose.yaml reuse accepted foundation through a service build context (https://docs.docker.com/compose/how-tos/dependent-images/). Package code copied, no host bind mounts. BuildKit does no SDK installation or product build.
- package.py: exact detached source, two added test files only, exact framework targets, upstream NuGet.config and pinned SDK/Arcade, lane-local caches and package-content graph. Stable functional released net8 package; main functional same source-built DLL by SHA-256. Generated test-only runtimeconfig explicitly binds both exact frameworks; original/effective configs preserved. Rehash archives/cache/product/runtime before assertions; qualify actual loaded identity, native runner report, named controls.
- harness/: PH01–06, PH08–11 in original upstream friend assembly. Virtual origin 100s; registration, change, disposal and delivery traces; prospective assertions vs controls; capture-before-disposal simulation is not OS timer evidence.
- functional/: PH07 permitted real configuration fallback and PH12–15 on both functional lanes, loopback Kestrel HTTP/1.1, native routing/health, fake invoker. Neutral passive policy for pure routing; native TransportFailureRate for PH14; manual active monitor for active-state isolation. Normalize eligible candidate order only. Fresh processes, temporary key rings, serial requests.
- 90 rows: 10 unit cases x 2 x 3, plus 5 functional cases x 2 x 3. Existing named controls separate. VSTest TRX and MTP xUnit XML (https://xunit.net/docs/getting-started/v3/microsoft-testing-platform); stop if actual native switches/report unavailable. 30s case, 5s gate, 40/30/20 min phases, 90 min aggregate, <=1000 request starts/lane, <=200 MiB compressed. No automatic infrastructure retry; only one permitted when justified. Fail closed on invalid controls; PH14 history not reaching required transitions is inconclusive.
- Historical results/manifest/preflight unchanged. New run evidence independent. Scientific FAIL with valid controls is not pipeline failure. Actual evidence and three matching repetitions required for hypothesis claims. COMPLETE_REVIEW_REQUIRED is not acceptance.

## Limitations

Static source review and GitHub commit readback do not compile or execute code. Historical SDK/feed compatibility, actual native runners, analyzers, actual restore graph, DI/loopback/config controls, resource sufficiency, full case traces and portable shell workflow remain unverified. Windows wrapper unexecuted. See [implementation review](implementation-review.md). No product fix, shared infrastructure change or upstream submission.
