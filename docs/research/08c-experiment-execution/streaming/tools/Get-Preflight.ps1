# Read-only Windows host/engine inventory. No containers created or changed.
# Run ONLY after central coordinator grants an active exclusive reservation.
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][ValidatePattern('^[0-9a-f]{40}$')][string]$GrantRevision,
    [Parameter(Mandatory=$true)][ValidateNotNullOrEmpty()][string]$ReservationId,
    [Parameter(Mandatory=$true)][ValidatePattern('^docs/coordination/[A-Za-z0-9/_\.-]+\.md$')][string]$GrantRecord,
    [Parameter(Mandatory=$true)][ValidatePattern('^[A-Za-z]:?$')][string]$BackingDrive,
    [ValidateSet('Prepare','Qualify','Science')][string]$Phase='Prepare',
    [Parameter(Mandatory=$true)][switch]$ConfirmActiveCentralGrant
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
if ($ReservationId -in @('8C1-QUAL-20261203-01','8C1-QUAL-20261204-02','8C1-QUAL-20261204-03','8C1-QUAL-20261204-04','8C1-QUAL-20261204-05')) { throw 'Historical or failed reservation retired; new identifier required' }
if ($GrantRecord -ne 'docs/coordination/resource-reservations.md') { throw 'Canonical reservation record required' }
if (-not $ConfirmActiveCentralGrant) { throw 'Central grant must be independently confirmed active' }
if ($GrantRecord.Contains('..')) { throw 'Invalid central record path' }
$root = Split-Path -Parent $PSScriptRoot
function GitText {
    param([string[]]$ArgsList)
    $result = & git -C $root @ArgsList
    if ($LASTEXITCODE -ne 0) { throw 'Git verification failed' }
    return ($result -join [Environment]::NewLine)
}
function DockerText {
    param([string[]]$ArgsList)
    $result = & docker @ArgsList
    if ($LASTEXITCODE -ne 0) { throw "Docker read-only check failed: $($ArgsList[0])" }
    return ($result -join [Environment]::NewLine)
}
$rev = (GitText @('rev-parse','HEAD')).Trim()
$remote=(GitText @('ls-remote','--exit-code','origin','refs/heads/main')).Split([char]9)[0].Trim()
if($rev -ne $remote){throw 'Current remote main required'}
& git -C $root merge-base --is-ancestor $GrantRevision $rev
if ($LASTEXITCODE -ne 0) { throw 'Checkout does not contain the supplied central grant' }
$record = GitText @('show',"$($GrantRevision):$GrantRecord")
if (-not $record.Contains($ReservationId) -or $record -notmatch '8C\.1') { throw 'Supplied grant record does not identify 8C.1 and token' }
# Current checked-out record must also have exactly one active table entry.
# This does not check live remote HEAD; separately confirm current main before any local session.
$current = GitText @('show',"HEAD:$GrantRecord")
$active = @($current -split '\r?\n' | Where-Object { $_ -match '^\|\s*[^|]+\|\s*[^|]+\|\s*[^|]+\|\s*ACTIVE\s*\|' })
$tokenPattern = '^\|\s*' + [regex]::Escape($ReservationId) + '\s*\|\s*8C\.1\s*\|'
if ($active.Count -ne 1 -or $active[0] -notmatch $tokenPattern -or
    $active[0] -notmatch $(if($Phase -eq 'Science'){'scientific execution'}else{'qualification'}) -or $active[0] -notmatch 'preflight') {
    throw 'No matching exclusive active qualification grant in checkout'
}
if ((GitText @('status','--porcelain')).Trim()) { throw 'Clean checkout required; preserve existing files' }
# The record check is not a distributed lock or current grant-status parser.
# Coordinator/owner confirmation is required; never infer active grant from historical text.
& (Join-Path $PSScriptRoot 'Test-Schedule.ps1')
$context = (DockerText @('context','show')).Trim()
$endpoint = (DockerText @('context','inspect',$context,'--format','{{.Endpoints.docker.Host}}')).Trim()
if ($endpoint -notmatch '^npipe://') { throw 'Expected local Windows Docker Desktop named pipe' }
if ($env:DOCKER_HOST -and $env:DOCKER_HOST -ne $endpoint) { throw 'Docker host override; confirm actual local engine' }
$engine = (DockerText @('info','--format','{{json .}}')) | ConvertFrom-Json
if ($engine.OSType -ne 'linux' -or $engine.Architecture -notin @('amd64','x86_64') -or
    [int]$engine.CgroupVersion -ne 2 -or [int]$engine.NCPU -lt 4 -or [long]$engine.MemTotal -lt 4GB) {
    throw 'Native Linux AMD64 cgroup v2 engine with at least the approved aggregate resources required'
}
if ($env:PROCESSOR_ARCHITECTURE -ne 'AMD64' -and $env:PROCESSOR_ARCHITEW6432 -ne 'AMD64') { throw 'Expected AMD64 host' }
$versions = (DockerText @('version','--format','{{json .}}')) | ConvertFrom-Json
$composeVersion = (DockerText @('compose','version','--short')).Trim()
$serverMatch = [regex]::Match([string]$versions.Server.Version,'^\d+\.\d+\.\d+')
$composeMatch = [regex]::Match($composeVersion,'^v?(\d+\.\d+\.\d+)')
if (-not $serverMatch.Success -or -not $composeMatch.Success -or
    [version]$serverMatch.Value -lt [version]'24.0.0' -or
    [version]$composeMatch.Groups[1].Value -lt [version]'2.24.0') { throw 'Engine/Compose version below accepted minimum or unrecognized' }
