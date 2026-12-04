# Stage 1 — GraphQL inventory validation

Owner supplied private yarp-4a-inventory.zip, SHA-256 bfbc0c31cc45c0048a716f58e2fa1b6168977a8efc50779e9f977ece318a0c43. Inventory JSON SHA-256 6354d2ee136ebc6fdd3acb30533f5592b0331b7fe37f315be7e7a1b2a80da2bd. Categories JSON SHA-256 d74055fca81133f50afb48ccc7ad1516c1575bff405dce552e3a1db815e8719f. Archive inspected programmatically. CLI 2.103.3; recorded start 2026-12-04T17:43:00Z (corrected PowerShell timestamp after initial category query); finish 17:43:59Z. Original category retrieval start unknown. Raw export retained privately, not republished.

Category connection: totalCount 5, five unique categories, terminal page. Discussion connection: eight pages, sizes 50/50/50/50/50/50/50/2, all report totalCount 352, eight distinct cursors, terminal hasNextPage false, 352 unique IDs and numbers, chronological creation ordering, all category IDs match, no response errors. Range 2020-05-21T07:53:38Z to 2026-11-24T15:16:17Z. Latest updatedAt 2026-11-24T16:01:44Z. Complete relative to returned connection, not proof of deleted/private records or atomic snapshot. Independent state/category queries and post-collection drift reconciliation outstanding.

| Category | Open | Closed | Answered | Unanswered | Total |
|---|---:|---:|---:|---:|---:|
| General | 62 | 4 | 62 | 4 | 66 |
| Ideas | 17 | 0 | 17 | 0 | 17 |
| Polls | 0 | 0 | 0 | 0 | 0 |
| Q&A | 252 | 13 | 255 | 10 | 265 |
| Show and tell | 4 | 0 | 3 | 1 | 4 |
| Total | 335 | 17 | 337 | 15 | 352 |

Polls not answerable, other four categories answerable. 337/352 marked answered (95.74%); not correctness, satisfaction or maintainer response rate. All answer IDs and timestamps agree with answered flags, closure timestamps with closed flags. 0 locked, 3 null authors. 530 top-level comments, maximum 16 in one thread, eight threads with zero comments. Nested reply count not collected. 413 discussion upvotes (not unique users). Median elapsed creation-to-answer selection ~6.04 days among answered only; not response time; no censoring correction. All 14 checkpoint records reconcile number, state, answer flag, top-level comment count.

Creation cohorts: 2020=42; 2021=87; 2022=81; 2023=65; 2024=41; 2025=33; 2026=3. First and last years partial. Fewer new discussions in observed corpus is a sustainability lead, not proof of lower adoption or maintenance. Full bodies and responses needed for interpretation.

## Next stage

Read-only PowerShell collector prepared for private owner execution, default 352 threads, optional limited first run, checkpoint per thread, independent pagination of comments/replies, second metadata sweep, schema introspection and ZIP in Downloads. Script provided as conversation attachment; SHA-256 2a541f3e9775fd9a975a50fef8d8e23c37c5d5d03deb309b59609e9383e32de7. Reviewed against GitHub GraphQL documentation; not executed or parsed with PowerShell in this environment. Owner must execute outside reserved 8C environment or obtain explicit central coordination exception. No credential sharing or raw content publication. Stage 2 NOT RUN. Full corpus reading, completeness reconciliation, engineering assessment and acceptance remain open.
