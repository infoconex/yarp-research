# Windows convenience entry point. All SDK/product operations run inside capped containers.
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$BackingDrive,
    [switch]$ReuseFoundationCache,
    [switch]$Execute,
    [string]$ExportDirectory = (Join-Path $env:USERPROFILE 'Downloads')
)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
function NativeText {
    param([string[]]$Arguments)
    $result = & docker @Arguments
    if ($LASTEXITCODE -ne 0) { throw "docker failed: $($Arguments -join ' ')" }
    return ($result -join [Environment]::NewLine)
}
$null = Get-Command docker -ErrorAction Stop
$rev = (& git rev-parse HEAD).Trim()
if ($LASTEXITCODE -ne 0 -or $rev -notmatch '^[0-9a-f]{40}$') { throw 'Git checkout required' }
$dirty = & git status --porcelain
if ($LASTEXITCODE -ne 0 -or $dirty) { throw 'Clean Git checkout required; preserve existing files' }
$context = (NativeText @('context','show')).Trim()
$endpoint = (NativeText @('context','inspect',$context,'--format','{{.Endpoints.docker.Host}}')).Trim()
if ($endpoint -notmatch '^(npipe|unix)://') { throw 'Local Docker engine required' }
$engine = (NativeText @('info','--format','{{.OSType}} {{.Architecture}} {{.NCPU}} {{.MemTotal}}')).Trim().Split(' ')
if ($engine[0] -ne 'linux' -or $engine[1] -notin @('x86_64','amd64') -or [int]$engine[2] -lt 2 -or [long]$engine[3] -lt 6GB) {
    throw 'Native AMD64 Linux engine, at least 2 CPUs and 6 GiB engine RAM required'
}
if ($env:PROCESSOR_ARCHITECTURE -ne 'AMD64' -and $env:PROCESSOR_ARCHITEW6432 -ne 'AMD64') { throw 'Native AMD64 host required' }
if ((NativeText @('ps','-q')).Trim()) { throw 'Stop competing containers before starting this serial package' }
$drive = Get-PSDrive -Name $BackingDrive.TrimEnd(':') -PSProvider FileSystem
if ([long]$drive.Free -lt 25GB) { throw 'Docker physical backing drive requires at least 25 GiB free' }
$compose = @('compose','-f','compose.yaml','--profile','bootstrap','--profile','offline')
if ($ReuseFoundationCache) {
    $seed = if ($env:PH_CACHE_VOLUME) { $env:PH_CACHE_VOLUME } else { 'yarp-community-cold_state' }
    $null = NativeText @('volume','inspect',$seed)
    $compose += @('-f','compose.cache.yaml')
}
$start = [DateTimeOffset]::UtcNow
$run = $start.ToString('yyyyMMddTHHmmssfffZ') + '-' + ([guid]::NewGuid().ToString('N').Substring(0,8))
$env:PH_RUN_ID = $run
$env:PH_START_EPOCH = ($start.ToUnixTimeMilliseconds()/1000.0).ToString('F3',[Globalization.CultureInfo]::InvariantCulture)
$env:PH_SOURCE_REVISION = $rev
$env:PH_HOST_FREE_BYTES = ([long]$drive.Free).ToString([Globalization.CultureInfo]::InvariantCulture)
$env:PH_MODE = if ($Execute) { 'execute' } else { 'qualify' }
$out = Join-Path $PSScriptRoot "community-results\$run"
$hostDir = Join-Path $out 'host'
$null = New-Item -ItemType Directory -Force $hostDir
$lastService = $null
$lastCode = 1
$problem = $null
function BoundedDocker {
    param([string]$Label,[string[]]$Arguments,[double]$Seconds,[switch]$AllowNonzero)
    if ($Seconds -le 0) { throw "Budget exhausted before $Label" }
    $stdout = Join-Path $hostDir "$Label.stdout.txt"
    $stderr = Join-Path $hostDir "$Label.stderr.txt"
    @{ arguments=$Arguments; started=[DateTimeOffset]::UtcNow.ToString('o'); limitSeconds=$Seconds } |
        ConvertTo-Json -Depth 5 | Set-Content (Join-Path $hostDir "$Label.command.json") -Encoding UTF8
    Write-Host "Starting $Label (logs: $stdout)"
    # Start-Process joins argument arrays; preserve paths containing spaces.
    $quoted = @($Arguments | ForEach-Object {
        if ($_ -match '"') { throw 'Unexpected embedded quote in Docker argument' }
        if ($_ -match '\s' -or $_ -eq '') { '"' + ($_ -replace '(\\+)
        NoNewWindow=$true; RedirectStandardOutput=$stdout; RedirectStandardError=$stderr; PassThru=$true }
    $p = Start-Process @params
    if (-not $p.WaitForExit([int][Math]::Ceiling($Seconds*1000))) {
        & taskkill.exe /PID $p.Id /T /F 2>&1 | Out-File (Join-Path $hostDir "$Label.timeout.txt")
        throw "Host deadline reached in $Label; inspect scoped containers and build state"
    }
    $p.WaitForExit()
    $code = $p.ExitCode
    @{ arguments=$Arguments; finished=[DateTimeOffset]::UtcNow.ToString('o'); exitCode=$code; limitSeconds=$Seconds } |
        ConvertTo-Json -Depth 5 | Set-Content (Join-Path $hostDir "$Label.exit.json") -Encoding UTF8
    if (Test-Path $stdout) { Get-Content $stdout -Tail 18 | ForEach-Object { Write-Host $_ } }
    if ($code -ne 0 -and -not $AllowNonzero) {
        if (Test-Path $stderr) { Get-Content $stderr -Tail 18 | ForEach-Object { Write-Host $_ } }
        throw "$Label exited $code"
    }
    return [int]$code
}
function Remaining {
    param([double]$Seconds)
    return $Seconds - ([DateTimeOffset]::UtcNow - $start).TotalSeconds
}
function InspectContainer {
    param([string]$Service,[bool]$Offline)
    $id = (NativeText ($compose + @('ps','-a','-q',$Service))).Trim()
    if (-not $id -or $id.Contains([Environment]::NewLine)) { throw "Expected exactly one $Service container" }
    $raw = NativeText @('inspect','--format','{{json .}}',$id)
    $raw | Set-Content (Join-Path $hostDir "$Service.inspect.before.json") -Encoding UTF8
    $obj = $raw | ConvertFrom-Json
    $h = $obj.HostConfig
    if (($obj.Config.User -ne '10001:10001') -or $h.Privileged -or
        ($h.NanoCpus -ne 2000000000) -or ($h.Memory -ne 4294967296) -or
        ($h.MemorySwap -ne 4294967296) -or ($h.PidsLimit -ne 256) -or
        ($h.CapDrop -notcontains 'ALL') -or -not ($h.SecurityOpt -match '^no-new-privileges(:true)?$')) {
        throw "Invalid actual container resource/security envelope: $Service"
    }
    if ($Offline -and $h.NetworkMode -ne 'none') { throw 'Runner is not offline' }
    if (-not $Offline -and $h.NetworkMode -in @('host','none')) { throw 'Unexpected preparation network' }
    $mountText = NativeText @('inspect','--format','{{json .Mounts}}',$id)
    $mounts = @($mountText | ConvertFrom-Json)
    $allowed = @('/state','/evidence')
    if (-not $Offline -and $ReuseFoundationCache) { $allowed += '/seed' }
    if ($mounts.Count -ne $allowed.Count) { throw 'Unexpected number of mounts' }
    foreach ($m in $mounts) {
        if ($m.Type -ne 'volume' -or $m.Destination -notin $allowed -or ($m.Destination -eq '/seed' -and $m.RW)) {
            throw 'Unexpected mount or mutable archive seed'
        }
    }
    $ports = (NativeText @('inspect','--format','{{json .HostConfig.PortBindings}}',$id)).Trim()
    if ($ports -notin @('{}','null')) { throw 'Unexpected public port bindings' }
    $image = (NativeText @('image','inspect','--format','{{.Id}}','yarp-8a-1-package:local')).Trim()
    if ($obj.Image -ne $image) { throw 'Unexpected package image identity' }
    return $id
}
try {
    @{ revision=$rev; mode=$env:PH_MODE; run=$run; start=$start.ToString('o');
       engine=$engine; backingFreeBytes=[long]$drive.Free; backingDriveConfirmed=$true;
       dockerVersion=(NativeText @('version')); composeVersion=(NativeText @('compose','version'));
       reuseVerifiedArchives=[bool]$ReuseFoundationCache } | ConvertTo-Json -Depth 5 |
        Set-Content (Join-Path $hostDir 'host.json') -Encoding UTF8
    $null = BoundedDocker 'compose-config' ($compose+@('config')) 30
    $null = BoundedDocker 'image-build' ($compose+@('build','prepare')) (Remaining 2400)
    $null = BoundedDocker 'create-prepare' ($compose+@('create','--no-build','--force-recreate','prepare')) (Remaining 2400)
    $lastService='prepare'
    $prepareId=InspectContainer 'prepare' $false
    $lastCode=BoundedDocker 'prepare' ($compose+@('up','--no-build','--no-recreate','--exit-code-from','prepare','prepare')) (Remaining 2400) -AllowNonzero
    $state=(NativeText @('inspect','--format','{{json .State}}',$prepareId))
    $state | Set-Content (Join-Path $hostDir 'prepare.state.after.json') -Encoding UTF8
    if ($lastCode -ne 0 -or ($state | ConvertFrom-Json).OOMKilled) { throw "Preparation stopped with exit $lastCode; no runner started" }
    if ((Remaining 2400) -lt 0) { throw 'Preparation exceeded 40-minute budget' }
    if ((NativeText @('ps','-q')).Trim()) { throw 'Competing container before offline runner' }
    $null = BoundedDocker 'create-runner' ($compose+@('create','--no-build','--force-recreate','runner')) (Remaining 5400)
    $lastService='runner'
    $runnerId=InspectContainer 'runner' $true
    $lastCode=BoundedDocker 'runner' ($compose+@('up','--no-build','--no-recreate','--exit-code-from','runner','runner')) ([Math]::Min(3000,(Remaining 5400))) -AllowNonzero
    $state=(NativeText @('inspect','--format','{{json .State}}',$runnerId))
    $state | Set-Content (Join-Path $hostDir 'runner.state.after.json') -Encoding UTF8
    if ($lastCode -ne 0 -or ($state | ConvertFrom-Json).OOMKilled) { throw "Offline runner exited $lastCode" }
    if ((Remaining 5400) -lt 0) { throw 'Preparation and runner exceeded 90-minute budget' }
}
catch {
    $problem = $_.Exception.Message
    $problem | Set-Content (Join-Path $hostDir 'blocked.txt') -Encoding UTF8
    Write-Warning $problem
}
finally {
    if ($lastService) {
        try {
            $null=BoundedDocker 'stop-service' ($compose+@('stop','-t','5',$lastService)) 30
            $dest=Join-Path $out 'container'
            $null=New-Item -ItemType Directory -Force $dest
            $null=BoundedDocker 'export-evidence' ($compose+@('cp',"$($lastService):/evidence/$run/.",$dest)) 120
            $null=BoundedDocker 'scoped-down' ($compose+@('down')) 60
        }
        catch {
            $cleanupProblem=$_.Exception.Message
            $cleanupProblem | Set-Content (Join-Path $hostDir 'export-or-cleanup-blocked.txt') -Encoding UTF8
            if (-not $problem) { $problem=$cleanupProblem }
            Write-Warning $cleanupProblem
        }
    }
    @{ finished=[DateTimeOffset]::UtcNow.ToString('o'); wallSeconds=([DateTimeOffset]::UtcNow-$start).TotalSeconds;
       lastService=$lastService; lastExitCode=$lastCode; problem=$problem } |
        ConvertTo-Json | Set-Content (Join-Path $hostDir 'host-final.json') -Encoding UTF8
    $checks = Get-ChildItem $out -Recurse -File | Sort-Object FullName | ForEach-Object {
        $rel=$_.FullName.Substring($out.Length+1).Replace('\','/')
        "$( (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant() )  $rel"
    }
    $checks | Set-Content (Join-Path $out 'EXPORT-SHA256SUMS.txt') -Encoding UTF8
    $null = New-Item -ItemType Directory -Force $ExportDirectory
    $zip=Join-Path $ExportDirectory "yarp-8a-1-$run.zip"
    Compress-Archive -Path "$out\*" -DestinationPath $zip
    if ((Get-Item $zip).Length -gt 200MB) {
        Write-Warning 'Evidence archive exceeds approved compressed cap; retain locally, do not upload'
        if (-not $problem) { $problem='Evidence cap exceeded' }
    }
    Write-Host "Evidence ZIP: $zip"
    Write-Host "SHA-256: $((Get-FileHash $zip -Algorithm SHA256).Hash)"
}
if ($problem) { throw $problem }
Write-Host 'Local run completed; upload the evidence ZIP for independent review.'
,'$1$1') + '"' } else { $_ }
    })
    $params = @{ FilePath='docker.exe'; ArgumentList=($quoted -join ' '); WorkingDirectory=$PSScriptRoot;
        NoNewWindow=$true; RedirectStandardOutput=$stdout; RedirectStandardError=$stderr; PassThru=$true }
    $p = Start-Process @params
    if (-not $p.WaitForExit([int][Math]::Ceiling($Seconds*1000))) {
        & taskkill.exe /PID $p.Id /T /F 2>&1 | Out-File (Join-Path $hostDir "$Label.timeout.txt")
        throw "Host deadline reached in $Label; inspect scoped containers and build state"
    }
    $p.WaitForExit()
    $code = $p.ExitCode
    @{ arguments=$Arguments; finished=[DateTimeOffset]::UtcNow.ToString('o'); exitCode=$code; limitSeconds=$Seconds } |
        ConvertTo-Json -Depth 5 | Set-Content (Join-Path $hostDir "$Label.exit.json") -Encoding UTF8
    if (Test-Path $stdout) { Get-Content $stdout -Tail 18 | ForEach-Object { Write-Host $_ } }
    if ($code -ne 0 -and -not $AllowNonzero) {
        if (Test-Path $stderr) { Get-Content $stderr -Tail 18 | ForEach-Object { Write-Host $_ } }
        throw "$Label exited $code"
    }
    return [int]$code
}
function Remaining {
    param([double]$Seconds)
    return $Seconds - ([DateTimeOffset]::UtcNow - $start).TotalSeconds
}
function InspectContainer {
    param([string]$Service,[bool]$Offline)
    $id = (NativeText ($compose + @('ps','-a','-q',$Service))).Trim()
    if (-not $id -or $id.Contains([Environment]::NewLine)) { throw "Expected exactly one $Service container" }
    $raw = NativeText @('inspect','--format','{{json .}}',$id)
    $raw | Set-Content (Join-Path $hostDir "$Service.inspect.before.json") -Encoding UTF8
    $obj = $raw | ConvertFrom-Json
    $h = $obj.HostConfig
    if (($obj.Config.User -ne '10001:10001') -or $h.Privileged -or
        ($h.NanoCpus -ne 2000000000) -or ($h.Memory -ne 4294967296) -or
        ($h.MemorySwap -ne 4294967296) -or ($h.PidsLimit -ne 256) -or
        ($h.CapDrop -notcontains 'ALL') -or -not ($h.SecurityOpt -match '^no-new-privileges(:true)?$')) {
        throw "Invalid actual container resource/security envelope: $Service"
    }
    if ($Offline -and $h.NetworkMode -ne 'none') { throw 'Runner is not offline' }
    if (-not $Offline -and $h.NetworkMode -in @('host','none')) { throw 'Unexpected preparation network' }
    $mountText = NativeText @('inspect','--format','{{json .Mounts}}',$id)
    $mounts = @($mountText | ConvertFrom-Json)
    $allowed = @('/state','/evidence')
    if (-not $Offline -and $ReuseFoundationCache) { $allowed += '/seed' }
    if ($mounts.Count -ne $allowed.Count) { throw 'Unexpected number of mounts' }
    foreach ($m in $mounts) {
        if ($m.Type -ne 'volume' -or $m.Destination -notin $allowed -or ($m.Destination -eq '/seed' -and $m.RW)) {
            throw 'Unexpected mount or mutable archive seed'
        }
    }
    $ports = (NativeText @('inspect','--format','{{json .HostConfig.PortBindings}}',$id)).Trim()
    if ($ports -notin @('{}','null')) { throw 'Unexpected public port bindings' }
    $image = (NativeText @('image','inspect','--format','{{.Id}}','yarp-8a-1-package:local')).Trim()
    if ($obj.Image -ne $image) { throw 'Unexpected package image identity' }
    return $id
}
try {
    @{ revision=$rev; mode=$env:PH_MODE; run=$run; start=$start.ToString('o');
       engine=$engine; backingFreeBytes=[long]$drive.Free; backingDriveConfirmed=$true;
       dockerVersion=(NativeText @('version')); composeVersion=(NativeText @('compose','version'));
       reuseVerifiedArchives=[bool]$ReuseFoundationCache } | ConvertTo-Json -Depth 5 |
        Set-Content (Join-Path $hostDir 'host.json') -Encoding UTF8
    $null = BoundedDocker 'compose-config' ($compose+@('--profile','bootstrap','--profile','offline','config')) 30
    $null = BoundedDocker 'image-build' ($compose+@('--profile','bootstrap','build','prepare')) (Remaining 2400)
    $null = BoundedDocker 'create-prepare' ($compose+@('create','--no-build','--force-recreate','prepare')) (Remaining 2400)
    $lastService='prepare'
    $prepareId=InspectContainer 'prepare' $false
    $lastCode=BoundedDocker 'prepare' ($compose+@('up','--no-build','--no-recreate','--exit-code-from','prepare','prepare')) (Remaining 2400) -AllowNonzero
    $state=(NativeText @('inspect','--format','{{json .State}}',$prepareId))
    $state | Set-Content (Join-Path $hostDir 'prepare.state.after.json') -Encoding UTF8
    if ($lastCode -ne 0 -or ($state | ConvertFrom-Json).OOMKilled) { throw "Preparation stopped with exit $lastCode; no runner started" }
    if ((Remaining 2400) -lt 0) { throw 'Preparation exceeded 40-minute budget' }
    if ((NativeText @('ps','-q')).Trim()) { throw 'Competing container before offline runner' }
    $null = BoundedDocker 'create-runner' ($compose+@('create','--no-build','--force-recreate','runner')) (Remaining 5400)
    $lastService='runner'
    $runnerId=InspectContainer 'runner' $true
    $lastCode=BoundedDocker 'runner' ($compose+@('up','--no-build','--no-recreate','--exit-code-from','runner','runner')) ([Math]::Min(3000,(Remaining 5400))) -AllowNonzero
    $state=(NativeText @('inspect','--format','{{json .State}}',$runnerId))
    $state | Set-Content (Join-Path $hostDir 'runner.state.after.json') -Encoding UTF8
    if ($lastCode -ne 0 -or ($state | ConvertFrom-Json).OOMKilled) { throw "Offline runner exited $lastCode" }
}
catch {
    $problem = $_.Exception.Message
    $problem | Set-Content (Join-Path $hostDir 'blocked.txt') -Encoding UTF8
    Write-Warning $problem
}
finally {
    if ($lastService) {
        try {
            $null=BoundedDocker 'stop-service' ($compose+@('stop','-t','5',$lastService)) 30
            $dest=Join-Path $out 'container'
            $null=New-Item -ItemType Directory -Force $dest
            $null=BoundedDocker 'export-evidence' ($compose+@('cp',"$($lastService):/evidence/$run/.",$dest)) 120
            $null=BoundedDocker 'scoped-down' ($compose+@('--profile','offline','down')) 60
        }
        catch {
            $cleanupProblem=$_.Exception.Message
            $cleanupProblem | Set-Content (Join-Path $hostDir 'export-or-cleanup-blocked.txt') -Encoding UTF8
            if (-not $problem) { $problem=$cleanupProblem }
            Write-Warning $cleanupProblem
        }
    }
    @{ finished=[DateTimeOffset]::UtcNow.ToString('o'); wallSeconds=([DateTimeOffset]::UtcNow-$start).TotalSeconds;
       lastService=$lastService; lastExitCode=$lastCode; problem=$problem } |
        ConvertTo-Json | Set-Content (Join-Path $hostDir 'host-final.json') -Encoding UTF8
    $checks = Get-ChildItem $out -Recurse -File | Sort-Object FullName | ForEach-Object {
        $rel=$_.FullName.Substring($out.Length+1).Replace('\','/')
        "$( (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant() )  $rel"
    }
    $checks | Set-Content (Join-Path $out 'EXPORT-SHA256SUMS.txt') -Encoding UTF8
    $null = New-Item -ItemType Directory -Force $ExportDirectory
    $zip=Join-Path $ExportDirectory "yarp-8a-1-$run.zip"
    Compress-Archive -Path "$out\*" -DestinationPath $zip
    if ((Get-Item $zip).Length -gt 200MB) {
        Write-Warning 'Evidence archive exceeds approved compressed cap; retain locally, do not upload'
        if (-not $problem) { $problem='Evidence cap exceeded' }
    }
    Write-Host "Evidence ZIP: $zip"
    Write-Host "SHA-256: $((Get-FileHash $zip -Algorithm SHA256).Hash)"
}
if ($problem) { throw $problem }
Write-Host 'Local run completed; upload the evidence ZIP for independent review.'
