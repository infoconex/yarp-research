# Separate scientific execution entry. No authorization exists now.
# Do not invoke until complete source review, successful qualification, explicit
# owner go/no-go and fresh central scientific reservation.
[CmdletBinding()]
param(
 [Parameter(Mandatory=$true)][ValidatePattern('^8C1-SCI-[A-Za-z0-9_-]{1,64}$')][string]$ReservationId,
 [Parameter(Mandatory=$true)][ValidatePattern('^[0-9a-f]{40}$')][string]$GrantRevision,
 [Parameter(Mandatory=$true)][ValidatePattern('^[0-9a-f]{40}$')][string]$ImplementationRevision,
 [Parameter(Mandatory=$true)][ValidatePattern('^[0-9a-f]{40}$')][string]$QualificationRevision,
 [Parameter(Mandatory=$true)][ValidatePattern('^[0-9a-f]{40}$')][string]$OwnerApprovalRevision,
 [Parameter(Mandatory=$true)][ValidatePattern('^[a-z0-9_-]{8,48}$')][string]$RunId,
 [Parameter(Mandatory=$true)][string]$QualificationZip,
 [Parameter(Mandatory=$true)][string]$PreflightReceipt,
 [Parameter(Mandatory=$true)][ValidatePattern('^[0-9a-f]{64}$')][string]$PreflightReceiptSha256,
 [Parameter(Mandatory=$true)][string]$ExportDirectory,
 [Parameter(Mandatory=$true)][switch]$ConfirmReviewedPreflight
)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$harness=Join-Path $root 'harness'
$owned='docs/research/08c-experiment-execution/streaming'
$recordPath='docs/coordination/resource-reservations.md'
$Phase='Science';$hostEvidenceBytes=[long]0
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
function Ancestor([string]$older,[string]$newer){
 & git.exe -C $root merge-base --is-ancestor $older $newer
 Need ($LASTEXITCODE -eq 0) 'Required exact ancestry absent'
}
$release=ReadJson (Join-Path $harness 'release-status.json')
Need ($release.qualification_launch_enabled -eq $true -and $release.scientific_source_ready -eq $true -and
 $release.science_launch_enabled -eq $false) 'Scientific source hold'
Need $ConfirmReviewedPreflight 'Fresh reviewed preflight required'
$head=(GitText @('rev-parse','HEAD')).Trim()
$remote=(GitText @('ls-remote','--exit-code','origin','refs/heads/main')).Split([char]9)[0].Trim()
Need ($head -eq $remote -and -not (GitText @('status','--porcelain')).Trim()) 'Current clean main required'
Ancestor $ImplementationRevision $QualificationRevision
Ancestor $QualificationRevision $OwnerApprovalRevision
Ancestor $OwnerApprovalRevision $GrantRevision
Ancestor $GrantRevision $head
& git.exe -C $root diff --quiet $ImplementationRevision $head -- "$owned/harness" "$owned/tools" "$owned/data" "$owned/.dockerignore"
Need ($LASTEXITCODE -eq 0) 'Qualified source or accepted data changed'
$record=GitText @('show',"HEAD:$recordPath")
$grant=GitText @('show',"$($GrantRevision):$recordPath")
foreach($doc in @($record,$grant)){
 $active=@($doc -split '\r?\n'|Where-Object{$_ -match '^\|\s*[^|]+\|\s*[^|]+\|\s*[^|]+\|\s*ACTIVE\s*\|'})
 $prefix='^\|\s*'+[regex]::Escape($ReservationId)+'\s*\|\s*8C\.1\s*\|'
 Need ($active.Count -eq 1 -and $active[0] -match $prefix -and
  $active[0] -match 'scientific execution' -and $doc -match 'Current status: ACTIVE' -and
  $doc.Contains($ImplementationRevision) -and $doc.Contains($QualificationRevision) -and
  $doc.Contains($OwnerApprovalRevision)) 'Exact exclusive scientific grant absent'
}
$approvalText=GitText @('show',"$($OwnerApprovalRevision):$owned/science-go-no-go.json")
Need ((GitText @('show',"HEAD:$owned/science-go-no-go.json")) -eq $approvalText) 'Owner approval changed'
$approval=$approvalText|ConvertFrom-Json
Need ($approval.decision -eq 'APPROVE_S01_S06_SCIENTIFIC_EXECUTION' -and
 $approval.qualification_status -eq 'QUALIFIED' -and $approval.qualification_controls_passed -eq $true -and
 $approval.implementation_revision -eq $ImplementationRevision -and $approval.qualification_revision -eq $QualificationRevision -and
 $approval.feasibility -eq 'REVIEWED_PLANNING_ESTIMATES' -and
 $approval.qualification_run -match '^[a-z0-9_-]{8,48}$' -and $approval.qualification_run -ne $RunId -and
 $approval.image_id -match '^sha256:[0-9a-f]{64}$') 'Owner scientific go/no-go missing'
