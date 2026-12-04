# Retrieval and coverage reconciliation

**Complete relative to the API-visible corpus on 2026-12-04 UTC.** Independent category and state/answer filters agree with the primary chronological enumeration. [Stage 1](stage1-inventory-validation.md), [collection validation](stage2-collection-validation.md), [352-record inventory](data/discussions.csv).

| Category | Open | Closed | Answered | Unanswered | Total |
|---|---:|---:|---:|---:|---:|
| General | 62 | 4 | 62 | 4 | 66 |
| Ideas | 17 | 0 | 17 | 0 | 17 |
| Polls | 0 | 0 | 0 | 0 | 0 |
| Q&A | 252 | 13 | 255 | 10 | 265 |
| Show and tell | 4 | 0 | 3 | 1 | 4 |
| Total | 335 | 17 | 337 | 15 | 352 |

All five categories enumerated; Polls non-answerable and empty. All other categories answerable. 0 locked. 8 chronological discussion pages (50×7 + 2). All 352 canonical numbers and node IDs unique; none missing from returned denominator. 352 bodies, 530 comments, 780 replies; 337 answer IDs matched. No known inaccessible thread in the returned connection. GitHub API may omit deleted, private or otherwise invisible content; not possible to infer it from gaps in shared issue numbering. Final inventory compared field by field against original with zero differences. Retrieval window approximately 2026-12-04 17:43–18:05 UTC; initial category start was before corrected timestamp. Creation range 2020-05-21 to 2026-11-24. No evidence of observed metadata drift across sweeps, but not an atomic snapshot. All 54 affected Unicode records replaced directly from corrected API collection; counts unchanged.

Historical web retrieval attempts: 18 distinct listing routes (13 successes/5 failures), covering all visible categories and closed General/Q&A, inconsistent cache vintages; GitHub connector rejected Discussions endpoints and direct container networking unavailable. Those limitations have been resolved for API-visible collection by authorized owner export; public listing-only 14-thread checkpoint superseded. Details recoverable in Git history. Full bodies and metadata retained privately; derived core inventory versioned, extended metadata CSV privately generated. No bulk republishing. 352/352 returned threads now have a topic, paraphrased disposition and source link in data/semantic-review.csv; exact set reconciliation against the core inventory passed. Narrative-level review 352/352: previous 98 and remaining 254, the latter containing 948 response messages. All returned discussion narratives and relevant follow-up prose assessed; no excerpt-only or wholly unreviewed returned thread remains, zero known inaccessible returned records. Exact set reconciliation against core inventory passed; 1,310 response bodies also screened for late corrections. Fenced code/logs, images and unrelated external artifacts not exhaustively verified. No additional owner collection required.
