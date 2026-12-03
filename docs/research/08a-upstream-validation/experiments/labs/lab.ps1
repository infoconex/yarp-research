param([Parameter(Mandatory=$true)][ValidateSet('check','build','run','status','report','export','stop','clean')][string]$Action)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$project = 'yarp-research-smoke'
$state = Join-Path $PSScriptRoot '.lab-state'
New-Item -ItemType Directory -Force $state | Out-Null
function D {
    & docker @args
    if ($LASTEXITCODE -ne 0) { throw "Docker failed ($LASTEXITCODE): $args" }
}
function LocalContext {
    if ($env:DOCKER_HOST -or $env:DOCKER_CONTEXT) { throw 'Clear DOCKER_HOST and DOCKER_CONTEXT overrides; select the local Docker context explicitly.' }
    $endpoint = D context inspect --format '{{.Endpoints.docker.Host}}'
    if ($endpoint -notmatch '^(npipe:|unix:)') { throw 'Use the local Docker Desktop engine, not a remote context.' }
}
function Check {
    LocalContext
    D version
    D compose version
    $info = (D info --format '{{json .}}' | ConvertFrom-Json)
    if ($info.OSType -ne 'linux' -or $info.Architecture -notin @('x86_64','amd64')) { throw 'Linux AMD64 Docker engine required; no emulation.' }
    $profile = (Get-Content (Join-Path $PSScriptRoot 'versions.json') -Raw | ConvertFrom-Json).smoke
    if ($info.NCPU -lt $profile.engineMinCpu -or $info.MemTotal -lt $profile.engineMinMemoryBytes) {
        throw "Foundation preflight requires at least $($profile.engineMinCpu) CPUs and 2 GiB usable engine RAM; observed $($info.NCPU) CPUs and $([math]::Round($info.MemTotal / 1GB, 2)) GiB. Experiment limits are separate."
    }
    Write-Host "Engine: $($info.OSType) $($info.Architecture), $($info.NCPU) CPUs, $($info.MemTotal) bytes RAM"
}
function LoadBase {
    LocalContext
    $p = Join-Path $state 'base-image.txt'
    if (!(Test-Path $p)) { throw 'Run build first.' }
    $env:LAB_BASE = (Get-Content $p -Raw).Trim()
    if ($env:LAB_BASE -notmatch '^ubuntu@sha256:[a-f0-9]{64}$') { throw 'Invalid base digest lock.' }
}
function C { D compose -f compose.yaml -p $project @args }
function ExportEvidence {
    $id = (C ps -a -q smoke | Select-Object -First 1)
    if (!$id) { throw 'No smoke container to export.' }
    $stamp = [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ')
    $dest = Join-Path $PSScriptRoot "results/$stamp"
    if (Test-Path $dest) { throw 'Evidence destination already exists.' }
    New-Item -ItemType Directory -Force $dest | Out-Null
    D inspect $id | Set-Content -Encoding utf8 (Join-Path $dest 'container-inspect.json')
    D version | Set-Content -Encoding utf8 (Join-Path $dest 'docker-version.txt')
    D compose version | Set-Content -Encoding utf8 (Join-Path $dest 'compose-version.txt')
    D info --format 'OS={{.OSType}} Arch={{.Architecture}} CPUs={{.NCPU}} Memory={{.MemTotal}} Kernel={{.KernelVersion}}' | Set-Content -Encoding utf8 (Join-Path $dest 'engine.txt')
    $actualImage = D inspect --format '{{.Image}}' $id
    D image inspect $actualImage | Set-Content -Encoding utf8 (Join-Path $dest 'image-inspect.json')
    $env:LAB_BASE | Set-Content -Encoding ascii (Join-Path $dest 'base-image.txt')
    & git rev-parse HEAD | Set-Content -Encoding ascii (Join-Path $dest 'research-revision.txt')
    if ($LASTEXITCODE -ne 0) { throw 'Cannot identify research revision.' }
    & git status --porcelain -- . | Set-Content -Encoding utf8 (Join-Path $dest 'lab-git-status.txt')
    if ($LASTEXITCODE -ne 0) { throw 'Cannot determine lab git status.' }
    & docker logs $id 2>&1 | Out-File -Encoding utf8 (Join-Path $dest 'container.log')
    D cp "$($id):/evidence/." $dest
    $sums = Join-Path $dest 'SHA256SUMS'
    if (!(Test-Path $sums)) { throw "Missing smoke checksums; evidence retained at $dest" }
    foreach ($line in Get-Content $sums) {
        if ($line -notmatch '^([a-f0-9]{64})  ([a-zA-Z0-9_.-]+)$') { throw 'Invalid checksum record.' }
        $expected = $Matches[1]; $name = $Matches[2]
        if ((Get-FileHash -Algorithm SHA256 (Join-Path $dest $name)).Hash.ToLowerInvariant() -ne $expected) { throw "Checksum mismatch: $name" }
    }
    Get-ChildItem $dest -File | Where-Object Name -ne 'EXPORT-SHA256SUMS' | Sort-Object Name | ForEach-Object {
        "$((Get-FileHash -Algorithm SHA256 $_.FullName).Hash.ToLowerInvariant())  $($_.Name)"
    } | Set-Content -Encoding ascii (Join-Path $dest 'EXPORT-SHA256SUMS')
    Write-Host "Evidence: $dest"
    Get-Content (Join-Path $dest 'smoke.json')
}
switch ($Action) {
    'check' { Check }
    'build' {
        Check
        $p = Join-Path $state 'base-image.txt'
        if (!(Test-Path $p)) {
            D pull --platform linux/amd64 ubuntu:24.04
            $digest = D image inspect ubuntu:24.04 --format '{{index .RepoDigests 0}}'
            if ($digest -notmatch '^ubuntu@sha256:[a-f0-9]{64}$') { throw 'Cannot resolve canonical Ubuntu digest.' }
            $digest | Set-Content -Encoding ascii $p
        }
        LoadBase
        D pull --platform linux/amd64 $env:LAB_BASE
        C config --quiet
        C build smoke
        D image inspect yarp-research-lab-base:local --format '{{.Id}}' | Set-Content -Encoding ascii (Join-Path $state 'built-image.txt')
    }
    'run' {
        Check; LoadBase
        $built = (Get-Content (Join-Path $state 'built-image.txt') -Raw).Trim()
        if ((D image inspect yarp-research-lab-base:local --format '{{.Id}}') -ne $built) { throw 'Base image tag changed; rebuild and review provenance.' }
        if (C ps -a -q smoke) { throw 'Prior smoke container exists; export then clean before rerunning.' }
        & docker compose -f compose.yaml -p $project up --no-build --abort-on-container-exit --exit-code-from smoke smoke
        $code = $LASTEXITCODE
        ExportEvidence
        if ($code -ne 0) { throw "Smoke failed: exit $code. Evidence retained." }
    }
    'status' { LoadBase; C ps -a }
    'report' { LoadBase; C logs --no-color smoke }
    'export' { LoadBase; ExportEvidence }
    'stop' { LoadBase; C stop smoke }
    'clean' { LoadBase; C down }
}