if ((DockerText @('ps','-q')).Trim()) { throw 'Competing running containers; do not stop them' }
$projects = (DockerText @('compose','ls','--all','--format','json')) | ConvertFrom-Json
$drive = Get-PSDrive -Name $BackingDrive.TrimEnd(':') -PSProvider FileSystem
if ([long]$drive.Free -lt 40GB) { throw 'Physical backing drive requires >=40 GiB free' }
$os = Get-CimInstance Win32_OperatingSystem
$cpu = Get-CimInstance Win32_ComputerSystem
$samples = @()
for ($i=0; $i -lt 5; $i++) {
    $m = Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
    $samples += [ordered]@{
        utc=[DateTimeOffset]::UtcNow.ToString('o')
        availableBytes=[long]$m.AvailableBytes
        committedBytes=[long]$m.CommittedBytes
        commitLimitBytes=[long]$m.CommitLimit
        pagesInputPerSec=[long]$m.PagesInputPersec
        pagesOutputPerSec=[long]$m.PagesOutputPersec
    }
    if ($i -lt 4) { Start-Sleep -Seconds 1 }
}
if ((DockerText @('ps','-q')).Trim()) { throw 'Container activity appeared during preflight; hold' }
# Do not expose volume names, local machine/user paths, context name or process names.
$volumeNames = (DockerText @('volume','ls','-q')) -split '\r?\n' | Where-Object { $_ }
[ordered]@{
    status='INVENTORY_ONLY_REVIEW_REQUIRED'
    reservationId=$ReservationId; grantRevision=$GrantRevision; sourceRevision=$rev; phase=$Phase
    utc=[DateTimeOffset]::UtcNow.ToString('o')
    hostLogicalProcessors=[int]$cpu.NumberOfLogicalProcessors
    hostVisiblePhysicalBytes=[long]$os.TotalVisibleMemorySize*1024
    hostFreePhysicalBytes=[long]$os.FreePhysicalMemory*1024
    engineOS=$engine.OSType; engineArchitecture=$engine.Architecture
    engineCpu=[int]$engine.NCPU; engineRamBytes=[long]$engine.MemTotal
    cgroupVersion=$engine.CgroupVersion; cgroupDriver=$engine.CgroupDriver
    kernelVersion=$engine.KernelVersion; dockerServerVersion=$versions.Server.Version
    composeVersion=$composeVersion; runningContainers=0
    composeProjectCount=@($projects | Where-Object { $null -ne $_ }).Count
    retainedVolumeCount=@($volumeNames).Count
    backingDriveOwnerConfirmed=$true; backingFreeBytes=[long]$drive.Free
    hostPressureSamples=$samples
    note='Nominal checks only; backing location, cache integrity, engine storage, reserve rationale and live resource enforcement need review. No container launched.'
} | ConvertTo-Json -Depth 6
