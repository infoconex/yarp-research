# Activity 8A.2 — qualification-only community package

**Qualification-only candidate; exact provenance recovery and loopback baseline retry passed. Scenario-specific controls now included.** Scientific harness is under implementation; all eleven unit and eleven functional case method candidates are present but not dispatched. No execute mode; attempting it is rejected. This stage establishes exact product builds, framework binding, package graph and named native controls only. It does not validate a reassignment hypothesis. Authority: [accepted community contract and sequential resumption](../labs/community/acceptance.md); [8A.1 closure](../passive-health/closure.md). See [resumption review](resumption-qualification.md).

## Local Windows Docker Desktop

From the research repo root, after reviewing current code and with a clean checkout:

    git pull --ff-only
    Set-Location docs/research/08a-upstream-validation/experiments/cluster-reassignment
    docker ps
    docker info --format '{{.OSType}} {{.Architecture}} {{.NCPU}} {{.MemTotal}}'
    Get-PSDrive -PSProvider FileSystem

Confirm no experiment is running (wrapper conservatively requires no running containers), native AMD64 Linux engine and at least 25 GiB free on actual Docker disk backing drive. The previous D: observation is not current evidence. Verify which drive backs Docker Desktop before setting BackingDrive. If D remains correct:

    .\run.ps1 -BackingDrive D -ReuseFoundationCache

This is a qualification-only invocation. The optional seed now defaults to retained yarp-8a-1_state and is read-only; only five archive files are copied and independently rehashed. If the seed is missing, stop the optional invocation and use the no-flag fresh acquisition path; no mutable workspace sharing. Other accepted seed volume may be selected using CR_CACHE_VOLUME. The reviewed dependency-provenance retry succeeded; the original lock remains immutable. This subsequent qualification checks newly implemented scenario control dispatch, not another retry of the provenance failure. Stop on prerequisite failure and preserve evidence.

    .\run.ps1 -BackingDrive D

The wrapper verifies host and live engine state, clean source revision, physical disk and container inspect configuration before starting connected capped preparation or network-none runner; captures and exports evidence, checksums and ZIP to Downloads, then scoped down without removing volumes. Return that ZIP. No `-Execute` switch or CR test dispatcher exists.

## Portable standard Compose

From this directory, on an accepted native AMD64 cgroup-v2 Docker host with verified free disk and no other containers, set CR_RUN_ID (unique token), CR_START_EPOCH (UTC seconds immediately before build), CR_SOURCE_REVISION (clean checkout HEAD), CR_HOST_FREE_BYTES (physical backing drive actual bytes), CR_MODE=qualify. Inspect actual host and each service as in Windows wrapper; use exact profile limits, enforce 40 min preparation and 40 min qualification, 120 min aggregate. On POSIX use an equivalent bounded timeout mechanism and capture all host exit codes and metadata; raw commands alone do not enforce host deadlines.

    docker compose --profile bootstrap build prepare
    docker compose create --no-build --force-recreate prepare
    docker compose up --no-build --no-recreate --exit-code-from prepare prepare
    docker compose --profile offline create --no-build --force-recreate runner
    docker compose --profile offline up --no-build --no-recreate --exit-code-from runner runner

Stop on any failed prerequisite or nonzero preparation exit. Inspect actual service resource/security envelope and OOM state; runner network none. Copy from last created service (replace RUN_ID) before scoped down; if prepare fails use prepare rather than runner:

    docker compose --profile offline cp runner:/evidence/RUN_ID/. ./community-results/RUN_ID/
    docker compose --profile offline down

Retain named state/evidence volumes. No global prune, no down -v, no shared infrastructure changes. For official evidence, capture host metadata and physical disk evidence and enforce compressed 250 MiB cap. Do not publish raw paths or credentials.

## Qualification boundary

The package includes all eleven unit and eleven functional candidate case methods; the qualification path runs native identity and existing named controls plus real loopback baseline and 44 isolated scenario-specific baseline-only executions (N/R, no C). Actual pinned native runner controls are ForwarderMiddlewareTests.Invoke_Works, NoDestinations_503 and three PassiveHealthCheckMiddlewareTests enabled/disabled/no-selected-destination controls on both versions. Successful qualification still requires review of actual logs, exact identity, dependency graph and limits. Qualification uses all four lanes, writes 132 NOT RUN rows (44 combinations x 3 repetitions), zero scientific assertions. Review full-harness compilation and baseline evidence, then complete the scientific runner gates under existing authorization before assertions. No product fixes.
