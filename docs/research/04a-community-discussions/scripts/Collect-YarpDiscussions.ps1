# Activity 4A research evidence collection. Read-only public GitHub GraphQL queries.
# Requires PowerShell 7 and an authenticated gh CLI. No token is read or printed.
# Execute outside the reserved Activity 8C experimental environment.
[CmdletBinding()]
param(
    [string]$InventoryDirectory = 'D:\yarp-4a-inventory',
    [string]$OutputZip = (Join-Path $HOME 'Downloads\yarp-4a-threads.zip'),
    [ValidateRange(1,352)][int]$MaxThreads = 352
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$root = Join-Path $InventoryDirectory 'stage2'
$threads = Join-Path $root 'threads'
New-Item -ItemType Directory -Path $threads -Force | Out-Null
function UtcNow { [DateTime]::UtcNow.ToString('o') }
function Save-Json($Object, [string]$Path) {
    $tmp = "$Path.tmp"
    $Object | ConvertTo-Json -Depth 100 | Set-Content -LiteralPath $tmp -Encoding utf8
    Move-Item -LiteralPath $tmp -Destination $Path -Force
}
function Invoke-ReadQuery([string]$Query, [hashtable]$Variables) {
    $request = @{query=$Query; variables=$Variables} | ConvertTo-Json -Depth 20 -Compress
    $raw = $request | & gh api graphql --input -
    if ($LASTEXITCODE -ne 0) { throw "GitHub CLI returned exit code $LASTEXITCODE. Stop and inspect the error above." }
    $response = ($raw -join "`n") | ConvertFrom-Json -Depth 100
    if ($response.errors -or -not $response.data) { throw ('GraphQL errors: ' + ($response.errors | ConvertTo-Json -Compress -Depth 10)) }
    if ($response.data.rateLimit -and $response.data.rateLimit.remaining -lt 50) { throw 'GraphQL rate limit reserve below 50; resume after reset.' }
    return [ordered]@{retrievedUtc=(UtcNow); variables=$Variables; response=$response}
}
function Assert-Page($Connection, $Seen, [string]$Label) {
    if ($null -eq $Connection -or $null -eq $Connection.pageInfo) { throw "Missing connection: $Label" }
    if ($Connection.pageInfo.hasNextPage) {
        $cursor = $Connection.pageInfo.endCursor
        if (-not $cursor -or -not $Seen.Add([string]$cursor)) { throw "Missing/repeated cursor: $Label" }
    }
}
$meta = Get-Content -LiteralPath (Join-Path $InventoryDirectory 'inventory.json') -Raw | ConvertFrom-Json -Depth 100
$nodes = @($meta | ForEach-Object { $_.data.repository.discussions.nodes })
if ($nodes.Count -ne 352 -or @($nodes.number | Sort-Object -Unique).Count -ne 352) { throw 'Expected the validated 352-record Stage 1 inventory.' }
if (@($nodes | Where-Object { $_.url -ne "https://github.com/dotnet/yarp/discussions/$($_.number)" }).Count) { throw 'Unexpected repository URL.' }
$commentFields = 'id url body createdAt updatedAt author { login } authorAssociation isAnswer isMinimized minimizedReason deletedAt replyTo { id } reactions(first:1) { totalCount }'
$threadQuery = @'
query($number:Int!, $cursor:String) {
 repository(owner:"dotnet",name:"yarp") {
  discussion(number:$number) {
   id number title url body createdAt updatedAt closed closedAt locked
   isAnswered answerChosenAt answer { id url }
   category { id name slug isAnswerable }
   author { login } authorAssociation upvoteCount reactions(first:1) { totalCount }
   comments(first:20,after:$cursor) {
    totalCount pageInfo { hasNextPage endCursor }
    nodes { COMMENT_FIELDS replies(first:20) { totalCount pageInfo { hasNextPage endCursor } nodes { COMMENT_FIELDS } } }
   }
  }
 }
 rateLimit { cost remaining resetAt }
}
'@
$threadQuery = $threadQuery.Replace('COMMENT_FIELDS',$commentFields)
$replyQuery = @'
query($id:ID!, $cursor:String) {
 node(id:$id) { ... on DiscussionComment {
  id replies(first:50,after:$cursor) { totalCount pageInfo { hasNextPage endCursor } nodes { COMMENT_FIELDS } }
 } }
 rateLimit { cost remaining resetAt }
}
'@
$replyQuery = $replyQuery.Replace('COMMENT_FIELDS',$commentFields)
$inventoryQuery = @'
query($cursor:String) {
 repository(owner:"dotnet",name:"yarp") {
  nameWithOwner
  discussions(first:50,after:$cursor,orderBy:{field:CREATED_AT,direction:ASC}) {
   totalCount pageInfo { hasNextPage endCursor }
   nodes { id number title url createdAt updatedAt closed closedAt locked isAnswered answerChosenAt answer {id url} category {id name slug isAnswerable} author {login} authorAssociation upvoteCount comments(first:1){totalCount} }
  }
 }
 rateLimit {cost remaining resetAt}
}
'@
$schemaQuery = @'
query { __type(name:"Repository") { fields { name args { name type { kind name ofType {kind name} } } } } rateLimit {cost remaining resetAt} }
'@
$manifestPath = Join-Path $root 'run-manifest.json'
$start = UtcNow
$run = [ordered]@{startedUtc=$start; finishedUtc=$null; stage1Sha256=(Get-FileHash -LiteralPath (Join-Path $InventoryDirectory 'inventory.json') -Algorithm SHA256).Hash; requestedThreads=$nodes.Count; maxNewThreads=$MaxThreads; status='running'; error=$null; completedFiles=0; queries=@{thread=$threadQuery;reply=$replyQuery;inventory=$inventoryQuery;schema=$schemaQuery}; cliVersion=((& gh --version) -join "`n")}
$prior = @(Get-ChildItem -LiteralPath $threads -Filter '*.json' -File)
# Refuse to mix prior data with a different inventory.
if ($prior.Count) {
    if (-not (Test-Path -LiteralPath $manifestPath)) { throw 'Prior threads exist without a manifest. Preserve them and use a clean output directory.' }
    $old = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json -Depth 100
    if ($old.stage1Sha256 -ne $run.stage1Sha256) { throw 'Prior stage2 data belongs to a different inventory.' }
}
Save-Json $run $manifestPath
try {
    $new = 0
    foreach ($n in $nodes) {
        $path = Join-Path $threads ("{0}.json" -f $n.number)
        if (Test-Path -LiteralPath $path) { continue }
        if ($new -ge $MaxThreads) { break }
        $pages = [System.Collections.Generic.List[object]]::new()
        $extra = [System.Collections.Generic.List[object]]::new()
        $seen = [System.Collections.Generic.HashSet[string]]::new()
        $cursor = $null
        do {
            $page = Invoke-ReadQuery $threadQuery @{number=[int]$n.number;cursor=$cursor}
            $d = $page.response.data.repository.discussion
            if ($null -eq $d -or $d.id -ne $n.id) { throw "Discussion missing or ID changed: $($n.number)" }
            $pages.Add($page)
            Assert-Page $d.comments $seen "discussion $($n.number) comments"
            foreach ($comment in $d.comments.nodes) {
                $replySeen = [System.Collections.Generic.HashSet[string]]::new()
                $rc = $comment.replies
                Assert-Page $rc $replySeen "comment $($comment.id) replies"
                while ($rc.pageInfo.hasNextPage) {
                    $rp = Invoke-ReadQuery $replyQuery @{id=$comment.id;cursor=$rc.pageInfo.endCursor}
                    if ($rp.response.data.node.id -ne $comment.id) { throw "Reply parent missing: $($comment.id)" }
                    $extra.Add($rp)
                    $rc = $rp.response.data.node.replies
                    Assert-Page $rc $replySeen "comment $($comment.id) replies"
                }
            }
            $cursor = $d.comments.pageInfo.endCursor
        } while ($d.comments.pageInfo.hasNextPage)
        Save-Json ([ordered]@{number=$n.number;id=$n.id;completedUtc=(UtcNow);threadPages=$pages.ToArray();additionalReplyPages=$extra.ToArray()}) $path
        $new++
        Write-Host "Saved discussion #$($n.number) ($new new this run)"
        Start-Sleep -Milliseconds 250
    }
    $run.completedFiles = @(Get-ChildItem -LiteralPath $threads -Filter '*.json' -File).Count
    if ($run.completedFiles -eq $nodes.Count) {
        $pages = [System.Collections.Generic.List[object]]::new()
        $seen = [System.Collections.Generic.HashSet[string]]::new()
        $cursor = $null
        do {
            $p = Invoke-ReadQuery $inventoryQuery @{cursor=$cursor}
            $pages.Add($p)
            $c = $p.response.data.repository.discussions
            Assert-Page $c $seen 'final inventory'
            $cursor = $c.pageInfo.endCursor
        } while ($c.pageInfo.hasNextPage)
        Save-Json ($pages.ToArray()) (Join-Path $root 'inventory-after.json')
        Save-Json (Invoke-ReadQuery $schemaQuery @{}) (Join-Path $root 'repository-schema.json')
        $run.status='collection-finished-pending-reconciliation'
    } else { $run.status='partial-checkpoint' }
} catch {
    $run.status='stopped-error'
    $run.error=$_.Exception.Message
    Write-Warning $run.error
} finally {
    $run.completedFiles = @(Get-ChildItem -LiteralPath $threads -Filter '*.json' -File).Count
    $run.finishedUtc = UtcNow
    Save-Json $run $manifestPath
    # Archive only the evidence, not credentials or any other local files.
    New-Item -ItemType Directory -Path (Split-Path -Parent $OutputZip) -Force | Out-Null
    $archivePaths = @($threads) + @(Get-ChildItem -LiteralPath $root -Filter '*.json' -File | ForEach-Object FullName)
    Compress-Archive -Path $archivePaths -DestinationPath $OutputZip -Force
    Write-Host "Status: $($run.status); saved $($run.completedFiles)/$($nodes.Count) threads. Evidence: $OutputZip"
}
if ($run.status -eq 'stopped-error') { exit 1 }
