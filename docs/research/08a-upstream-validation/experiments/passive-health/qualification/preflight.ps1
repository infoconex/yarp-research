# Stage 1: local infrastructure and authoritative metadata discovery ONLY.
# Windows PowerShell 5.1+. No downloads of executable archives; no YARP builds/tests.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Set-Location $PSScriptRoot
$stamp = [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ')
$run = Join-Path $PSScriptRoot "local-results/$stamp"
New-Item -ItemType Directory -Path $run | Out-Null
$run = (Resolve-Path $run).Path
$container = "yarp-ph-qual-$($stamp.ToLowerInvariant())"
$image = 'sha256:549820d2c8a3a6138d1d33910e58062338702ec06ed6905a1839eee90bfcffae'
$base = 'ubuntu@sha256:168a88cc61bdd95c8f871e3903d4e0a525e340c2b28a70dadd6d1503ecc7c391'
function D {
    $out = & docker @args
    if ($LASTEXITCODE -ne 0) { throw "Docker failed: $($args[0])" }
    return $out
}
function SaveJson($obj, $name) {
    ConvertTo-Json -InputObject $obj -Depth 15 | Set-Content -Encoding UTF8 (Join-Path $run $name)
}
function FetchMetadata($url, $file) {
    # Fixed HTTPS endpoints only; deliberately do not follow redirects.
    $http = & curl.exe --silent --show-error --proto '=https' --max-time 30 --max-filesize 12000000 --output $file --write-out '%{http_code}' $url
    $code = $LASTEXITCODE
    return [ordered]@{url=$url;http=("$http").Trim();curlExit=$code}
}
$failed = $false
try {
    if ($env:DOCKER_HOST -or $env:DOCKER_CONTEXT) { throw 'Clear Docker endpoint overrides first.' }
    $endpoint = D context inspect --format '{{.Endpoints.docker.Host}}'
    if ($endpoint -notmatch '^npipe://') { throw 'Expected local Windows Docker Desktop named pipe.' }
    $engine = D info --format '{{json .}}' | ConvertFrom-Json
    $compose = (D compose version --short).Trim().TrimStart('v')
    $tagId = D image inspect yarp-research-lab-base:local --format '{{.Id}}'
    $im = @(D image inspect $image | ConvertFrom-Json)[0]
    $running = @(D ps -q)
    $rev = & git rev-parse HEAD
    if ($LASTEXITCODE -ne 0) { throw 'Git revision unavailable.' }
    $dirty = @(& git status --porcelain)
    if ($LASTEXITCODE -ne 0) { throw 'Git status unavailable.' }
    $drive = Get-PSDrive -Name (Get-Item $run).PSDrive.Name
    SaveJson ([ordered]@{revision=$rev;dirtyCount=$dirty.Count;os=$engine.OSType;architecture=$engine.Architecture;server=$engine.ServerVersion;kernel=$engine.KernelVersion;engineOS=$engine.OperatingSystem;cpus=$engine.NCPU;memoryBytes=$engine.MemTotal;compose=$compose;runningContainers=$running.Count;hostDriveFreeBytes=$drive.Free;image=$im.Id;imageTag=$tagId;base=$im.Config.Labels.'org.opencontainers.image.base.name';imageArchitecture=$im.Architecture;imageOS=$im.Os}) 'host.json'
    if ($dirty.Count -ne 0) { throw 'Repository must be clean (ignored local-results allowed).' }
    if ($running.Count -ne 0) { throw 'Stop other running containers yourself before qualification; no automatic stop.' }
    if ($engine.OSType -ne 'linux' -or $engine.Architecture -notin @('x86_64','amd64') -or $engine.OperatingSystem -notmatch 'Docker Desktop' -or $engine.ServerVersion -ne '29.9.3' -or $engine.KernelVersion -ne '6.18.58.1-microsoft-standard-WSL2' -or $compose -ne '5.7.1') { throw 'Engine differs from accepted baseline; review before proceeding.' }
    if ($engine.NCPU -lt 2 -or [long]$engine.MemTotal -lt 6442450944 -or [long]$drive.Free -lt 26843545600) { throw 'Insufficient engine or checkout-drive resources; no automatic resource changes.' }
    if ($tagId -ne $image -or $im.Id -ne $image -or $im.Architecture -ne 'amd64' -or $im.Os -ne 'linux' -or $im.Config.Labels.'org.opencontainers.image.base.name' -ne $base) { throw 'Accepted image identity mismatch.' }
    # Additional host capacity check above is conservative, not an amendment to package limits.
    D create --name $container --platform linux/amd64 --cpus 2 --memory 4g --memory-swap 4g --pids-limit 256 --network none --init --cap-drop ALL --security-opt no-new-privileges:true --user 10001:10001 $image timeout --kill-after=5s 60s python3 /work/qualification-probe.py | Out-Null
    D cp (Join-Path $PSScriptRoot 'qualification-probe.py') ($container + ':/work/qualification-probe.py') | Out-Null
    # Docker 29.9.3 may omit empty properties in unformatted inspect JSON.
    # Query each security-sensitive collection explicitly; never interpret a missing property as empty.
    $i = D container inspect --format '{{json .}}' $container | ConvertFrom-Json
    $h = $i.HostConfig
    $mountsJson = (D container inspect --format '{{json .Mounts}}' $container).Trim()
    $bindsJson = (D container inspect --format '{{json .HostConfig.Binds}}' $container).Trim()
    $portsJson = (D container inspect --format '{{json .HostConfig.PortBindings}}' $container).Trim()
    SaveJson ([ordered]@{image=$i.Image;user=$i.Config.User;cpu=$h.NanoCpus;memory=$h.Memory;swap=$h.MemorySwap;pids=$h.PidsLimit;network=$h.NetworkMode;privileged=$h.Privileged;capDrop=$h.CapDrop;securityOpt=$h.SecurityOpt;mountsJson=$mountsJson;bindsJson=$bindsJson;publishedPortsJson=$portsJson}) 'container-envelope.json'
    if ($i.Image -ne $image -or $i.Config.User -ne '10001:10001' -or $h.NanoCpus -ne 2000000000 -or $h.Memory -ne 4294967296 -or $h.MemorySwap -ne 4294967296 -or $h.PidsLimit -ne 256 -or $h.NetworkMode -ne 'none' -or $h.Privileged -or 'ALL' -notin $h.CapDrop -or 'no-new-privileges:true' -notin $h.SecurityOpt -or $mountsJson -notin @('[]','null') -or $bindsJson -notin @('[]','null') -or $portsJson -notin @('{}','null')) { throw 'Container envelope invalid; not started.' }
    # Use exit status AND inspected container state, not output alone.
    & docker start -a $container | Set-Content -Encoding UTF8 (Join-Path $run 'probe.json')
    $startExit = $LASTEXITCODE
    $state = D container inspect --format '{{json .State}}' $container | ConvertFrom-Json
    SaveJson ([ordered]@{startExit=$startExit;exitCode=$state.ExitCode;oom=$state.OOMKilled;status=$state.Status;started=$state.StartedAt;finished=$state.FinishedAt}) 'container-state.json'
    if ($startExit -ne 0 -or $state.ExitCode -ne 0 -or $state.OOMKilled -or $state.Status -ne 'exited') { throw 'Offline infrastructure probe failed; preserve container for review.' }
    $probe = Get-Content (Join-Path $run 'probe.json') -Raw | ConvertFrom-Json
    if ($probe.status -ne 'PASS') { throw 'Probe did not pass.' }
    D rm $container | Out-Null
    # Read-only host metadata discovery: exact release manifests and daily checksum candidates.
    $targets = @(
        @{kind='sdk';version='10.0.100-preview.3.25125.5';channel='10.0'},
        @{kind='sdk';version='12.0.100-alpha.1.26555.106';channel='12.0'},
        @{kind='sdk';version='10.0.100';channel='10.0'},
        @{kind='aspnetcore-runtime';version='8.0.11';channel='8.0'},
        @{kind='aspnetcore-runtime';version='10.0.15';channel='10.0'}
    )
    $records = @()
    $manifests = @{}
    foreach ($channel in @('8.0','10.0','12.0')) {
        $url = "https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/$channel/releases.json"
        $dest = Join-Path $run "releases-$channel.json"
        $record = FetchMetadata $url $dest
        $records += $record
        if ($record.http -eq '200' -and $record.curlExit -eq 0) {
            $manifests[$channel] = Get-Content $dest -Raw | ConvertFrom-Json
        }
    }
    $candidates = @()
    foreach ($t in $targets) {
        $v = $t.version
        $kind = $t.kind
        $file = if ($kind -eq 'sdk') {"dotnet-sdk-$v-linux-x64.tar.gz"} else {"aspnetcore-runtime-$v-linux-x64.tar.gz"}
        $hits = @()
        if ($manifests.ContainsKey($t.channel)) {
            foreach ($release in $manifests[$t.channel].releases) {
                $components = @()
                if ($kind -eq 'sdk') {
                    foreach ($key in @('sdk','sdks')) {
                        if ($release.PSObject.Properties[$key]) { $components += @($release.$key) }
                    }
                } elseif ($release.PSObject.Properties['aspnetcore-runtime']) { $components += @($release.'aspnetcore-runtime') }
                foreach ($component in $components) {
                    if ($null -eq $component -or $component.version -ne $v) { continue }
                    foreach ($f in $component.files) {
                        if ($f.rid -eq 'linux-x64' -and $f.url.EndsWith("/$file") -and $f.hash -match '^[0-9a-fA-F]{128}$') {
                            $hits += [ordered]@{url=$f.url;sha512=$f.hash;source="https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/$($t.channel)/releases.json"}
                        }
                    }
                }
            }
        }
        $daily = @()
        if ($kind -eq 'sdk' -and $v.Contains('-') -and $hits.Count -eq 0) {
            foreach ($feed in @('https://ci.dot.net/public','https://builds.dotnet.microsoft.com/dotnet')) {
                $archive = "$feed/Sdk/$v/$file"
                $label = if ($feed -match 'ci.dot.net') {'ci'} else {'builds'}
                $dest = Join-Path $run "$label-$v.sha512.txt"
                $request = FetchMetadata "$archive.sha512" $dest
                $records += $request
                if ($request.http -eq '200' -and $request.curlExit -eq 0) {
                    $body = (Get-Content $dest -Raw).Trim()
                    if ($body -match '^([0-9A-Fa-f]{128})(?:\s+\*?[^/\r\n]+)?$') {
                        $daily += [ordered]@{url=$archive;sha512=$Matches[1];source="$archive.sha512"}
                    }
                }
            }
        }
        $candidates += [ordered]@{kind=$kind;version=$v;releaseMetadata=$hits;dailyCandidates=$daily;status=if ($hits.Count -gt 0 -or $daily.Count -gt 0) {'CANDIDATE_REVIEW_REQUIRED'} else {'BLOCKED_OR_UNRESOLVED'}}
    }
    SaveJson $records 'metadata-requests.json'
    SaveJson $candidates 'toolchain-candidates.json'
    SaveJson ([ordered]@{status='STAGE1_COMPLETE_REVIEW_REQUIRED';testsRun=0;archiveDownloads=0;note='Metadata candidate discovery only; no archive availability or SDK qualification claim. Confirm Docker Desktop app version 4.100.1 separately.'}) 'status.json'
} catch {
    $failed = $true
    # Do not publish local paths or exception details without owner review.
    SaveJson ([ordered]@{status='BLOCKED';testsRun=0;message=$_.Exception.Message;container=$container}) 'status.json'
    Write-Warning $_.Exception.Message
} finally {
    $hashes = @(Get-ChildItem $run -File | Sort-Object Name | ForEach-Object { '{0}  {1}' -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant(), $_.Name })
    $hashes | Set-Content -Encoding ascii (Join-Path $run 'SHA256SUMS')
    Write-Host "Local evidence: $run"
    Write-Host 'Review status.json. Do not run YARP tests or clean a failed container before evidence review.'
}
if ($failed) { exit 2 }
