# Findings, unresolved questions and handoffs

## Recommended direction

1. Activity 5: shortlist P01 YA-RP-UI, P10 YarpAdmin, P12 ByProxy and P03 ReverseProxy.Store preview; include P02 as a full-gateway comparison. Inspect authorization, config validation, audit, APIs, multi-instance state, revision activation and separation. Check whether a new UI would duplicate existing work.
2. Activity 6: verify body classification, streaming, admission and concurrency semantics against stable YARP and ASP.NET Core. Assess P02 plugin independently; request-time shared counters are not local quota assignments.
3. Activity 7: compare durable revision distribution, stale config, regional isolation, dependency failure, traffic steering and the Envoy/Kong patterns. No active-active design adopted.
4. Activity 8: if separately approved, establish reproducible tests for 100 MB+ streams, non-idempotent forwarding, cancellation, Redis/DB failures, cold start, rollout, management failure, quota partitions and recovery. Define acceptance criteria before running software.

## Unresolved

Search not exhaustive: first-page repo and reverse-dependency screens, non-English and private ecosystems can be missed. E0 leads and P16/P17 require verification; source snapshots not necessarily package builds. P05–P09 not assessed at same maintenance depth as independent projects. Package manifests checked selectively, no full dependency graph or security audit; several exact source/release associations and licenses unresolved. No independent human review or runtime test. No comparative production adoption established. No universal negative claim about missing solutions. Further shortlist assessment needed before adoption or design approval.

Final owner acceptance remains separate. Activities 2/3 are ongoing in parallel; consume later accepted findings before implementation decisions. No subsequent activity initiated.

Shortlist follow-up strengthened source evidence for P03 authorization, transactional rollback and shared host, P01 authentication test scenarios, P12 shared process and restart reversion, and P10 API exposure requiring host auth review. No final adoption ranking established.
