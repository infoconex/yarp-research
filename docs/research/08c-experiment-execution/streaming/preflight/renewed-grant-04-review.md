# Reservation 8C1-QUAL-20261204-04 — preflight and binding review

## Owner-local inventory (reported, not independently measured)

Inventory observed 2026-12-05T03:13:58.9253698+00:00 (December 4 Pacific). Clean main fast-forwarded to grant 4c1dcfbb425903b3ea0a2f7bad73a48235590a66; read-only Get-Preflight returned INVENTORY_ONLY_REVIEW_REQUIRED and STATIC_SCHEDULE_VALID. Reservation and source revision match grant. No containers launched.

| Observation | Reported value |
|---|---:|
| Host logical CPUs | 12 |
| Host visible physical bytes | 16853491712 |
| Host free physical bytes | 5868953600 |
| Engine CPUs / RAM bytes | 8 / 8168046592 |
| Backing free bytes | 586961059840 |
| Running containers / retained volumes | 0 / 14 |
| Docker Server / Compose | 29.10.1 / 5.8.1 |
| Engine / cgroup | Linux x86_64 / v2, cgroupfs |

Five reported available-byte samples: 5829591040, 5826351104, 5848141824, 5863460864, 5866262528. All exceed 5 GiB; all page input/output samples zero. Nominal resource screen passes. Static schedule: 153 cells, 2028 scientific trials, 7632 science requests, 232926801408 science reserved bytes, 116 planned qualification requests, 11345428480 qualification reserved bytes. Science disabled. Existing archive/storage review historical; current actual backing location and continuing applicability must be confirmed before receipt. Runtime headroom and corrected build remain unverified. Original inventory retained outside checkout; observations above transcribed from owner output, not a replacement receipt.

## Deterministic launch-binding conflict — HOLD before preparation

Reviewed source 9f4bb816b64fa75e78f8a7832c0f8c2e30fbdd0b; reviewed documentation snapshot bbdeb33627916e90aa51219e796d0cd6813c8742. Central grant binds the former. Invoke-Qualification.ps1 uses git diff --quiet between ImplementationRevision and current HEAD over the complete harness, tools, data and .dockerignore paths. GitHub compare verified eleven documentation-only changes from source to documentation snapshot, including harness/README.md, harness/orchestration/science-authority-contract.md and tools/README.md. Those three are inside the guarded paths, so the exact granted revision would be rejected with 'Granted code or data changed' even though executable source and workload are unchanged. This is a static conclusion; launch was not attempted. The documentation snapshot to central grant comparison contains only thirteen shared coordination/root documentation paths and no changes under the activity directory.

**Minimal remedy:** Central coordination should retain the active exclusive token and amend its binding to bbdeb33627916e90aa51219e796d0cd6813c8742 as the full reviewed implementation-and-documentation snapshot, preserving 9f4bb816b64fa75e78f8a7832c0f8c2e30fbdd0b as the actual source implementation revision. Issue exact amended grant commit; no code changes, guard bypass, new scientific approval, scope expansion, or new reservation requested. Reverify current main and guarded paths after amendment, refresh inventory and confirm storage/archive applicability before receipt. Existing 15-minute receipt freshness remains. No preparation receipt created, no corrected compilation, qualification or science, no new resources or cleanup needed. Existing evidence, caches and volumes preserved. All three prior tokens retired. Operational elapsed durations remain planning estimates only.
