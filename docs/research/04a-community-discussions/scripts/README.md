# Activity 4A — versioned read-only collection scripts

These scripts support documentary evidence retrieval only. They do not implement or exercise YARP. Use a machine outside reserved Activity 8C resources, or obtain an explicit central coordination exception. Requires PowerShell 7 and an existing authorized GitHub CLI login. No credentials, raw discussion bodies or evidence ZIPs belong in this public repository.

## Stage 1

[Collect-YarpInventory.ps1](Collect-YarpInventory.ps1) packages the previously successful inventory queries with PowerShell timestamp handling. The script wrapper itself has not been executed. It requires an empty inventory directory and refuses to overwrite the output archive. The owner already completed Stage 1; do not rerun or replace the accepted inventory for this collection.

## Stage 2

[Collect-YarpDiscussions.ps1](Collect-YarpDiscussions.ps1) is the collector supplied to the owner for the verified 352-record inventory. Defaults: D:\yarp-4a-inventory input; Downloads\yarp-4a-threads.zip output. Completed records persist under the inventory directory stage2/threads, not the repository. Use -InventoryDirectory and -OutputZip for other paths.

From the scripts directory in a clean updated checkout:

```powershell
.\Collect-YarpDiscussions.ps1 -MaxThreads 5
```

Upload the qualification ZIP privately for inspection before running the full collection. If qualified:

```powershell
.\Collect-YarpDiscussions.ps1
```

MaxThreads counts new records. Existing saved records are skipped. The ZIP is replaced on each run; keep a separate copy of the qualification ZIP if needed. Preserve the input inventory and stage2 directory. Do not run simultaneous collectors or commit evidence. Collector checks cursors and records response pages; full counts, duplicate IDs, answer IDs and drift are independently reconciled after collection.

The Stage 2 script is not yet qualified against live GraphQL or executed in PowerShell by the assistant. Stage 1 wrapper also unexecuted. Report any errors with the ZIP, excluding credentials. No formal research acceptance implied.

## Stage 2 correction — 2026-12-04

[Structural reconciliation](../stage2-collection-validation.md) passed 352/352; original collector had reversible Unicode decoding errors. Updated collector requires PowerShell 7.4+. Preserve the original stage2 directory and full ZIP. Run only:

```powershell
.\Collect-YarpDiscussions.ps1 -VerifyUnicode
```

This uses stage2-unicode-verification and writes Downloads\yarp-4a-unicode-verification.zip. Only 54 affected threads, final metadata, schema and filtered count queries are retrieved. Do not rerun original collection. Upload the new ZIP privately. The corrected mode has not been executed yet; any errors should be reported. Earlier unqualified wording above is historical; original collection and resume have passed, corrected encoding mode pending.

**Current status:** Unicode verification completed successfully. All 54 corrected records replaced the affected records in the working corpus; all independent counts match. No further collection requested. Earlier execution instructions describe reproducibility, not a pending owner action. See [collection validation](../stage2-collection-validation.md).
