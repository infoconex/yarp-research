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
}
function WriteJson([string]$path,$value){WriteText $path ($value|ConvertTo-Json -Depth 100)}
function GitText([string[]]$argv){
 $result=& git.exe -C $root @argv
 Need ($LASTEXITCODE -eq 0) 'Git verification failed'
 $result -join [char]10
}
$release=ReadJson (Join-Path $harness 'release-status.json')
Need ($release.qualification_launch_enabled -eq $true -and $release.science_launch_enabled -eq $false) 'Static implementation hold'
Need ($ReservationId -ne '8C1-QUAL-20261203-01' -and $ConfirmReviewedPreflight) 'New grant and reviewed preflight required'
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
$clock=[Diagnostics.Stopwatch]::StartNew();$limit=if($Phase -eq 'Prepare'){2400}else{900}
$monitor=$true;$last=-100.0;$paging=0;$cpuPressure=0;$serial=0;$ownedActive=$false
$composeFile=Join-Path $harness 'compose.qualification.json'
$compose=@('compose','--project-name',$project,'-f',$composeFile,'--profile','qualification')
$template=ReadJson $composeFile
$env:LAB_PROJECT=$project;$env:LAB_RUN=$RunId;$env:LAB_IMAGE=$tag
$env:LAB_IMAGE_ID='pending';$env:LAB_SECONDS=[string]$limit;$env:LAB_TRIAL='none'
function Remaining{[Math]::Floor($limit-$clock.Elapsed.TotalSeconds)}
function DockerCall([string[]]$argv,[double]$seconds=20,[switch]$NoWatch,[switch]$AllowNonzero){
 if(-not $NoWatch){$seconds=[Math]::Min($seconds,(Remaining))}
 Need ($seconds -gt 0) 'Phase wall cap exhausted'
 $script:serial++
 $prefix=Join-Path $tmp ("cmd-"+$script:serial)
 $stdout=$prefix+'.out';$stderr=$prefix+'.err'
 $quoted=@($argv|ForEach-Object{
  if($_ -match '"'){throw 'Unexpected quote in argument'}
  if($_ -match '\s' -or $_ -eq ''){'"'+($_ -replace '(\\+)$','$1$1')+'"'}else{$_}
 })
 $opts=@{FilePath='docker.exe';ArgumentList=($quoted -join ' ');WorkingDirectory=$root;NoNewWindow=$true;
  RedirectStandardOutput=$stdout;RedirectStandardError=$stderr;PassThru=$true}
 $proc=Start-Process @opts;$timer=[Diagnostics.Stopwatch]::StartNew()
 try{
  while(-not $proc.WaitForExit(250)){
   Need ($timer.Elapsed.TotalSeconds -lt $seconds) 'Docker operation deadline'
   if(-not $NoWatch){Watch}
   foreach($f in @($stdout,$stderr)){if(Test-Path $f){Need ((Get-Item $f).Length -le 16MB) 'Command output cap'}}
  }
  $proc.WaitForExit()
  $result=@{code=$proc.ExitCode;out=[IO.File]::ReadAllText($stdout);err=[IO.File]::ReadAllText($stderr)}
  Need ($result.out.Length -le 16MB -and $result.err.Length -le 16MB) 'Command output cap'
  if($result.code -ne 0 -and -not $AllowNonzero){throw "Docker command failed: $($argv[0])"}
  return $result
 }catch{if(-not $proc.HasExited){& taskkill.exe /PID $proc.Id /T /F 2>&1|Out-Null};throw}
 finally{
  if($proc.HasExited -and $proc.ExitCode -eq 0){Remove-Item -LiteralPath $stdout,$stderr -Force -ErrorAction SilentlyContinue}
  $proc.Dispose()
 }
}
function D([string[]]$argv){(DockerCall $argv 20 -NoWatch).out.Trim()}
function Lines([string]$s){@($s -split '\r?\n'|Where-Object{$_})}
function Watch{
 if(-not $script:monitor){return}
 Need ((Remaining) -gt 0) 'Phase deadline'
 if($clock.Elapsed.TotalSeconds-$script:last -lt 1){return};$script:last=$clock.Elapsed.TotalSeconds
 $drive=Get-PSDrive -Name $q.backing_drive -PSProvider FileSystem
 $m=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
 $s=Get-CimInstance Win32_PerfFormattedData_PerfOS_System
 $cpu=Get-CimInstance Win32_PerfFormattedData_PerfOS_Processor -Filter "Name='_Total'"
 $all=@(Lines (D @('ps','-q')));$ours=@(Lines (D @('ps','-q','--filter',"label=com.docker.compose.project=$project")))
 $other=@($all|Where-Object{$_ -notin $ours})
 $sample=@{utc=[DateTimeOffset]::UtcNow.ToString('o');elapsed_seconds=$clock.Elapsed.TotalSeconds;
  available_bytes=[long]$m.AvailableBytes;committed_bytes=[long]$m.CommittedBytes;commit_limit_bytes=[long]$m.CommitLimit;
  pages_input_per_sec=[long]$m.PagesInputPersec;pages_output_per_sec=[long]$m.PagesOutputPersec;
  cpu_percent=[int]$cpu.PercentProcessorTime;processor_queue=[int]$s.ProcessorQueueLength;
  backing_free_bytes=[long]$drive.Free;owned_running=$ours.Count;other_running=$other.Count}
 [IO.File]::AppendAllText((Join-Path $ev 'host-metrics.jsonl'),($sample|ConvertTo-Json -Compress)+[char]10,[Text.UTF8Encoding]::new($false))
 Need ($other.Count -eq 0) 'Competing workload; stop only owned package'
 Need ([long]$drive.Free -ge 40GB -and [long]$m.AvailableBytes -ge [long]$q.reserve_floor_bytes) 'Storage or reserve breached'
 if([long]$m.PagesOutputPersec -gt 0){$script:paging++}else{$script:paging=0}
 if([int]$s.ProcessorQueueLength -gt [int]$q.max_processor_queue){$script:cpuPressure++}else{$script:cpuPressure=0}
 Need ($script:paging -lt [int]$q.consecutive_paging_limit -and $script:cpuPressure -lt [int]$q.consecutive_cpu_pressure_limit) 'Sustained host pressure'
 Need ([long](Get-ChildItem $ev -Recurse -File|Measure-Object -Property Length -Sum).Sum -le 128MB) 'Host evidence suballocation'
}
function EngineCheck{
 $ctx=D @('context','show');$endpoint=D @('context','inspect',$ctx,'--format','{{.Endpoints.docker.Host}}')
 Need ($endpoint -match '^npipe://' -and (-not $env:DOCKER_HOST -or $env:DOCKER_HOST -eq $endpoint)) 'Local Windows Docker Desktop required'
 $e=(D @('info','--format','{{json .}}'))|ConvertFrom-Json
 Need ($e.OSType -eq 'linux' -and $e.Architecture -in @('amd64','x86_64') -and [int]$e.CgroupVersion -eq 2 -and
  [int]$e.NCPU -ge 4 -and [long]$e.MemTotal -ge 4GB -and -not (D @('ps','-q'))) 'Engine or idle check failed'
 WriteJson (Join-Path $ev 'engine.json') @{os=$e.OSType;architecture=$e.Architecture;cpu=$e.NCPU;memory=$e.MemTotal;
  cgroup=$e.CgroupVersion;kernel=$e.KernelVersion;version=$e.ServerVersion;compose=(D @('compose','version','--short'))}
}
function Id([string]$role){
 $ids=@(Lines (D ($compose+@('ps','-a','-q',$role))))
 Need ($ids.Count -eq 1) 'Exactly one owned container required';$ids[0]
}
function State([string]$role){(D @('inspect','--format','{{json .State}}',(Id $role)))|ConvertFrom-Json}
function InspectRole([string]$role,[string]$stage,[bool]$running=$false){
 $id=Id $role;$obj=(D @('inspect','--format','{{json .}}',$id))|ConvertFrom-Json
 $hc=$obj.HostConfig;$cfg=$template.services.PSObject.Properties[$role].Value
 $bytes=if($cfg.mem_limit -eq '4g'){4GB}elseif($cfg.mem_limit -eq '2g'){2GB}else{512MB}
 Need ($obj.Config.Labels.'com.docker.compose.project' -eq $project -and $obj.Config.Labels.'com.docker.compose.service' -eq $role -and
  $obj.Image -eq $env:LAB_IMAGE_ID -and $obj.Config.User -eq '10001:10001' -and -not $hc.Privileged -and
  $hc.NanoCpus -eq [long]([double]$cfg.cpus*1000000000) -and $hc.Memory -eq $bytes -and $hc.MemorySwap -eq $bytes -and
  $hc.PidsLimit -eq $cfg.pids_limit -and $hc.CapDrop -contains 'ALL' -and $hc.SecurityOpt -match '^no-new-privileges(:true)?$' -and
  $hc.ReadonlyRootfs -eq $cfg.read_only) 'Actual role profile mismatch'
 Need (-not $hc.Devices -and ($null -eq $hc.PortBindings -or @($hc.PortBindings.PSObject.Properties).Count -eq 0)) 'Public ports or devices'
 if($role -in @('generator','proxy','sink-a','sink-b')){
  Need ($hc.IpcMode -eq 'none' -and @($obj.Config.Env|Where-Object{$_ -eq 'DOTNET_EnableDiagnostics=0'}).Count -eq 1) 'Writable IPC/diagnostic profile mismatch'
 }
 $volumeMounts=@($obj.Mounts|Where-Object{$_.Type -eq 'volume'})
 $otherMounts=@($obj.Mounts|Where-Object{$_.Type -ne 'volume'})
 Need ($volumeMounts.Count -eq @($cfg.volumes).Count -and
  @($otherMounts|Where-Object{$_.Type -ne 'tmpfs' -or $_.Destination -ne '/tmp'}).Count -eq 0) 'Mount count/type mismatch'
 Need ($null -ne $hc.Tmpfs -and @($hc.Tmpfs.PSObject.Properties).Count -eq 1 -and
  $hc.Tmpfs.PSObject.Properties['/tmp'].Value -match 'size=16m' -and
  $hc.Tmpfs.PSObject.Properties['/tmp'].Value -match 'mode=1777') 'Unexpected tmpfs profile'
 foreach($v in $cfg.volumes){
  $parts=$v.Split(':');$name=if($parts[0] -eq 'seed'){'yarp-8a-2_state'}else{$project+'_'+$parts[0]}
  $found=@($volumeMounts|Where-Object{$_.Destination -eq $parts[1]})
  Need ($found.Count -eq 1 -and $found[0].Type -eq 'volume' -and $found[0].Name -eq $name -and
   $found[0].RW -eq ($parts.Count -eq 2)) 'Mount or permission mismatch'
 }
 $network=if($role -in @('admit','export')){'none'}elseif($role -eq 'prepare'){$project+'_preparation'}else{$project+'_isolated'}
 Need ($hc.NetworkMode -eq $network) 'Unexpected network'
 if($running -and $network -ne 'none'){
  Need (@($obj.NetworkSettings.Networks.PSObject.Properties).Count -eq 1) 'Additional network'
  $net=(D @('network','inspect','--format','{{json .}}',$network))|ConvertFrom-Json
  Need ($net.Internal -eq ($role -ne 'prepare')) 'Actual bridge isolation mismatch'
 }
 WriteJson (Join-Path $ev "$stage-$role.inspect.json") @{role=$role;id=$id;image=$obj.Image;user=$obj.Config.User;
  cpu=$hc.NanoCpus;memory=$hc.Memory;swap=$hc.MemorySwap;pids=$hc.PidsLimit;capDrop=$hc.CapDrop;
  securityOpt=$hc.SecurityOpt;readonly=$hc.ReadonlyRootfs;network=$network;running=$obj.State.Running;
  mounts=@($obj.Mounts|ForEach-Object{@{destination=$_.Destination;name=$_.Name;rw=$_.RW;type=$_.Type}})}
}
function CreateRoles([string[]]$roles,[string]$stage){
 Need ((Remaining) -gt 0) 'No remaining lifecycle budget'
 $env:LAB_SECONDS=[string](Remaining);$script:ownedActive=$true
 $null=DockerCall ($compose+@('create','--no-build','--no-recreate')+$roles) 60
 foreach($role in $roles){InspectRole $role "$stage-created"}
}
function StartRoles([string[]]$roles,[string]$stage){
 $null=DockerCall ($compose+@('start')+$roles) 40
 foreach($role in $roles){InspectRole $role "$stage-started" $true}
}
function WaitRoles([string[]]$roles,[string]$stage){
 while($true){
  Watch;$running=0
  foreach($role in $roles){$s=State $role;Need (-not $s.OOMKilled) 'OOM observed';if($s.Running){$running++}else{Need ($s.ExitCode -eq 0) "Role failed: $role"}}
  if($running -eq 0){break};Start-Sleep -Milliseconds 150
 }
 foreach($role in $roles){
  $s=State $role;$logs=DockerCall @('logs','--tail','2000',(Id $role)) 20 -NoWatch
  WriteText (Join-Path $ev "$stage-$role.log") ($logs.out+$logs.err)
  WriteJson (Join-Path $ev "$stage-$role.exit.json") @{running=$s.Running;exitCode=$s.ExitCode;oomKilled=$s.OOMKilled;started=$s.StartedAt;finished=$s.FinishedAt}
 }
}
function Down([string]$stage){
 if(-not $script:ownedActive){return}
 $null=DockerCall ($compose+@('stop','-t','5')) 30 -NoWatch -AllowNonzero
 # Preserve failure logs/state before removing owned containers.
 if($stage -eq 'final'){
  foreach($id in @(Lines (D @('ps','-aq','--filter',"label=com.docker.compose.project=$project")))){
   $obj=(D @('inspect','--format','{{json .}}',$id))|ConvertFrom-Json
   $role=$obj.Config.Labels.'com.docker.compose.service'
   Need ($role -in @('prepare','admit','collector','proxy','sink-a','sink-b','generator','export')) 'Unexpected owned role'
   $logs=DockerCall @('logs','--tail','2000',$id) 20 -NoWatch -AllowNonzero
   WriteText (Join-Path $ev "failure-$role.log") ($logs.out+$logs.err)
   WriteJson (Join-Path $ev "failure-$role.exit.json") @{running=$obj.State.Running;exitCode=$obj.State.ExitCode;oomKilled=$obj.State.OOMKilled;
    started=$obj.State.StartedAt;finished=$obj.State.FinishedAt}
  }
 }
 $null=DockerCall ($compose+@('down','--timeout','5')) 60 -NoWatch
 Need (-not (D @('ps','-q','--filter',"label=com.docker.compose.project=$project"))) 'Owned containers remain running'
 $script:ownedActive=$false
 WriteJson (Join-Path $ev "$stage-cleanup.json") @{owned_running=0;volumes_removed=$false}
}
function Stage([string]$role,[string]$file,[string]$dest){$null=DockerCall @('cp',$file,"$((Id $role)):$dest") 30}
$problem=$null;$completed=$false
try{
 EngineCheck;Watch
 Need (-not (D @('ps','-aq','--filter',"label=com.docker.compose.project=$project"))) 'Existing owned containers; no retry'
 if($Phase -eq 'Prepare'){
  Need (-not (D @('volume','ls','-q','--filter',"label=com.docker.compose.project=$project"))) 'Existing owned volumes'
  $b=DockerCall @('build','--platform','linux/amd64','--file',(Join-Path $harness 'Dockerfile.candidate'),'--tag',$tag,$root) (Remaining)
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
  Down 'prepare';Write-Host "Prepared report SHA-256: $(Hash $reportPath). Review before qualification."
 }else{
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
 Need ((Remaining) -ge 0) 'Phase wall cap exceeded';$completed=$true
}catch{$problem=$_.Exception.Message;Write-Warning $problem}
finally{
 $monitor=$false
 try{Down 'final'}catch{if(-not $problem){$problem=$_.Exception.Message};Write-Warning $_.Exception.Message}
 WriteJson (Join-Path $ev 'host-final.json') @{schema=1;run=$RunId;reservation=$ReservationId;phase=$Phase;
  implementation_revision=$ImplementationRevision;grant_revision=$GrantRevision;
  status=if($completed -and -not $problem){'COMPLETED'}else{'INCONCLUSIVE'};reason=$problem;
  wall_seconds=$clock.Elapsed.TotalSeconds;preflight_sha256=$PreflightReceiptSha256;
  reserve_floor_bytes=$q.reserve_floor_bytes;consecutive_paging_limit=$q.consecutive_paging_limit;
  max_processor_queue=$q.max_processor_queue;consecutive_cpu_pressure_limit=$q.consecutive_cpu_pressure_limit}
}
# Export only after all traffic-producing roles have stopped. Separate
# bounded cleanup/export reserve; preserve volumes if export cannot safely run.
if($Phase -eq 'Qualify' -and -not $ownedActive -and $env:LAB_IMAGE_ID -match '^sha256:[0-9a-f]{64}$'){
 $phaseEvidence=$ev
 $exportFolder=Join-Path $out 'export';$null=New-Item -ItemType Directory $exportFolder
 $ev=Join-Path $exportFolder 'host';$null=New-Item -ItemType Directory $ev
 $clock=[Diagnostics.Stopwatch]::StartNew();$limit=1500;$last=-100.0;$paging=0;$cpuPressure=0;$monitor=$true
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
  if($clock.Elapsed.TotalSeconds -gt $limit -and -not $exportProblem){$exportProblem='Export wall cap exceeded'}
  WriteJson (Join-Path $ev 'export-final.json') @{status=if($exportProblem){'INCONCLUSIVE'}else{'VERIFIED'};
   reason=$exportProblem;wall_seconds=$clock.Elapsed.TotalSeconds;volumes_removed=$false}
 }
 if($exportProblem -and -not $problem){$problem=$exportProblem}
}
if($problem){throw $problem}
if($Phase -eq 'Qualify'){Write-Host 'Qualification evidence review required. Science disabled.'}