Need ((Hash $QualificationZip) -eq $approval.qualification_zip_sha256 -and
 (Get-Item -LiteralPath $QualificationZip).Length -eq [long]$approval.qualification_zip_bytes) 'Reviewed qualification archive mismatch'
Need ((Hash $PreflightReceipt) -eq $PreflightReceiptSha256) 'Reviewed preflight receipt changed'
$q=ReadJson $PreflightReceipt
Need ($q.reservation_id -eq $ReservationId -and $q.grant_revision -eq $GrantRevision -and
 $q.implementation_revision -eq $ImplementationRevision -and $q.phase -eq 'Science' -and
 $q.reviewed -eq $true -and $q.archive_integrity_verified -eq $true -and
 $q.backing_location_verified -eq $true -and $q.guest_storage_verified -eq $true -and
 [DateTimeOffset]::Parse($q.valid_until_utc) -gt [DateTimeOffset]::UtcNow) 'Incomplete or expired scientific preflight'
Need ($q.backing_drive -match '^[A-Za-z]$' -and [long]$q.reserve_floor_bytes -gt 0 -and
 [int]$q.consecutive_paging_limit -ge 1 -and [int]$q.max_processor_queue -ge 1 -and
 [int]$q.consecutive_cpu_pressure_limit -ge 1 -and $q.inventory_sha256 -match '^[0-9a-f]{64}$') 'Reviewed operational stop parameters required'
