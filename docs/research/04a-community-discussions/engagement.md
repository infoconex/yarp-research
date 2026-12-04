# Community engagement

All numbers refer to the 352-discussion API-visible corpus collected on 2026-12-04. 337 answered (95.7%); 335 open, 17 closed. 530 top-level comments + 780 nested replies = 1310 response messages, including author follow-ups. 337 discussions (95.7%) have at least one known non-author non-bot response; 316 (89.8%) have at least one such response with MEMBER association. Exclude null responder logins and [bot] suffix; if original author null, any known responder qualifies. MEMBER is not verified historical maintainer authority. Distinct known commenter logins 251. Two null response author records. 413 upvotes, not distinct users. Most observed response messages by public handle, including own follow-ups: Tratcher 426; MihaZupan 136; samsp-msft 77. Do not combine with accepted issue/PR cohorts.

Median creation-to-first eligible non-author response 4.52 h (n=337); median creation-to-first MEMBER response 5.16 h (n=316); median creation-to-marked-answer selection ~6.04 days (n=337). Censored/unanswered threads excluded; these are not SLA estimates, substantive-response or resolution rates. Marked answers can be triage or lack actionable evidence. E.g. #1757 marked answered without actionable resolution. #2942 author-only follow-up; #2559 response without answer. 15 unanswered, including announcements and wrong-post closure.

| Creation year | Discussions | Non-author response | MEMBER response |
|---|---:|---:|---:|
| 2020 | 42 | 42 | 41 |
| 2021 | 87 | 86 | 81 |
| 2022 | 81 | 79 | 75 |
| 2023 | 65 | 65 | 62 |
| 2024 | 41 | 36 | 30 |
| 2025 | 33 | 27 | 26 |
| 2026 | 3 | 2 | 1 |
| Total | 352 | 337 | 316 |

2020 starts May 21 and 2026 ends December 4; other years complete relative to returned corpus. Decline in volume and recent response fraction warrants comparison against issue/PR activity and venue changes, not a causal conclusion of declining adoption or maintainer commitment. Sample of 3 in 2026 cannot establish a representative response time. Historical concentration in a few responders is a sustainability consideration, not proof of future support capacity. Current source CODEOWNERS evidence in claims.md; do not infer all MEMBER responses were maintainer decisions.

Unanswered IDs: 2539,2554,2559,2578,2597,2674,2740,2752,2784,2808,2884,2942,3034,3046,3082. All present; answer status is independent of closed state. Substantive-response coding below; historical maintainer authority is not reconstructible from association alone.

## Unmarked-answer disposition

All 15 unmarked-answer discussions reviewed narratively; nine closed and six open. Eight had no comment or reply at all. Age since creation measured to 2026-12-04 UTC (calendar days, not unanswered-duration SLA): range 10–885 days; open range 10–728 days. #2752 wrong post; #2559 self-answer with acknowledgement; #2808 author explicitly says unrelated to YARP; #2597 self-reported workaround; #3034 community announcement; #3082 open release question with member reply; #3046 plausible unconfirmed community diagnosis. The label is not equivalent to unresolved actionable defect, abandonment or lack of substantive help. See per-thread register. Historical maintainer authority remains unestablished for all participants.

## Response distribution and answer cross-check

Recomputed directly from corrected corpus; times are elapsed hours from thread creation to earliest qualifying response, excluding author and known bot suffix, null responders excluded. Quantiles use linear interpolation; no censoring correction. MEMBER or CONTRIBUTOR association is broader than MEMBER, not maintainer identity.

| Cohort | Threads | Q1 h | Median h | Q3 h | Within 24 h |
|---|---:|---:|---:|---:|---:|
| Known non-author response | 337 | 0.855 | 4.516 | 24.781 | 251/337 |
| Non-author MEMBER response | 316 | 0.967 | 5.156 | 28.167 | 230/316 |
| Non-author MEMBER or CONTRIBUTOR | 334 | 0.867 | 4.461 | 24.529 | 250/334 |

330 unique known authors/commenters combined; 251 known commenters. 1,310 response messages carry associations MEMBER 634, NONE 561, CONTRIBUTOR 115; two records have null responder login. Top three responder handles contributed 639/1,310 (48.8%) messages including own follow-ups. This is concentration of messages, not workload or contributor health.

| | Known non-author response | No known non-author response | Total |
|---|---:|---:|---:|
| Marked answered | 332 | 5 | 337 |
| Unmarked | 5 | 10 | 15 |
| Total | 337 | 15 | 352 |

337 marked-answer messages: MEMBER 278, CONTRIBUTOR 33, NONE 26; 27 by original authors. Five marked answered have no known non-author response (#1486, #1572, #1823, #2510, #2783). Median answer selection 6.037 days. Open unmarked-answer thread ages 728, 637, 528, 189, 130 and 10 days at 2026-12-04 UTC (#2674/#2784/#2884/#3034/#3046/#3082); not necessarily unresolved defects. Verified historical-maintainer response time is not established by these proxies. No claim of response quality or SLA.

![Annual creation volume](assets/engagement.svg)

## Substantive-response coding

A single-analyst judgment pass across the 337 threads with known non-author responses identifies the first response providing an on-topic answer, specific diagnostic action/technical guidance, concrete relevant tracking/reference or project direction. Mere acknowledgements, generic requests for clarification/reproduction and unelaborated yes/no where scope/security is ambiguous are excluded. Technical correctness and resolution are not implied; a reported hypothesis or tracking link can qualify. Of 352 threads, 330 (93.75%) have a qualifying response under this coding; 22 do not (15 without known non-author response, seven with only nonqualifying eligible responses). Among the 330, first substantive response Q1 1.012 h, median 4.691 h, Q3 26.692 h; 243/330 within 24 hours. First qualifying response associations: MEMBER 288, CONTRIBUTOR 38, NONE 4. No reconstructed historical maintainer status or SLA.

Reproducibility: use corrected corpus, same non-author/non-bot/null exclusion above, sort by creation timestamp then canonical comment URL, first eligible response except these explicitly coded exclusions/delays. Exclude #180, #259, #2402, #2454, #2559, #2672, #3082. Use these later qualifying comment IDs instead of first eligible: 1183:1199219, 1421:1729431, 1627:2501708, 1788:3058598, 1834:3424745, 1907:4028705, 1959:4412634, 1964:4413565, 2067:6013297, 2193:6469515, 2213:6855921, 2310:7527203, 2363:7975672, 2396:11471323, 2461:9009748, 2610:10698087, 2945:14476059, 2957:14686743. IDs are GitHub discussioncomment URL suffixes; timestamps from original response metadata. Quantiles linearly interpolated; censored threads excluded from elapsed-time summaries. Coding is not independently adjudicated and alternative definitions of substance would change the estimate. This is a descriptive indicator, not proof of technical resolution or a formal support obligation.
