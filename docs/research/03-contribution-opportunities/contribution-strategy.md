# Recommended upstream contribution strategy

## Policy
[CONTRIBUTING.md](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/CONTRIBUTING.md) asks for issue-first discussion, small uncontroversial bug PRs, design alignment for substantive features, passing build/tests, coding conventions, review iteration, and .NET Foundation CLA. It emphasizes extensibility rather than incorporating every module into core. Security bugs should be reported privately via Microsoft Security Response Center, not public discussion. The [security policy](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/SECURITY.md) and [roadmap](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/docs/roadmap.md) are relevant; no contact made. Verify current CLA procedure and legal/IP authority when submission is separately approved.

## Staged approach
1. Validate #3083 and #1750 separately using deterministic existing test infrastructure. For #1750 separate new passive-health hypothesis from original accounting issue. Seek maintainer design input only after owner authorizes communication.
2. Propose small diagnostics improvements (#1683/#1096/#1598), avoiding broad automatic retry; check actual docs ownership and latest source. Consider #2855 privacy design and #2255 narrow health instrumentation; agree semantic changes first.
3. Prefer custom response transform/sample for #2986/#1548/#1109 unless maintainers agree built-in config. Coordinate Activity 4. Support existing PRs rather than recreate (#3073, #3040, #3058, #3057); no claims on behalf of contributors.
4. For admission, body routing, warmup, distributed health and management, supported extensions or external dependencies are default evaluation paths. Do not fork unless a validated critical gap and release/maintenance strategy justify it.

## Release contingency
2.3.0 public GA vs unreleased main 3.0 development. A merged fix may not ship for extended period. Evaluate release/backport status, serviced runtime, package pinning and rollback. Only consider temporarily maintained internal build with security servicing and eventual exit plan if separately justified; no fork created.

## Multidisciplinary review
- Architecture/.NET: avoid replacing custom request content or breaking snapshot semantics; maintain public contracts.
- Reliability/SRE: correct health deadlines and effective cluster ownership; distinguish panic mode, queued requests and recovery/drain.
- Networking/performance: distinguish protocol races and application failure; avoid full buffering by default; benchmark only under reproducible equal topology.
- Security: redaction, cookie scope, redirect authority, TLS correctness and endpoint auth; private security channel.
- Operations: actionable low-cardinality signals, clear version/runbook guidance, supported runtime and release rollback.
- OSS maintenance: code owner concentration and delayed release favor narrow PRs with regression tests; respect existing authors, prioritize explicit interest. This is an analytical review from multiple perspectives, not independent human peer review.

## Later activities
Activity 2 in-progress architecture findings at [a990b7b](https://github.com/infoconex/yarp-research/commit/a990b7b1430bed1d94256f19433f2d46fe2948d2) support forwarding and state separation; do not treat provisional research as owner-accepted. Activity 4 ecosystem work not present at that observed revision; reconcile later before extension design. Activities 5–7 should consider desired/applied revision, health telemetry, local admission and failure isolation; no start authorized. Activity 8 or separately approved experiments must validate real behavior and production implications.

## Final parallel reconciliation

Read both activities at exact research revision [443254c](https://github.com/infoconex/yarp-research/commit/443254cf0b0d1c78656f5ae447f1205c2df6d50a). [Activity 2 final assessment](https://github.com/infoconex/yarp-research/blob/443254cf0b0d1c78656f5ae447f1205c2df6d50a/docs/research/02-source-code-architecture/README.md) is ready for its own owner gate; [runtime state](https://github.com/infoconex/yarp-research/blob/443254cf0b0d1c78656f5ae447f1205c2df6d50a/docs/research/02-source-code-architecture/runtime-state-and-isolation.md) corroborates local counters, health state and route/feature mismatch. Activity 3 further traced RoundRobin counter identity and session affinity inputs; coordinate those hypotheses without editing Activity 2 files. Stable size-only reload issue #3026 is closed and main contains equality/hash fix; monitor release rather than duplicate. Reflection validator compatibility remains a later investigation rather than a verified defect.

[Activity 4 initial management landscape](https://github.com/infoconex/yarp-research/blob/443254cf0b0d1c78656f5ae447f1205c2df6d50a/docs/research/04-ecosystem-research/management-interface-landscape.md) and [inventory](https://github.com/infoconex/yarp-research/blob/443254cf0b0d1c78656f5ae447f1205c2df6d50a/docs/research/04-ecosystem-research/data/ecosystem-inventory.csv) report four existing management options (YA-RP-UI, Aneiang.Yarp, ReverseProxy.Store, SharpyProxy), plus Aspire and service-discovery integration. Activity 4 reports Aneiang Redis limiter awaits shared storage and fails open for failures, keyed by route/client IP; not an allocated local admission budget. These are preliminary findings inherited from Activity 4, not independently verified by Activity 3. Reuse evaluation is required before proposing management, discovery, admission or metrics extensions; no adoption decision or assumption of completeness. No response rewrite ecosystem conclusion yet.