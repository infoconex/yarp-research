# Static schedule integrity check. No Docker, build, network or scientific execution.
[CmdletBinding()]
param()
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$expected = @{
    'workload-cells.csv' = '32c25b732e6b3ac22f18fe412e5bea2b6799a973'
    'scientific-schedule.csv' = '430ca1e62a2d36903075c7f10397f96e892c22f5'
    'budget-summary.csv' = '0d27d411ad82777c6ef9ba9552bbb1703c133691'
    'qualification-controls.csv' = '3c3bac6317db9076c84fa54287b317df880b4f3c'
}
foreach ($name in $expected.Keys) {
    $path = Join-Path (Join-Path $root 'data') $name
    # Git applies the checkout's line-ending normalization for the path.
    $hash = (& git -C $root hash-object -- $path)
    if ($LASTEXITCODE -ne 0 -or "$hash".Trim() -ne $expected[$name]) {
        throw "Accepted input changed: $name"
    }
}
$cells = @(Import-Csv (Join-Path $root 'data/workload-cells.csv'))
$rows = @(Import-Csv (Join-Path $root 'data/scientific-schedule.csv'))
$groups = @(Import-Csv (Join-Path $root 'data/budget-summary.csv'))
$q = @(Import-Csv (Join-Path $root 'data/qualification-controls.csv'))
if ($cells.Count -ne 153 -or $rows.Count -ne 2028 -or $groups.Count -ne 6) { throw 'Schedule count mismatch' }
$byId = @{}
foreach ($cell in $cells) {
    if ($byId.ContainsKey($cell.cell_id)) { throw 'Duplicate cell' }
    $byId.Add($cell.cell_id,$cell)
}
$modes = @{
    S01 = @('direct','native'); S02 = @('header','prefix')
    S03 = @('native-early','pre-cap'); S04 = @('direct','native','header','prefix')
    S05 = @('native','prefix'); S06 = @('one-send','negative-replay')
}
$seen = @{}
[long]$requests = 0
[long]$traffic = 0
$sequence = 0
foreach ($row in $rows) {
    $sequence++
    if ([int]$row.sequence -ne $sequence -or $row.lane -notin @('S','M') -or
        [int]$row.rep -notin @(1,2,3) -or [int]$row.seed -ne (8100+[int]$row.rep)) { throw 'Sequence/lane/seed mismatch' }
    $cell = $byId[$row.cell_id]
    if ($null -eq $cell -or $cell.group -ne $row.group -or $row.mode -notin $modes[$row.group]) { throw 'Unknown cell/mode' }
    $key = "$($row.cell_id)/$($row.lane)/$($row.rep)/$($row.mode)"
    if ($seen.ContainsKey($key)) { throw "Duplicate trial $key" }
    $seen.Add($key,$true)
    if ([int]$row.concurrency -lt 1 -or [int]$row.concurrency -gt 4 -or
        [int]$row.concurrency -ne [int]$cell.concurrency) { throw 'Concurrency mismatch' }
    $legs = if ($row.mode -eq 'direct') { 1 } else { 2 }
    $replay = if ($row.mode -eq 'negative-replay') { [long]$cell.negative_replay_max } else { 0 }
    $n = [long]$cell.main_requests + [long]$cell.warmup_requests + [long]$cell.pre_controls + [long]$cell.post_controls + $replay
    $body = [long]$cell.main_payload_bound_one_leg_bytes + [long]$cell.warmup_payload_one_leg_bytes +
        ([long]$cell.pre_controls + [long]$cell.post_controls)*2048 + $replay*[long]$cell.main_payload_bound_one_leg_bytes
    $b = $legs*($body+$n*16384)
    if ([long]$row.main_requests -ne [long]$cell.main_requests -or
        [long]$row.warmup_requests -ne [long]$cell.warmup_requests -or
        [long]$row.pre_controls -ne [long]$cell.pre_controls -or [long]$row.post_controls -ne [long]$cell.post_controls -or
        [long]$row.explicit_replay -ne $replay -or [long]$row.legs -ne $legs -or
        [long]$row.total_requests -ne $n -or [long]$row.payload_bound_one_leg_bytes -ne $body -or
        [long]$row.reserved_traffic_bytes -ne $b) { throw "Accounting mismatch: $key" }
    $requests += $n
    $traffic += $b
}
foreach ($cell in $cells) {
    foreach ($lane in @('S','M')) {
        foreach ($rep in 1..3) {
            foreach ($mode in $modes[$cell.group]) {
                if (-not $seen.ContainsKey("$($cell.cell_id)/$lane/$rep/$mode")) { throw 'Missing trial' }
            }
        }
    }
}
$ceilings = @{S01=30;S02=70;S03=110;S04=215;S05=100;S06=25}
foreach ($g in $groups) {
    $subset = @($rows | Where-Object group -eq $g.group)
    if ($subset.Count -ne [int]$g.trials -or @($cells | Where-Object group -eq $g.group).Count -ne [int]$g.cells -or
        [long](($subset | Measure-Object total_requests -Sum).Sum) -ne [long]$g.total_requests -or
        [long](($subset | Measure-Object reserved_traffic_bytes -Sum).Sum) -ne [long]$g.reserved_traffic_bytes -or
        [int]$g.proposed_ceiling_min -ne $ceilings[$g.group]) { throw "Group totals differ: $($g.group)" }
}
$qReq = [long](($q | Measure-Object reserved_requests -Sum).Sum)
$qBytes = [long](($q | Measure-Object reserved_traffic_bytes -Sum).Sum)
if ($requests -ne 7632 -or $traffic -ne 232926801408 -or $qReq -ne 116 -or $qBytes -gt 16GB -or
    ($requests+256) -gt 9000 -or ($traffic+16GB) -gt 260GB) { throw 'Accepted totals/caps differ' }
[ordered]@{
    status='STATIC_SCHEDULE_VALID'; cells=$cells.Count; trials=$rows.Count
    scienceRequests=$requests; scienceReservedBytes=$traffic
    qualificationPlannedRequests=$qReq; qualificationPlannedBytes=$qBytes
    qualificationCapRequests=256; qualificationCapBytes=16GB
    packageCapRequests=9000; packageCapBytes=260GB; packagePlanningMinutes=630
    scientificExecutionAuthorized=$false
} | ConvertTo-Json
