# Create a hash-bound review receipt only from an actual fresh inventory and
# separately reviewed storage/cache/host evidence. No Docker or workload action.
[CmdletBinding()]
param(
 [Parameter(Mandatory=$true)][string]$Inventory,
 [Parameter(Mandatory=$true)][string]$OutputFile,
 [Parameter(Mandatory=$true)][ValidatePattern('^[0-9a-f]{40}$')][string]$ImplementationRevision,
 [Parameter(Mandatory=$true)][ValidatePattern('^[A-Za-z]$')][string]$BackingDrive,
 [Parameter(Mandatory=$true)][ValidateRange(1,9223372036854775807)][long]$ReserveFloorBytes,
 [Parameter(Mandatory=$true)][ValidateRange(1,60)][int]$ConsecutivePagingLimit,
 [Parameter(Mandatory=$true)][ValidateRange(1,1024)][int]$MaxProcessorQueue,
 [Parameter(Mandatory=$true)][ValidateRange(1,60)][int]$ConsecutiveCpuPressureLimit,
 [Parameter(Mandatory=$true)][switch]$ConfirmReviewedInventoryArchiveBackingAndGuestStorage
)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
if(-not $ConfirmReviewedInventoryArchiveBackingAndGuestStorage){throw 'Independent evidence review required'}
$i=Get-Content -LiteralPath $Inventory -Raw|ConvertFrom-Json
$now=[DateTimeOffset]::UtcNow
$observed=[DateTimeOffset]::Parse($i.utc)
if($i.status -ne 'INVENTORY_ONLY_REVIEW_REQUIRED' -or $i.runningContainers -ne 0 -or
 $observed -gt $now -or ($now-$observed).TotalMinutes -gt 15 -or $i.backingFreeBytes -lt 40GB -or
 $i.reservationId -in @('8C1-QUAL-20261203-01','8C1-QUAL-20261204-02','8C1-QUAL-20261204-03','8C1-QUAL-20261204-04','8C1-QUAL-20261204-05') -or $i.phase -notin @('Prepare','Qualify','Science') -or
 $i.grantRevision -notmatch '^[0-9a-f]{40}$' -or @($i.hostPressureSamples).Count -lt 5 -or
 @($i.hostPressureSamples|Where-Object{[long]$_.availableBytes -lt $ReserveFloorBytes}).Count -ne 0){
 throw 'Inventory cannot support this receipt'
}
$root=Split-Path -Parent $PSScriptRoot
$head=(& git -C $root rev-parse HEAD).Trim()
if($LASTEXITCODE -ne 0 -or $head -ne $i.sourceRevision){throw 'Inventory checkout changed'}
& git -C $root merge-base --is-ancestor $ImplementationRevision $i.grantRevision
if($LASTEXITCODE -ne 0){throw 'Implementation not granted'}
if(Test-Path -LiteralPath $OutputFile){throw 'Receipt already exists; retain it'}
$receipt=[ordered]@{schema=1;reservation_id=$i.reservationId;grant_revision=$i.grantRevision;
 implementation_revision=$ImplementationRevision;phase=$i.phase;reviewed=$true;
 archive_integrity_verified=$true;backing_location_verified=$true;guest_storage_verified=$true;
 inventory_sha256=(Get-FileHash -LiteralPath $Inventory -Algorithm SHA256).Hash.ToLowerInvariant();
 backing_drive=$BackingDrive;reserve_floor_bytes=$ReserveFloorBytes;
 consecutive_paging_limit=$ConsecutivePagingLimit;max_processor_queue=$MaxProcessorQueue;
 consecutive_cpu_pressure_limit=$ConsecutiveCpuPressureLimit;
 valid_until_utc=$observed.AddMinutes(15).ToString('o')}
[IO.File]::WriteAllText($OutputFile,($receipt|ConvertTo-Json -Depth 5),[Text.UTF8Encoding]::new($false))
Get-FileHash -LiteralPath $OutputFile -Algorithm SHA256
