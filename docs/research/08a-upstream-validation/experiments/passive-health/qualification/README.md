# Stage 1 — Local qualification and exact SDK metadata discovery

Authorized by [resumption record](../resumption.md). This is a bounded first-stage qualification package, not a YARP test harness and not proof of exact SDK availability. No source checkout, archive download, SDK installation, restore, build, test or dependency acquisition performed by this package. The existing smoke image is reused by immutable identity; no image rebuild.

## Windows PowerShell (from research repository root)
Ensure Docker Desktop is running in Linux mode and no other containers are running. Confirm Desktop app version 4.100.1 in About; no other package active. Stop on any deviation, no automatic configuration changes.

```powershell
git pull --ff-only
Set-Location docs/research/08a-upstream-validation/experiments/passive-health/qualification
powershell -NoProfile -ExecutionPolicy Bypass -File .\preflight.ps1
```

Inspect the script before execution. Process-only bypass. The script checks repository cleanliness, local Docker context, accepted engine/image identity, conservative host capacity (6 GiB usable engine memory to leave headroom; not an increased container allocation), checkout-drive free space, exact 2 CPU/4 GiB/no swap/256 pids envelope, offline loopback and resource observations. The probe timeout is 60s for infrastructure only, not an experimental deadline. No other running containers allowed as conservative serial check. Host checkout-drive check and container free-space check do not prove physical Docker backing storage capacity; owner should confirm >=25 GiB physical space on Docker Desktop disk-image drive too. Desktop app version and physical backing disk require manual confirmation. Failed container is retained for evidence; no prune.

After successful probe, host curl requests only fixed official Microsoft release metadata and candidate CI SHA-512 sidecar paths. No redirects followed; non-200 responses and missing hashes are unresolved, not conclusive proof the archive no longer exists. Release metadata matches exact version/Linux x64 only. Daily checksum candidates are not automatically trusted: require provenance review, availability, agreement where multiple results and actual downloaded hash verification before installation. No arbitrary archive URLs executed. See Microsoft [daily build verification](https://learn.microsoft.com/dotnet/core/tools/dotnetup/concepts/download-verification), [CI domains](https://github.com/dotnet/announcements/issues/336), [installation documentation](https://learn.microsoft.com/dotnet/core/tools/dotnet-install-script). The approved exact historical preview differs from the public preview 3 (25201.16), so do not substitute. A separate restricted archive acquisition and capped offline provisioning step must follow. No package feed allowlist enforcement attempted in this stage; no restore authorized by this script.

## Return evidence

```powershell
$run = Get-ChildItem .\local-results -Directory | Sort-Object Name -Descending | Select-Object -First 1
Get-Content (Join-Path $run.FullName 'status.json')
Compress-Archive -Path $run.FullName -DestinationPath (Join-Path $PWD "qualification-$($run.Name).zip")
```

Upload the ZIP after review; provide confirmed Desktop app version and Docker backing-drive free capacity. ZIP is ignored locally. No automatic Git push. If status is BLOCKED, send the available evidence instead of retrying with changed limits or image. On successful probe the named disposable container is removed after evidence captured. On failure, preserve it and do not globally prune. For a retained container, after review, use only the exact name in status.json; inspect/log/export as needed before removal. Do not run the shared generic lab run command as if it were the actual experiment.

## Next gate

Inspect returned evidence/checksums and resolve exact archive identities, then create separate per-lane offline provisioning/runtime-binding probe under accepted resource limits. Only after qualifying exact lane toolchain and controlled dependency/build requirements prepare/execute YARP harness/controls. No experimental assertions executed. All 90 historical NOT RUN rows remain unchanged. Stage 1 scripts statically reviewed but not executed on Windows or Docker by ChatGPT; this is the first local validation. All original cases, caps and criteria retained. Qualification preparation is separately timed from the approved experimental wall budget; actual restore/build/test timing remains subject to accepted accounting.

