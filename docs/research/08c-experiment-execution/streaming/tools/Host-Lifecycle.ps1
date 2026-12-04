# Shared scoped Docker lifecycle; dot-source only after exact authority and preflight gates.
function Remaining{
 $seconds=$limit-$clock.Elapsed.TotalSeconds
 if($null -ne $groupClock){$seconds=[Math]::Min($seconds,$groupLimit-$groupClock.Elapsed.TotalSeconds)}
 [Math]::Floor($seconds)
}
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
 Need (-not (D @('ps','-aq','--filter',"label=com.docker.compose.project=$project"))) 'Owned containers remain after down'
 $script:ownedActive=$false
 WriteJson (Join-Path $ev "$stage-cleanup.json") @{owned_running=0;volumes_removed=$false}
}
function Stage([string]$role,[string]$file,[string]$dest){$null=DockerCall @('cp',$file,"$((Id $role)):$dest") 30}
