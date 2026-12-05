# Candidate; never invoke during suspension. No science mode.
[CmdletBinding()]
param(
 [Parameter(Mandatory=$true)][ValidateSet('Prepare','Qualify')][string]$Phase,
 [Parameter(Mandatory=$true)][ValidatePattern('^8C1-QUAL-[A-Za-z0-9_-]{1,64}$')][string]$ReservationId,
 [Parameter(Mandatory=$true)][ValidatePattern('^[0-9a-f]{40}$')][string]$GrantRevision,
 [Parameter(Mandatory=$true)][ValidatePattern('^[0-9a-f]{40}$')][string]$ImplementationRevision,
 [Parameter(Mandatory=$true)][ValidatePattern('^[a-z0-9_-]{8,48}$')][string]$RunId,
 [Parameter(Mandatory=$true)][string]$PreflightReceipt,
 [Parameter(Mandatory=$true)][ValidatePattern('^[0-9a-f]{64}$')][string]$PreflightReceiptSha256,
 [Parameter(Mandatory=$true)][string]$ExportDirectory,
 [ValidatePattern('^[0-9a-f]{64}$')][string]$PreparedReportSha256,
 [Parameter(Mandatory=$true)][switch]$ConfirmReviewedPreflight
)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$harness=Join-Path $root 'harness'
$owned='docs/research/08c-experiment-execution/streaming'
$recordPath='docs/coordination/resource-reservations.md'
function Need($ok,[string]$why){if(-not $ok){throw $why}}
function Hash([string]$path){(Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant()}
function ReadJson([string]$path){Get-Content -Raw -LiteralPath $path|ConvertFrom-Json}
function WriteText([string]$path,[string]$value){
 Need (-not (Test-Path -LiteralPath $path)) 'Retained evidence must not be overwritten'
 [IO.File]::WriteAllText($path,$value,[Text.UTF8Encoding]::new($false))
 $script:hostEvidenceBytes+=[Text.Encoding]::UTF8.GetByteCount($value)
 Need ($script:hostEvidenceBytes -le 128MB) 'Host evidence suballocation'
}
function WriteJson([string]$path,$value){WriteText $path ($value|ConvertTo-Json -Depth 100)}
function GitText([string[]]$argv){
 $result=& git.exe -C $root @argv
 Need ($LASTEXITCODE -eq 0) 'Git verification failed'
 $result -join [char]10
}
$release=ReadJson (Join-Path $harness 'release-status.json')
Need ($release.qualification_launch_enabled -eq $true -and $release.science_launch_enabled -eq $false) 'Static implementation hold'
Need ($ReservationId -notin @('8C1-QUAL-20261203-01','8C1-QUAL-20261204-02','8C1-QUAL-20261204-03','8C1-QUAL-20261204-04','8C1-QUAL-20261204-05') -and $RunId -notin @('20261204t202655z','20261205t032601812z','20261205t045258755z') -and $ConfirmReviewedPreflight) 'New grant, run and reviewed preflight required'
$head=(GitText @('rev-parse','HEAD')).Trim()
$remote=(GitText @('ls-remote','--exit-code','origin','refs/heads/main')).Split([char]9)[0].Trim()
Need ($head -eq $remote -and -not (GitText @('status','--porcelain')).Trim()) 'Current clean main required'
& git.exe -C $root merge-base --is-ancestor $ImplementationRevision $GrantRevision
Need ($LASTEXITCODE -eq 0) 'Implementation is not grant ancestor'
& git.exe -C $root merge-base --is-ancestor $GrantRevision $head
Need ($LASTEXITCODE -eq 0) 'Grant is not current main ancestor'
& git.exe -C $root diff --quiet $ImplementationRevision $head -- "$owned/harness" "$owned/tools" "$owned/data" "$owned/.dockerignore"
Need ($LASTEXITCODE -eq 0) 'Granted code or data changed'
$record=GitText @('show',"HEAD:$recordPath")
$grant=GitText @('show',"$($GrantRevision):$recordPath")
foreach($doc in @($record,$grant)){
 $active=@($doc -split '\r?\n'|Where-Object{$_ -match '^\|\s*[^|]+\|\s*[^|]+\|\s*[^|]+\|\s*ACTIVE\s*\|'})
 $prefix='^\|\s*'+[regex]::Escape($ReservationId)+'\s*\|\s*8C\.1\s*\|'
 Need ($active.Count -eq 1 -and $active[0] -match $prefix -and $active[0] -match 'preflight' -and
  $active[0] -match 'preparation' -and $active[0] -match 'qualification' -and
  $active[0] -notmatch 'science|scientific' -and $doc -match 'Current status: ACTIVE') 'Exclusive qualification grant absent'
}
Need ($grant.Contains($ImplementationRevision)) 'Grant must bind reviewed implementation'
Need ((Hash $PreflightReceipt) -eq $PreflightReceiptSha256) 'Reviewed preflight receipt changed'
$q=ReadJson $PreflightReceipt
Need ($q.reservation_id -eq $ReservationId -and $q.grant_revision -eq $GrantRevision -and
 $q.implementation_revision -eq $ImplementationRevision -and $q.phase -eq $Phase -and
 $q.reviewed -eq $true -and $q.archive_integrity_verified -eq $true -and
 $q.backing_location_verified -eq $true -and $q.guest_storage_verified -eq $true -and
 [DateTimeOffset]::Parse($q.valid_until_utc) -gt [DateTimeOffset]::UtcNow) 'Missing or expired review'
Need ($q.backing_drive -match '^[A-Za-z]$' -and [long]$q.reserve_floor_bytes -gt 0 -and
 [int]$q.consecutive_paging_limit -ge 1 -and [int]$q.max_processor_queue -ge 1 -and
 [int]$q.consecutive_cpu_pressure_limit -ge 1 -and $q.inventory_sha256 -match '^[0-9a-f]{64}$') 'Reviewed resource stop parameters required'
$project="yarp-8c1-$RunId";$tag=$project+':local'
$out=Join-Path (Resolve-Path -LiteralPath $ExportDirectory).Path $project
$gitRoot=(GitText @('rev-parse','--show-toplevel')).Replace('/','\').TrimEnd('\')
Need (-not $out.StartsWith($gitRoot+'\',[StringComparison]::OrdinalIgnoreCase)) 'Export outside checkout required'
if($Phase -eq 'Prepare'){Need (-not (Test-Path $out)) 'Run already exists';$null=New-Item -ItemType Directory $out}
else{Need (Test-Path $out -PathType Container) 'Missing prepared run'}
$phaseDir=Join-Path $out $Phase.ToLowerInvariant()
Need (-not (Test-Path $phaseDir)) 'Phase already attempted'
$null=New-Item -ItemType Directory $phaseDir
$ev=Join-Path $phaseDir 'evidence';$null=New-Item -ItemType Directory $ev
$tmp=Join-Path $phaseDir 'scratch';$null=New-Item -ItemType Directory $tmp
$clock=[Diagnostics.Stopwatch]::StartNew() # Actual elapsed time, not a phase ceiling.
$monitor=$true;$last=-100.0;$paging=0;$cpuPressure=0;$serial=0;$ownedActive=$false
$engineUncertain=$false;$launchAttempted=$false;$cleanupConfirmed=$false
$composeFile=Join-Path $harness 'compose.qualification.json'
$compose=@('compose','--project-name',$project,'-f',$composeFile,'--profile','qualification')
$template=ReadJson $composeFile
$env:LAB_PROJECT=$project;$env:LAB_RUN=$RunId;$env:LAB_IMAGE=$tag
$env:LAB_IMAGE_ID='pending';$env:LAB_SECONDS='7200';$env:LAB_TRIAL='none' # Independent per-trial safety watchdog only.
$stateVolumeName=$project+'_state';$hostEvidenceBytes=[long]0
. (Join-Path $PSScriptRoot 'Host-Lifecycle.ps1')
$problem=$null;$completed=$false
try{
 EngineCheck;Watch
 Need (-not (D @('ps','-aq','--filter',"label=com.docker.compose.project=$project")) -and
  -not (D @('network','ls','-q','--filter',"label=com.docker.compose.project=$project"))) 'Existing owned containers or networks; no retry'
 if($Phase -eq 'Prepare'){
  Need (-not (D @('volume','ls','-q','--filter',"label=com.docker.compose.project=$project"))) 'Existing owned volumes'
  $script:launchAttempted=$true
  $b=DockerCall @('build','--platform','linux/amd64','--file',(Join-Path $harness 'Dockerfile.candidate'),'--tag',$tag,$root) 1800
  WriteText (Join-Path $ev 'bootstrap.log') ($b.out+$b.err)
  $env:LAB_IMAGE_ID=D @('image','inspect','--format','{{.Id}}',$tag)
  Need ($env:LAB_IMAGE_ID -match '^sha256:[0-9a-f]{64}$') 'Actual image missing'
  $config=Join-Path $out 'configuration.json'
  WriteJson $config @{schema=1;compose_sha256=(Hash $composeFile);dockerfile_sha256=(Hash (Join-Path $harness 'Dockerfile.candidate'));
   implementation_revision=$ImplementationRevision;project=$project;limits=(ReadJson (Join-Path $harness 'inputs.json')).limits}
  $recordFile=Join-Path $out 'reservation.md';WriteText $recordFile $record
  $auth=Join-Path $out 'authority.json'
  WriteJson $auth @{run_id=$RunId;image_id=$env:LAB_IMAGE_ID;configuration_sha256=(Hash $config);
   authority=@{reservation=$ReservationId;grant_revision=$GrantRevision;confirmed_main=$head;current_record_sha256=(Hash $recordFile);implementation_revision=$ImplementationRevision}}
  CreateRoles @('prepare') 'prepare'
  Stage 'prepare' $config '/control/configuration.json';Stage 'prepare' $recordFile '/control/reservation.md';Stage 'prepare' $auth '/control/authority.json'
  StartRoles @('prepare') 'prepare';WaitRoles @('prepare') 'prepare'
  $reportPath=Join-Path $out 'prepared-report.json'
  $null=DockerCall @('cp',"$((Id 'prepare')):/evidence/prepared-report.json",$reportPath) 30
  $report=ReadJson $reportPath
  Need ($report.status -eq 'PREPARED_NOT_QUALIFIED' -and $report.run -eq $RunId) 'Invalid prepared report'
  $reviewFolder=Join-Path $out 'prepared-review';$null=New-Item -ItemType Directory $reviewFolder
  foreach($flavor in @($RunId,($RunId+'-cold'))){
   foreach($lane in @('S','M')){
    $dest=Join-Path $reviewFolder "$flavor-$lane.json"
    $null=DockerCall @('cp',"$((Id 'prepare')):/state/runs/$flavor/$lane/build-identity.json",$dest) 30
   }
  }
  Down 'prepare'
 }else{
  $prior=ReadJson (Join-Path $out 'prepare/evidence/host-final.json')
  Need ($prior.run -eq $RunId -and $prior.reservation -eq $ReservationId -and $prior.phase -eq 'Prepare' -and
   $prior.implementation_revision -eq $ImplementationRevision -and $prior.grant_revision -eq $GrantRevision -and
   $prior.status -eq 'COMPLETED' -and $prior.cleanup_confirmed -eq $true -and $prior.engine_uncertain -eq $false) 'Prepared host completion and scoped cleanup review required'
  $auth=ReadJson (Join-Path $out 'authority.json')
  Need ($auth.authority.reservation -eq $ReservationId -and $auth.authority.grant_revision -eq $GrantRevision -and
   $auth.authority.implementation_revision -eq $ImplementationRevision -and $auth.run_id -eq $RunId -and
   (Get-Content -Raw (Join-Path $out 'reservation.md')) -eq $record -and
   $auth.configuration_sha256 -eq (Hash (Join-Path $out 'configuration.json'))) 'Prepared binding changed'
  $env:LAB_IMAGE_ID=D @('image','inspect','--format','{{.Id}}',$tag)
  Need ($env:LAB_IMAGE_ID -eq $auth.image_id) 'Prepared image changed'
  $reportPath=Join-Path $out 'prepared-report.json';$report=ReadJson $reportPath
  Need ($PreparedReportSha256 -and (Hash $reportPath) -eq $PreparedReportSha256 -and $report.status -eq 'PREPARED_NOT_QUALIFIED' -and
   $report.run -eq $RunId) 'Exact prepared evidence review required'
  $review=Join-Path $out 'prepared-acceptance.json';WriteJson $review @{run=$RunId;reservation=$ReservationId;marker_sha256=$report.marker_sha256;reviewed=$true}
  CreateRoles @('admit') 'admit';Stage 'admit' $review '/control/prepared-acceptance.json'
  StartRoles @('admit') 'admit';WaitRoles @('admit') 'admit';Down 'admit'
  $catalog=ReadJson (Join-Path $harness 'qualification-trials.json')
  Need (@($catalog.trials).Count -eq 18 -and $catalog.scope -eq 'QUALIFICATION_ONLY_NOT_AUTHORITY') 'Qualification catalog'
  $requests=0;$traffic=[long]0
  foreach($trial in $catalog.trials){
   Watch
   Need ($trial.group -eq 'Q00' -and -not $trial.execution_permitted -and $trial.explicit_proxy_replay -eq 0) 'Science denied'
   $requests+=[int]$trial.reserved_requests;$traffic+=[long]$trial.reserved_traffic_bytes
   Need ($requests -le 256 -and $traffic -le 16GB -and [int]$trial.concurrency -le 4) 'Qualification budget'
   $env:LAB_TRIAL=$trial.trial;$roles=@($trial.roles)
   $trialClock=[Diagnostics.Stopwatch]::StartNew()
   CreateRoles $roles $trial.trial;StartRoles @('collector') $trial.trial
   $timer=[Diagnostics.Stopwatch]::StartNew()
   while($true){
    Watch;$logs=DockerCall @('logs','--tail','20',(Id 'collector')) 20 -NoWatch
    if(($logs.out+$logs.err).Contains("QUALIFICATION_STAGED $($trial.trial)")){break}
    $s=State 'collector';Need ($s.Running -and -not $s.OOMKilled -and $timer.Elapsed.TotalSeconds -lt 90) 'Collector staging failed'
    Start-Sleep -Milliseconds 100
   }
   StartRoles @($roles|Where-Object{$_ -ne 'collector'}) $trial.trial
   WaitRoles $roles $trial.trial;Down $trial.trial
   WriteJson (Join-Path $ev ($trial.trial+"-wall.json")) @{trial=$trial.trial;wall_seconds=$trialClock.Elapsed.TotalSeconds}
  }
  Need ($requests -eq 116 -and $traffic -eq 11345428480) 'Incomplete qualification enumeration'
 }
 $completed=$true
}catch{$problem=$_.Exception.Message;Write-Warning $problem}
finally{
 $monitor=$false
 try{Down 'final'}catch{if(-not $problem){$problem=$_.Exception.Message};Write-Warning $_.Exception.Message}
 if($engineUncertain -or ($launchAttempted -and -not $cleanupConfirmed)){if(-not $problem){$problem='Engine termination or scoped cleanup unconfirmed'}}
 WriteJson (Join-Path $ev 'host-final.json') @{schema=1;run=$RunId;reservation=$ReservationId;phase=$Phase;
  implementation_revision=$ImplementationRevision;grant_revision=$GrantRevision;
  status=if($completed -and -not $problem){'COMPLETED'}else{'INCONCLUSIVE'};reason=$problem;
  wall_seconds=$clock.Elapsed.TotalSeconds;planning_seconds=if($Phase -eq 'Prepare'){2400}else{900};preflight_sha256=$PreflightReceiptSha256;
  cleanup_confirmed=$cleanupConfirmed;engine_uncertain=$engineUncertain;
  reserve_floor_bytes=$q.reserve_floor_bytes;consecutive_paging_limit=$q.consecutive_paging_limit;
  max_processor_queue=$q.max_processor_queue;consecutive_cpu_pressure_limit=$q.consecutive_cpu_pressure_limit}
}
# Export only after all traffic-producing roles have stopped. Separate
# export operation with independent stall/command guards; retain volumes on failure.
if($Phase -eq 'Qualify' -and $cleanupConfirmed -and -not $engineUncertain -and -not $ownedActive -and $env:LAB_IMAGE_ID -match '^sha256:[0-9a-f]{64}$'){
 $phaseEvidence=$ev
 $exportFolder=Join-Path $out 'export';$null=New-Item -ItemType Directory $exportFolder
 $ev=Join-Path $exportFolder 'host';$null=New-Item -ItemType Directory $ev
 $clock=[Diagnostics.Stopwatch]::StartNew();$last=-100.0;$paging=0;$cpuPressure=0;$monitor=$true
 $launchAttempted=$false;$cleanupConfirmed=$false
 $env:LAB_TRIAL='none'
 $exportProblem=$null
 try{
  Watch
  CreateRoles @('export') 'export'
  Stage 'export' ($phaseEvidence+'\.') '/host'
  Stage 'export' (Join-Path $out 'prepare/evidence') '/host/prepare'
  StartRoles @('export') 'export';WaitRoles @('export') 'export'
  $zip=Join-Path $exportFolder ($RunId+'.zip')
  $archive=Join-Path $exportFolder 'archive.json'
  $null=DockerCall @('cp',"$((Id 'export')):/evidence/export/$RunId.zip",$zip) 120
  $null=DockerCall @('cp',"$((Id 'export')):/evidence/export/archive.json",$archive) 30
  $meta=ReadJson $archive
  Need ($meta.verified -eq $true -and (Get-Item $zip).Length -le 200MB -and
   (Hash $zip) -eq $meta.zip_sha256 -and (Get-Item $zip).Length -eq $meta.zip_bytes) 'Copied ZIP integrity mismatch'
  Write-Host "Evidence ZIP: $zip"
  Write-Host "SHA-256: $(Hash $zip)"
 }catch{$exportProblem=$_.Exception.Message;Write-Warning $exportProblem}
 finally{
  $monitor=$false
  try{Down 'export'}catch{if(-not $exportProblem){$exportProblem=$_.Exception.Message}}
  if($engineUncertain -or -not $cleanupConfirmed){if(-not $exportProblem){$exportProblem='Export cleanup or engine termination unconfirmed'}}
  WriteJson (Join-Path $ev 'export-final.json') @{status=if($exportProblem){'INCONCLUSIVE'}else{'VERIFIED'};
   reason=$exportProblem;wall_seconds=$clock.Elapsed.TotalSeconds;planning_seconds=1500;cleanup_confirmed=$cleanupConfirmed;engine_uncertain=$engineUncertain;volumes_removed=$false}
 }
 if($exportProblem -and -not $problem){$problem=$exportProblem}
}
if($problem){throw $problem}
if($Phase -eq 'Prepare'){Write-Host "Prepared report SHA-256: $(Hash $reportPath). Review report and host-final cleanup evidence before qualification."}
if($Phase -eq 'Qualify'){Write-Host 'Qualification evidence and export-final cleanup review required. Science disabled.'}
