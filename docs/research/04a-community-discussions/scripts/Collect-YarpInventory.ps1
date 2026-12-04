# Activity 4A research evidence collection. Read-only public GitHub GraphQL queries.
# Requires PowerShell 7 and authenticated gh CLI. Run outside reserved experiment resources.
[CmdletBinding()]
param(
    [string]$InventoryDirectory = 'D:\yarp-4a-inventory',
    [string]$OutputZip = (Join-Path $HOME 'Downloads\yarp-4a-inventory.zip')
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
New-Item -ItemType Directory -Path $InventoryDirectory -Force | Out-Null
if (@(Get-ChildItem -LiteralPath $InventoryDirectory -Force).Count) {
    throw 'Inventory directory is not empty. Preserve the existing evidence and specify a new directory.'
}
$start = Join-Path $InventoryDirectory 'started-utc.txt'
[DateTime]::UtcNow.ToString('o') | Set-Content -LiteralPath $start -Encoding utf8
& gh --version | Set-Content -LiteralPath (Join-Path $InventoryDirectory 'cli-version.txt') -Encoding utf8
if ($LASTEXITCODE -ne 0) { throw 'GitHub CLI version check failed.' }
$categoriesQuery = @'
query($endCursor: String) {
  repository(owner:"dotnet", name:"yarp") {
    nameWithOwner
    discussionCategories(first:50, after:$endCursor) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { id name slug isAnswerable }
    }
  }
}
'@
$inventoryQuery = @'
query($endCursor: String) {
  repository(owner:"dotnet", name:"yarp") {
    nameWithOwner
    discussions(first:50, after:$endCursor,
      orderBy:{field:CREATED_AT,direction:ASC}) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes {
        id number title url createdAt updatedAt closed closedAt locked
        isAnswered answerChosenAt answer { id url }
        category { id name slug isAnswerable }
        author { login } authorAssociation upvoteCount
        comments(first:1) { totalCount }
      }
    }
  }
}
'@
foreach ($item in @(
    @{file='categories.json'; query=$categoriesQuery},
    @{file='inventory.json'; query=$inventoryQuery}
)) {
    $path = Join-Path $InventoryDirectory $item.file
    & gh api graphql --paginate --slurp -f "query=$($item.query)" > $path
    if ($LASTEXITCODE -ne 0) { throw "GraphQL collection failed: $($item.file). Preserve partial evidence." }
    $pages = @(Get-Content -LiteralPath $path -Raw | ConvertFrom-Json -Depth 100)
    if (-not $pages.Count -or @($pages | Where-Object { $_.errors -or -not $_.data.repository }).Count) {
        throw "Missing data or GraphQL errors in $($item.file)."
    }
}
[DateTime]::UtcNow.ToString('o') | Set-Content -LiteralPath (Join-Path $InventoryDirectory 'finished-utc.txt') -Encoding utf8
$paths = @('categories.json','inventory.json','started-utc.txt','finished-utc.txt','cli-version.txt' | ForEach-Object { Join-Path $InventoryDirectory $_ })
if (Test-Path -LiteralPath $OutputZip) { throw 'Output ZIP already exists; specify a new path to preserve earlier evidence.' }
New-Item -ItemType Directory -Path (Split-Path -Parent $OutputZip) -Force | Out-Null
Compress-Archive -LiteralPath $paths -DestinationPath $OutputZip
Write-Host "Inventory evidence: $OutputZip"
