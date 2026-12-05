# Shared scoped Docker lifecycle. Phase clocks measure elapsed time only.
# Each Docker CLI call has an independent practical timeout; NoWatch avoids recursion.
function DockerCall([string[]]$argv,[double]$seconds=20,[switch]$NoWatch,[switch]$AllowNonzero){
 Need ($seconds -gt 0) 'Invalid command timeout'
 $script:serial++
 $prefix=Join-Path $tmp ("cmd-"+$script:serial)
 $stdout=$prefix+'.out';$stderr=$prefix+'.err'
 $quoted=@($argv|ForEach-Object{
  if($_ -match '"'){throw 'Unexpected quote in argument'}
  if($_ -match '\s' -or $_ -eq ''){'"'+($_ -replace '(\\+)$','$1$1')+'"'}else{$_}
 })
 $opts=@{FilePath='docker.exe';ArgumentList=($quoted -join ' ');WorkingDirectory=$root;NoNewWindow=$true;
  RedirectStandardOutput=$stdout;RedirectStandardError=$stderr;PassThru=$true}
 $proc=$null;$timer=[Diagnostics.Stopwatch]::StartNew();$succeeded=$false
 try{
  $proc=Start-Process @opts
  while(-not $proc.WaitForExit(250)){
   Need ($timer.Elapsed.TotalSeconds -lt $seconds) 'Docker operation deadline'
   if(-not $NoWatch){Watch}
   foreach($f in @($stdout,$stderr)){if(Test-Path $f){Need ((Get-Item $f).Length -le 16MB) 'Command output cap'}}
  }
  Need ($timer.Elapsed.TotalSeconds -le $seconds) 'Docker operation timeout'
  $proc.WaitForExit()
  $result=@{code=$proc.ExitCode;out=[IO.File]::ReadAllText($stdout);err=[IO.File]::ReadAllText($stderr)}
  Need ($result.out.Length -le 16MB -and $result.err.Length -le 16MB) 'Command output cap'
  if($result.code -ne 0 -and -not $AllowNonzero){throw "Docker command failed: $($argv[0])"}
  $succeeded=($result.code -eq 0)
  return $result
 }catch{
  if($null -eq $proc -or -not $proc.HasExited -or $timer.Elapsed.TotalSeconds -gt $seconds){
   # CLI termination is not daemon-side cancellation proof, particularly for BuildKit.
   $script:engineUncertain=$true
   if($null -ne $proc -and -not $proc.HasExited){
    try{$proc.Kill();$null=$proc.WaitForExit(5000)}catch{Write-Warning 'CLI termination unconfirmed'}
   }
  }
  throw
 }finally{
  if($null -ne $proc){
   if($succeeded){Remove-Item -LiteralPath $stdout,$stderr -Force -ErrorAction SilentlyContinue}
   $proc.Dispose()
  }
 }
}
function D([string[]]$argv){(DockerCall $argv 20 -NoWatch).out.Trim()}
function Lines([string]$s){@($s -split '\r?\n'|Where-Object{$_})}
function Watch{
 if(-not $script:monitor){return}
 if($clock.Elapsed.TotalSeconds-$script:last -lt 1){return};$script:last=$clock.Elapsed.TotalSeconds
 $drive=Get-PSDrive -Name $q.backing_drive -PSProvider FileSystem
 $m=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory -OperationTimeoutSec 10
 $s=Get-CimInstance Win32_PerfFormattedData_PerfOS_System -OperationTimeoutSec 10
 $cpu=Get-CimInstance Win32_PerfFormattedData_PerfOS_Processor -Filter "Name='_Total'" -OperationTimeoutSec 10
 $all=@(Lines (D @('ps','-q')));$ours=@(Lines (D @('ps','-q','--filter',"label=com.docker.compose.project=$project")))
 $other=@($all|Where-Object{$_ -notin $ours})
 $sample=@{utc=[DateTimeOffset]::UtcNow.ToString('o');elapsed_seconds=$clock.Elapsed.TotalSeconds;
  available_bytes=[long]$m.AvailableBytes;committed_bytes=[long]$m.CommittedBytes;commit_limit_bytes=[long]$m.CommitLimit;
  pages_input_per_sec=[long]$m.PagesInputPersec;pages_output_per_sec=[long]$m.PagesOutputPersec;
  cpu_percent=[int]$cpu.PercentProcessorTime;processor_queue=[int]$s.ProcessorQueueLength;
  backing_free_bytes=[long]$drive.Free;owned_running=$ours.Count;other_running=$other.Count}
 [IO.File]::AppendAllText((Join-Path $ev 'host-metrics.jsonl'),($sample|ConvertTo-Json -Compress)+[char]10,[Text.UTF8Encoding]::new($false))
 Need ($other.Count -eq 0) 'Competing workload; stop only owned package'
 Need ([long]$drive.Free -ge 40GB) 'Backing storage free-space floor breached'
 Need ([long]$m.AvailableBytes -ge [long]$q.reserve_floor_bytes) 'Host available-memory reserve breached'
 if([long]$m.PagesOutputPersec -gt 0){$script:paging++}else{$script:paging=0}
 if([int]$s.ProcessorQueueLength -gt [int]$q.max_processor_queue){$script:cpuPressure++}else{$script:cpuPressure=0}
 Need ($script:paging -lt [int]$q.consecutive_paging_limit -and $script:cpuPressure -lt [int]$q.consecutive_cpu_pressure_limit) 'Sustained host pressure'
 $script:hostEvidenceBytes+=[Text.Encoding]::UTF8.GetByteCount(($sample|ConvertTo-Json -Compress))+1
 Need ($script:hostEvidenceBytes -le 128MB) 'Host evidence suballocation'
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
  $parts=$v.Split(':');$name=if($parts[0] -eq 'seed'){'yarp-8a-2_state'}elseif($parts[0] -eq 'state'){$stateVolumeName}else{$project+'_'+$parts[0]}
  $found=@($volumeMounts|Where-Object{$_.Destination -eq $parts[1]})
  Need ($found.Count -eq 1 -and $found[0].Type -eq 'volume' -and $found[0].Name -eq $name -and
   $found[0].RW -eq ($parts.Count -eq 2)) 'Mount or permission mismatch'
 }
 $network=if($role -in @('admit','export')){'none'}elseif($role -eq 'prepare'){$project+'_preparation'}else{$project+'_isolated'}
 Need ($hc.NetworkMode -eq $network) 'Unexpected network'
 if($running){Need (-not $obj.State.OOMKilled -and ($obj.State.Running -or ($role -in @('prepare','admit','export') -and $obj.State.ExitCode -eq 0 -and $obj.State.Status -eq 'exited'))) 'Role did not remain running or complete successfully'}
 if($running -and $obj.State.Running -and $network -ne 'none'){
  Need (@($obj.NetworkSettings.Networks.PSObject.Properties).Count -eq 1) 'Additional network'
  $net=(D @('network','inspect','--format','{{json .}}',$network))|ConvertFrom-Json
  Need ($net.Internal -eq ($role -ne 'prepare')) 'Actual bridge isolation mismatch'
 }
 WriteJson (Join-Path $ev "$stage-$role.inspect.json") @{role=$role;id=$id;image=$obj.Image;user=$obj.Config.User;
  cpu=$hc.NanoCpus;memory=$hc.Memory;swap=$hc.MemorySwap;pids=$hc.PidsLimit;capDrop=$hc.CapDrop;
  securityOpt=$hc.SecurityOpt;readonly=$hc.ReadonlyRootfs;ipc=$hc.IpcMode;network=$network;running=$obj.State.Running;
  mounts=@($obj.Mounts|ForEach-Object{@{destination=$_.Destination;name=$_.Name;rw=$_.RW;type=$_.Type}})}
}
function CreateRoles([string[]]$roles,[string]$stage){
 Need (-not $script:engineUncertain) 'Unconfirmed prior engine operation; no further launch'
 $script:ownedActive=$true;$script:launchAttempted=$true
 $null=DockerCall ($compose+@('create','--no-build','--no-recreate')+$roles) 60
 foreach($role in $roles){InspectRole $role "$stage-created"}
}
function StartRoles([string[]]$roles,[string]$stage){
 $null=DockerCall ($compose+@('start')+$roles) 40
 foreach($role in $roles){InspectRole $role "$stage-started" $true}
}
function WaitRoles([string[]]$roles,[string]$stage){
 $timer=[Diagnostics.Stopwatch]::StartNew()
 $progressAt=0.0;$lastPoll=-10.0;$previous=''
 $longRole=($roles.Count -eq 1 -and $roles[0] -in @('prepare','admit','export'))
 while($true){
  Watch;$running=0
  foreach($role in $roles){$s=State $role;Need (-not $s.OOMKilled) 'OOM observed';if($s.Running){$running++}else{Need ($s.ExitCode -eq 0) "Role failed: $role"}}
  if($running -eq 0){break}
  if($longRole){
   # Watch actual progress messages, not total phase duration. A single
   # compiler command has its own timeout; progress can continue beyond estimates.
   if($timer.Elapsed.TotalSeconds-$lastPoll -ge 5){
    $log=DockerCall @('logs','--tail','10',(Id $roles[0])) 20 -NoWatch
    $signature=$log.out+$log.err
    if($signature -cne $previous){$previous=$signature;$progressAt=$timer.Elapsed.TotalSeconds}
    $lastPoll=$timer.Elapsed.TotalSeconds
   }
   Need ($timer.Elapsed.TotalSeconds-$progressAt -lt 1800) 'No role progress for 30 minutes'
  }else{Need ($timer.Elapsed.TotalSeconds -lt 7500) 'Individual trial safety watchdog'}
  Start-Sleep -Milliseconds 150
 }
 foreach($role in $roles){
  $s=State $role;$logs=DockerCall @('logs','--tail','2000',(Id $role)) 20 -NoWatch
  WriteText (Join-Path $ev "$stage-$role.log") ($logs.out+$logs.err)
  WriteJson (Join-Path $ev "$stage-$role.exit.json") @{running=$s.Running;exitCode=$s.ExitCode;oomKilled=$s.OOMKilled;started=$s.StartedAt;finished=$s.FinishedAt}
 }
}
function Down([string]$stage){
 # Safety cleanup is never skipped because elapsed estimates were exceeded.
 # Attempt stop, evidence capture and down independently; retain named volumes.
 if(-not $script:launchAttempted){return}
 $issues=@()
 if($script:ownedActive){
  try{
   $stop=DockerCall ($compose+@('stop','-t','5')) 30 -NoWatch -AllowNonzero
   if($stop.code -ne 0){$issues+=@('Scoped stop returned nonzero')}
  }catch{$issues+=@($_.Exception.Message)}
  if($stage -eq 'final'){
   try{
    foreach($id in @(Lines (D @('ps','-aq','--filter',"label=com.docker.compose.project=$project")))){
     $obj=(D @('inspect','--format','{{json .}}',$id))|ConvertFrom-Json
     $role=$obj.Config.Labels.'com.docker.compose.service'
     Need ($role -in @('prepare','admit','collector','proxy','sink-a','sink-b','generator','export')) 'Unexpected owned role'
     $logs=DockerCall @('logs','--tail','2000',$id) 20 -NoWatch -AllowNonzero
     WriteText (Join-Path $ev "failure-$role.log") ($logs.out+$logs.err)
     WriteJson (Join-Path $ev "failure-$role.exit.json") @{running=$obj.State.Running;exitCode=$obj.State.ExitCode;oomKilled=$obj.State.OOMKilled;
      started=$obj.State.StartedAt;finished=$obj.State.FinishedAt}
    }
   }catch{$issues+=@($_.Exception.Message)}
  }
  try{$null=DockerCall ($compose+@('down','--timeout','5')) 60 -NoWatch}catch{$issues+=@($_.Exception.Message)}
 }
 $confirmed=$false
 try{
  $ids=D @('ps','-aq','--filter',"label=com.docker.compose.project=$project")
  $nets=D @('network','ls','-q','--filter',"label=com.docker.compose.project=$project")
  Need (-not $ids -and -not $nets) 'Owned containers or networks remain'
  $script:ownedActive=$false
  $confirmed=(-not $script:engineUncertain)
 }catch{$issues+=@($_.Exception.Message)}
 $script:cleanupConfirmed=$confirmed
 WriteJson (Join-Path $ev "$stage-cleanup.json") @{owned_running=if($confirmed){0}else{$null};cleanup_confirmed=$confirmed;
  engine_uncertain=$script:engineUncertain;issues=$issues;volumes_removed=$false}
 Need ($confirmed -and $issues.Count -eq 0) ('Scoped cleanup not established: '+($issues -join '; '))
}
function Stage([string]$role,[string]$file,[string]$dest){$null=DockerCall @('cp',$file,"$((Id $role)):$dest") 30}
