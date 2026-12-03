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