$project="yarp-8c1-sci-$RunId"
$qualifiedProject="yarp-8c1-$($approval.qualification_run)"
$tag=$qualifiedProject+':local';$stateVolumeName=$qualifiedProject+'_state'
$out=Join-Path (Resolve-Path -LiteralPath $ExportDirectory).Path $project
$gitRoot=(GitText @('rev-parse','--show-toplevel')).Replace('/','\').TrimEnd('\')
Need (-not $out.StartsWith($gitRoot+'\',[StringComparison]::OrdinalIgnoreCase) -and -not (Test-Path $out)) 'Fresh export directory outside checkout required'
$null=New-Item -ItemType Directory $out
$ev=Join-Path $out 'host';$tmp=Join-Path $out 'scratch'
$null=New-Item -ItemType Directory $ev,$tmp
$clock=[Diagnostics.Stopwatch]::StartNew()
$groupClock=$null # Reporting only.
$monitor=$true;$last=-100.0;$paging=0;$cpuPressure=0;$serial=0;$ownedActive=$false
$engineUncertain=$false;$launchAttempted=$false;$cleanupConfirmed=$false
$composeFile=Join-Path $harness 'compose.science.json'
$compose=@('compose','--project-name',$project,'-f',$composeFile,'--profile','science')
$template=ReadJson $composeFile
$env:LAB_PROJECT=$project;$env:LAB_RUN=$RunId;$env:LAB_IMAGE=$tag;$env:LAB_IMAGE_ID=$approval.image_id
$env:LAB_QUALIFIED_STATE=$stateVolumeName;$env:LAB_SECONDS='7200';$env:LAB_TRIAL='none';$env:LAB_GENERATION='1'
. (Join-Path $PSScriptRoot 'Host-Lifecycle.ps1')
function Retirement([string]$trial,[string]$boot){
 Need ($boot -match '^[0-9a-f]{32}$' -and $env:LAB_GENERATION -eq '1') 'Invalid retirement request'
 $oldId=Id 'proxy';$collectorId=Id 'collector'
 $requestPath=Join-Path $ev ($trial+'-retire-request.json')
 $null=DockerCall @('cp',"$($collectorId):/control/$trial/retire-request.json",$requestPath) 20
 $request=ReadJson $requestPath
 Need ($request.trial -eq $trial -and $request.old_boot -eq $boot -and $request.phase -in @('MidUpload','MidResponse')) 'Retirement binding mismatch'
 $timer=[Diagnostics.Stopwatch]::StartNew()
 do{
  Watch;$old=State 'proxy'
  if(-not $old.Running){break}
  Need ($timer.Elapsed.TotalSeconds -lt 8) 'Controlled old process retirement deadline'
  Start-Sleep -Milliseconds 100
 }while($true)
 Need ($old.ExitCode -eq 0 -and -not $old.OOMKilled) 'Old proxy did not retire cleanly'
 $logs=DockerCall @('logs','--tail','2000',$oldId) 20 -NoWatch
 WriteText (Join-Path $ev ($trial+'-retired-proxy.log')) ($logs.out+$logs.err)
 WriteJson (Join-Path $ev ($trial+'-retired-proxy.exit.json')) @{id=$oldId;exitCode=$old.ExitCode;oomKilled=$old.OOMKilled;finished=$old.FinishedAt}
 $null=DockerCall ($compose+@('rm','-f','proxy')) 20
 Need (-not (D @('ps','-aq','--filter',"id=$oldId"))) 'Old proxy container still exists'
 $env:LAB_GENERATION='2'
 CreateRoles @('proxy') ($trial+'-g2')
 StartRoles @('proxy') ($trial+'-g2')
 $newId=Id 'proxy';$new=State 'proxy'
 Need ($newId -ne $oldId -and $new.Running -and -not $new.OOMKilled) 'Fresh proxy process not running'
 $receipt=Join-Path $ev ($trial+'-retirement.json')
 WriteJson $receipt @{trial=$trial;old_boot=$boot;old_id=$oldId;new_id=$newId;old_exit_code=$old.ExitCode;
  old_oom=$old.OOMKilled;old_removed=$true;new_running=$new.Running}
 Stage 'collector' $receipt "/control/$trial/retirement.json"
}
function WaitScience([string]$trial,[string[]]$roles){
 $retired=$false;$timer=[Diagnostics.Stopwatch]::StartNew()
 while($true){
  Need ($timer.Elapsed.TotalSeconds -lt 7500) 'Individual trial safety watchdog'
  Watch;$running=0
  $log=DockerCall @('logs','--tail','20',(Id 'collector')) 20 -NoWatch
  $match=[regex]::Match(($log.out+$log.err),'SCIENCE_RETIRE_REQUEST '+[regex]::Escape($trial)+' ([0-9a-f]{32})')
  if($match.Success -and -not $retired){Retirement $trial $match.Groups[1].Value;$retired=$true}
  foreach($role in $roles){
   $s=State $role
   Need (-not $s.OOMKilled) 'OOM observed'
   if($s.Running){$running++}
   else{Need ($s.ExitCode -eq 0) "Scientific role failed: $role"}
  }
  if($running -eq 0){break}
  Start-Sleep -Milliseconds 100
 }
 WaitRoles $roles $trial
}
$problem=$null;$completed=$false;$scienceStarted=$false;$admissionSeconds=0;$scienceSeconds=0
$requests=[long]0;$traffic=[long]0;$completedTrials=0;$currentGroup=''
$groups=@('S01','S02','S03','S04','S05','S06')
$groupTimes=[ordered]@{}
try{
 EngineCheck;Watch
 Need ((D @('image','inspect','--format','{{.Id}}',$tag)) -eq $approval.image_id) 'Qualified image no longer exact'
 $volume=(D @('volume','inspect','--format','{{json .}}',$stateVolumeName))|ConvertFrom-Json
 Need ($volume.Driver -eq 'local' -and $volume.Labels.'com.docker.compose.project' -eq $qualifiedProject -and
  $volume.Labels.'com.docker.compose.volume' -eq 'state') 'Qualified state volume binding mismatch'
 Need (-not (D @('ps','-aq','--filter',"label=com.docker.compose.project=$project")) -and
  -not (D @('volume','ls','-q','--filter',"label=com.docker.compose.project=$project"))) 'Science run already exists; no retry'
 $recordFile=Join-Path $out 'reservation.md';WriteText $recordFile $record
 $approvalFile=Join-Path $out 'science-go-no-go.json';WriteText $approvalFile $approvalText
 $authFile=Join-Path $out 'science-authority.json'
 WriteJson $authFile @{run_id=$RunId;image_id=$approval.image_id;authority=@{
  reservation=$ReservationId;grant_revision=$GrantRevision;confirmed_main=$head;record_sha256=(Hash $recordFile);
  implementation_revision=$ImplementationRevision;qualification_revision=$QualificationRevision;
  owner_approval_revision=$OwnerApprovalRevision;approval_sha256=(Hash $approvalFile)}}
 CreateRoles @('admit') 'admit'
 Stage 'admit' $recordFile '/control/reservation.md'
 Stage 'admit' $approvalFile '/control/science-go-no-go.json'
 Stage 'admit' $authFile '/control/science-authority.json'
 StartRoles @('admit') 'admit';WaitRoles @('admit') 'admit'
 $admittedFile=Join-Path $ev 'science-admitted.json'
 $null=DockerCall @('cp',"$((Id 'admit')):/control/science-admitted.json",$admittedFile) 30
 $admitted=ReadJson $admittedFile;Need ($admitted.kind -eq 'SCIENCE_ADMITTED' -and $admitted.run_id -eq $RunId -and
  $admitted.reservation -eq $ReservationId) 'Scientific admission mismatch'
 $markerSha=Hash $admittedFile
 Down 'admit';$admissionSeconds=$clock.Elapsed.TotalSeconds
 $schedule=Import-Csv -LiteralPath (Join-Path $root 'data/scientific-schedule.csv')
 Need (@($schedule).Count -eq 2028) 'Frozen schedule count'
 $clock=[Diagnostics.Stopwatch]::StartNew();$last=-100.0;$scienceStarted=$true
 foreach($row in $schedule){
  if($row.group -ne $currentGroup){
   if($currentGroup){$groupTimes[$currentGroup]=$groupClock.Elapsed.TotalSeconds}
   Need ($row.group -in $groups -and -not $groupTimes.Contains($row.group)) 'Group order'
   $currentGroup=$row.group;$groupClock=[Diagnostics.Stopwatch]::StartNew()
  }
  Watch
  Need ([int]$row.sequence -eq $completedTrials+1 -and [int]$row.concurrency -le 4) 'Frozen sequence/concurrency'
  $requests+=[long]$row.total_requests;$traffic+=[long]$row.reserved_traffic_bytes
  Need ($requests -le 7632 -and $traffic -le 232926801408 -and
   $requests+[long]$approval.qualification_requests -le 9000 -and
   $traffic+[long]$approval.qualification_traffic_bytes -le 260GB) 'Package request/traffic cap'
  $trial="t$($row.sequence)-$($row.lane)-$($row.rep)"
  $env:LAB_TRIAL=$trial;$env:LAB_GENERATION='1'
  $roles=@('generator','sink-a','sink-b','collector');if($row.mode -ne 'direct'){$roles+=@('proxy')}
  $trialClock=[Diagnostics.Stopwatch]::StartNew()
  CreateRoles $roles $trial;StartRoles @('collector') $trial
  $stage=[Diagnostics.Stopwatch]::StartNew()
  while($true){
   Watch;$logs=DockerCall @('logs','--tail','20',(Id 'collector')) 20 -NoWatch
   if(($logs.out+$logs.err).Contains("SCIENCE_STAGED $trial")){break}
   $s=State 'collector';Need ($s.Running -and -not $s.OOMKilled -and $stage.Elapsed.TotalSeconds -lt 90) 'Scientific staging failed'
   Start-Sleep -Milliseconds 100
  }
  StartRoles @($roles|Where-Object{$_ -ne 'collector'}) $trial
  WaitScience $trial $roles
  $collectorReceiptPath=Join-Path $ev ($trial+'-collector-closed.json')
  $null=DockerCall @('cp',"$((Id 'collector')):/control/$trial/collector-trial-closed.json",$collectorReceiptPath) 20
  $receipt=ReadJson $collectorReceiptPath
  Need ($receipt.trial -eq $trial -and $receipt.sequence -eq [int]$row.sequence -and
   $receipt.marker_sha256 -eq $markerSha -and $receipt.continue_permitted -eq $true -and
   $receipt.status -in @('PASS','FAIL','PENDING_PAIR') -and [long]$receipt.cumulative_role_raw_bytes -lt 2GB) 'Scientific trial closure invalid'
  foreach($role in $roles){$s=State $role;Need (-not $s.Running -and -not $s.OOMKilled -and $s.ExitCode -eq 0) 'Actual role exit missing'}
  $hostReceipt=Join-Path $ev ($trial+'-host-closed.json')
  WriteJson $hostReceipt @{trial=$trial;sequence=[int]$row.sequence;marker_sha256=$markerSha;report_sha256=$receipt.report_sha256;
   continue_permitted=$true;all_owned_roles_exited=$true;cumulative_role_raw_bytes=$receipt.cumulative_role_raw_bytes;
   wall_seconds=$trialClock.Elapsed.TotalSeconds}
  Stage 'collector' $hostReceipt "/control/$trial/host-trial-closed.json"
  Down $trial;$completedTrials++
 }
 Need ($completedTrials -eq 2028 -and $requests -eq 7632 -and $traffic -eq 232926801408) 'Incomplete science enumeration'
 $groupTimes[$currentGroup]=$groupClock.Elapsed.TotalSeconds;$completed=$true
}catch{$problem=$_.Exception.Message;Write-Warning $problem}
finally{
 $monitor=$false
 try{Down 'final'}catch{if(-not $problem){$problem=$_.Exception.Message}}
 if($engineUncertain -or ($launchAttempted -and -not $cleanupConfirmed)){if(-not $problem){$problem='Engine termination or scoped cleanup unconfirmed'}}
 if($scienceStarted){$scienceSeconds=$clock.Elapsed.TotalSeconds
  if($currentGroup -and -not $groupTimes.Contains($currentGroup)){$groupTimes[$currentGroup]=$groupClock.Elapsed.TotalSeconds}}
 else{$admissionSeconds=$clock.Elapsed.TotalSeconds}
 WriteJson (Join-Path $ev 'host-final.json') @{schema=1;run=$RunId;reservation=$ReservationId;phase='Science';
  implementation_revision=$ImplementationRevision;qualification_revision=$QualificationRevision;owner_approval_revision=$OwnerApprovalRevision;
  grant_revision=$GrantRevision;preflight_sha256=$PreflightReceiptSha256;
  status=if($completed -and -not $problem){'COMPLETED'}else{'INCONCLUSIVE'};reason=$problem;
  completed_trials=$completedTrials;reserved_requests=$requests;reserved_traffic_bytes=$traffic;
  admission_seconds=$admissionSeconds;science_seconds=$scienceSeconds;science_planning_seconds=33000;group_seconds=$groupTimes;
  group_planning_seconds=@{S01=1800;S02=4200;S03=6600;S04=12900;S05=6000;S06=1500};
  cleanup_confirmed=$cleanupConfirmed;engine_uncertain=$engineUncertain;volumes_removed=$false}
}
 # Export only after scoped termination is verified.
if(-not $ownedActive -and $cleanupConfirmed -and -not $engineUncertain -and (Test-Path (Join-Path $out 'science-authority.json'))){
 $phaseEvidence=$ev;$ev=Join-Path $out 'export-host';$null=New-Item -ItemType Directory $ev
 $clock=[Diagnostics.Stopwatch]::StartNew();$groupClock=$null
 $launchAttempted=$false;$cleanupConfirmed=$false
 $monitor=$true;$last=-100.0;$paging=0;$cpuPressure=0;$env:LAB_TRIAL='none';$env:LAB_GENERATION='1'
 $exportProblem=$null
 try{
  Watch;CreateRoles @('export') 'export'
  Stage 'export' ($phaseEvidence+'\.' ) '/host'
  StartRoles @('export') 'export';WaitRoles @('export') 'export'
  $zip=Join-Path $out ($RunId+'.zip');$archive=Join-Path $out 'archive.json'
  $null=DockerCall @('cp',"$((Id 'export')):/evidence/export/$RunId.zip",$zip) 120
  $null=DockerCall @('cp',"$((Id 'export')):/evidence/export/archive.json",$archive) 30
  $meta=ReadJson $archive
  Need ($meta.verified -eq $true -and (Hash $zip) -eq $meta.zip_sha256 -and
   (Get-Item $zip).Length -eq $meta.zip_bytes -and $meta.zip_bytes+[long]$approval.qualification_zip_bytes -le 200MB -and
   $meta.raw_bytes_including_sums+[long]$approval.qualification_raw_bytes -le 2GB) 'Science export integrity or aggregate evidence cap'
  Write-Host "Evidence ZIP: $zip";Write-Host "SHA-256: $(Hash $zip)"
 }catch{$exportProblem=$_.Exception.Message;Write-Warning $exportProblem}
 finally{
  $monitor=$false;try{Down 'export'}catch{if(-not $exportProblem){$exportProblem=$_.Exception.Message}}
  if($engineUncertain -or -not $cleanupConfirmed){if(-not $exportProblem){$exportProblem='Export cleanup or engine termination unconfirmed'}}
  WriteJson (Join-Path $ev 'export-final.json') @{status=if($exportProblem){'INCONCLUSIVE'}else{'VERIFIED'};
   reason=$exportProblem;wall_seconds=$clock.Elapsed.TotalSeconds;planning_note='Shared admission/export/cleanup estimate 1500 seconds; not a ceiling';cleanup_confirmed=$cleanupConfirmed;engine_uncertain=$engineUncertain;volumes_removed=$false}
 }
 if($exportProblem -and -not $problem){$problem=$exportProblem}
}else{if(-not $problem){$problem='Safe export not established; retain local evidence'}}
if($problem){throw $problem}
Write-Host 'Scientific execution ended; independent evidence review and owner acceptance required.'
