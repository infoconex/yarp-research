# Retrieval and coverage reconciliation

Observation 2026-12-04 UTC. Connector capabilities inspected: no Discussions/GraphQL operation. Connector fetch of https://github.com/dotnet/yarp/discussions and https://api.github.com/repos/dotnet/yarp/discussions returned endpoint-not-allowed (400 wrapper); this is not evidence upstream content is private or deleted. Direct public HTTPS from isolated working container failed DNS resolution; no credentials accessed, no local workstation use. Public web reader accessible but cached, sometimes fails dynamic controls and pagination. Actual public listing observations:

| URL suffix under https://github.com/dotnet/yarp/discussions | Filter/page | Result |
|---|---|---|
| / | Open, latest activity | success today; 25 visible rows; pagination omitted |
| ?page=2 | global page 2 | inaccessible |
| ?discussions_q=is%3Aclosed | global closed | inaccessible |
| /categories/general | Open p1 | old cache 1.3 years; re-read today different view, 25 rows in old view, visible links p2/p3 there |
| /categories/general?page=2 | Open p2 | success today; historical rows; no reliable terminal control |
| /categories/general?page=3 | Open p3 | success today; 12 visible rows dated 2020; no terminal proof |
| /categories/general?discussions_q=category%3AGeneral+is%3Aclosed | Closed | success today; four visible rows, all canonical threads captured |
| /categories/general?discussions_q= | All | success today; extracted view not fully inventoried |
| /categories/ideas | Open | success today; 17 visible rows, not fully inventoried |
| /categories/polls | Open | success today; no matching discussions in this view only |
| /categories/q-a | Open p1 | cache changed from six months to today; current view not fully inventoried |
| /categories/q-a?page=2 | Open p2 | success today; not fully inventoried |
| /categories/q-a?page=3 | Open p3 | success today; not fully inventoried; later pages not attempted |
| /categories/q-a?discussions_q=category%3AQ%26A+is%3Aclosed | Closed | success today; partial inventory, not terminal verified |
| /categories/show-and-tell | Open | cache changed from ten months to today; four rows in latest view; two canonical threads captured |
| /categories/ideas?discussions_q=category%3AIdeas+is%3Aclosed | Closed | inaccessible |
| /categories/polls?discussions_q=category%3APolls+is%3Aclosed | Closed | inaccessible |
| /categories/show-and-tell?discussions_q=category%3AShow-and-tell+is%3Aclosed | Closed | inaccessible |

13 distinct listing routes returned content; 5 failed. Not all returned rows persisted; not an enumeration of the full accessible corpus. No complete listing page ID export, stable sort, provider totals, category IDs, lock/answer filter sweep, or cursor exhaustion. Some old thread caches refreshed to today; this demonstrates different retrieval vintages, not measured upstream mutation. Explicitly unknown how many records are missed, duplicated across listings or inaccessible. Deduplication by canonical number on saved subset: 14 rows, 14 unique, zero duplicates in inventory; no corpus-wide duplicate check. Counts by category: Counts derived from inventory, not listing sizes.

| Category | Open | Closed | Total |
|---|---:|---:|---:|
| General | 2 | 4 | 6 |
| Ideas | 1 | 0 | 1 |
| Polls | 0 | 0 | 0 |
| Q&A | 4 | 1 | 5 |
| Show and tell | 2 | 0 | 2 |
| Total | 9 | 5 | 14 |

UI labels: 9 answered, 5 unanswered. Visible body and comment/reply counts reconciled for 14; independently certified complete threads 0. No thread known inaccessible among these fourteen; number inaccessible in full corpus unknown. Exact partial/unreviewed corpus count unknown. No population coverage percentage. Further cached public page work is possible; checkpoint chosen because a comprehensive contemporaneous corpus cannot be established via current access and manual link extraction remains incomplete. Continue from listing routes above, not from an assumption of completeness.

Potential additional leads from listings only, not assessed: WAF, built-in service discovery, configuration schema, Windows containers, rate limit configuration, WebSocket capture, claims routing, Redis caching, Prometheus/Grafana dashboard, health-based blocking, Kubernetes ingress. These are topic leads not verified feature requests or defects.
