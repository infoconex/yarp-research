# Methodology and inventory fields

Scope: registered Activity 4A prompt; 2026-12-04 UTC API-visible corpus. Primary source GitHub GraphQL, read-only owner export via versioned PowerShell scripts. First all categories and discussions ordered by CREATED_AT ASC; paginate with pageInfo/endCursor, unique numbers/node IDs, compare totalCount; then retrieve each body and top-level comment page and all nested reply pages, reconcile per-parent counts and answer IDs, final metadata sweep plus independent category/state/answer filters. Correct defective UTF-8 records by replacing with direct verified re-collection. No credentials or raw third-party text committed. See coverage and collection validation for dates, exact checks and limits. Cached web probes were preliminary only.

Core repository CSV: number = canonical repo-local discussion number; url = canonical URL; category = GraphQL category display name; created_date_utc = first ten characters of UTC createdAt; state = closed flag; answer_status = isAnswered flag; top_level_comments and nested_replies = reconciled returned counts; retrieval_status complete_reconciled = content structurally collected and counts/identity verified, NOT semantic review completed. Full private derived CSV additionally includes node/category IDs, exact title, creation/update/close timestamps, locked and answer status, answer selection timestamp, answer URL, author association, upvotes, reactions, collection timestamp, title_screen_tags. Null optional metadata blank, zero genuinely observed. No claim of deleted/private coverage.

Initial automated thematic screening across all 352 titles used case-insensitive overlapping word-boundary patterns. Tags are discovery heuristics, not semantic or feature-demand counts. Patterns (Python regex, case insensitive):
- routing: `\b(route|routes|routing|rerout\w*|redirect\w*|path|paths|hostnames?|subdomains?|match\w*|reassign\w*)\b`
- configuration: `\b(config\w*|metadata|dynamic\w*|reload\w*|schema|environment variables|appsettings)\b`
- auth_security: `\b(auth\w*|claims?|jwt|sso|ntlm|kerberos|credentials?|certificat\w*|tls|ssl|waf|firewall|whitelist\w*|cve|security)\b`
- extension: `\b(plugins?|plug-ins?|extensions?|transform\w*|middleware|handlers?|custom\w*|aggregation|dispatcher|sagas)\b`
- protocol_streaming: `\b(soap|wcf|grpc|http/2|http/3|quic|websockets?|signalr|stream\w*|payloads?|body|bodies|upload\w*|download\w*|sse|udp|tcp|rtsp)\b`
- health_reliability: `\b(health\w*|load balanc\w*|failover|affinity|drain\w*|retry|retries|resilien\w*|timeouts?|cancel\w*|scale.in|unhealthy)\b`
- ops_deployment: `\b(k8s|kubernetes|docker|containers?|ingress|service discovery|consul|iis|azure|deploy\w*|hosting|service fabric|orchestrat\w*)\b`
- observability_performance: `\b(metrics?|telemetry|logging|logs?|tracing|prometheus|grafana|dashboard|performance|latency|memory|slow|starvation|monitor\w*|diagnostic\w*|audit\w*)\b`
- admission_caching: `\b(rate.limit\w*|concurrency|caching|cache\w*|monetisation|throttl\w*|limiter)\b`
- ecosystem_release: `\b(release\w*|version\w*|preview\w*|nuget|packag\w*|admin|emulator|documentation|docs|gateway|yarpad)\b`

For engineering claims distinguish report, proposal, member response, source-verified behavior and accepted experiment. Compare pinned 2.3.0 source/test assertions (not execution) and prior accepted research. Preserve precise source/answer links where checked. Content-level screening in progress; no claim all 352 full threads substantively assessed. Need semantic review of remaining threads, particularly ambiguous/unmatched titles and all response chains, before final assessment. No implementation or experiments.

## Narrative review register

data/semantic-review.csv is a deliberately bounded, per-thread register: number, canonical URL, nonexclusive semantic topics, disposition, concise paraphrase, key comment permalink (blank if none selected), linked work, review_status. narrative_reviewed means discussion narrative and relevant response-chain prose inspected; does not assert every embedded code snippet, screenshot or linked resource verified. Complete category/state groups plus selected extension threads, 42 unique records. Other 310 remain without this level of recorded review. Source verification separately recorded in claims/themes; status and confidence distinguish historical member guidance, proposal, author report, self-resolution, inspected implementation and current issue/PR metadata. No content classification of the remaining threads inferred from titles alone.
