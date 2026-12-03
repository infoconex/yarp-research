# Existing PR and maintainer assessment

All 10 currently open PRs retrieved with metadata and normalized comment/review timelines. Changed-file lists examined for all nine non-dependency PRs; selected #3040 patch inspected. Not a line-by-line code review or CI certification. PR head SHAs are in [inventory](data/open-pull-requests.csv).

| PR | State and evidence | Suggested collaboration |
|---|---|---|
| [#3084](https://github.com/dotnet/yarp/pull/3084) Arcade updates | Open, automation, no comments observed. | No action; dependency maintenance monitoring, not proof of security patch. |
| [#3073](https://github.com/dotnet/yarp/pull/3073) preserve upgrade method | Open, code owner authored, human inline review; 3 files including functional/unit tests. Security-sensitive method semantics. | Highest existing-PR relevance; review protocol matrix after permission, do not duplicate #3060. |
| [#3058](https://github.com/dotnet/yarp/pull/3058) cert chain parser | Open, first of proposed six staged PRs; 7 files incl parser tests. Author reports macOS CI difficulty, later restricts PEM. | Support narrow parser interoperability and negative cases if asked; no competing certificate selector. |
| [#3057](https://github.com/dotnet/yarp/pull/3057) application logging | Open, 15 files in app/tests, author reports 61 tests and workflow approval problem; no visible maintainer feedback. | Assess redaction of paths/errors and configuration dump; help CI only with approval. Do not claim author tests independently passed. |
| [#3041](https://github.com/dotnet/yarp/pull/3041) transform allocation | Draft, 13 files; author reports 72 bytes/eligible request, exact-type fast path. No comments observed. | Review derived/custom/ordering equivalence; do not repeat benchmarks without permission. |
| [#3040](https://github.com/dotnet/yarp/pull/3040) passive health allocation | Draft, 14 files; author asks for semantic review and reports 112 B/request reduction. Patch extracts RecordOutcome but still reads route.Cluster. | Coordinate #1750 state correctness with this draft; preserve custom pipeline contract; performance claims not independently measured. |
| [#3022](https://github.com/dotnet/yarp/pull/3022) app routing | Open, 46 files; bot review points to routing/error re-execution risks, no human approval established. | Review feature overlap for management/operational research; avoid large duplicate app extension. |
| [#2995](https://github.com/dotnet/yarp/pull/2995) query template | Open since Feb 9, CLA bot only visible; 7 files, changes QueryParameter semantics. | Clarify opt-in vs existing literal semantics; defer pending design/CLA/review. |
| [#2870](https://github.com/dotnet/yarp/pull/2870) devcontainer | Open since Jun 2025; contributor CLA reply; 5 files, .NET 8 setup. | Refresh for current target only if upstream interested; no unrequested toolchain change. |
| [#2815](https://github.com/dotnet/yarp/pull/2815) wildcard cert lookup | Draft since Apr 2025; 7 files; human reviews raise null/no SNI and lookup details; author reports changes. | Coordinate certificate work with #3058; test exact/wildcard/no SNI and rotation concurrency; do not independently redesign. |

Stale/open does not prove abandonment or rejection. PR author claims, automated reviews and actual maintainer approval are different evidence classes. Full Azure internal pipelines and approval permissions unavailable. No comments, contacts or review submissions made.

## Recent merged changes and release implications
Refreshed recent closed PR list (20 sorted by updated_at, 18 merged; not exhaustive release history). Relevant:
- [#3076](https://github.com/dotnet/yarp/pull/3076) route timeout 504, merged Nov 23, commit 7a2fa8f77c0cc3766de7de38d88942130870479b; HttpForwarder and cancellation tests. Do not assume in 2.3.0.
- [#3062](https://github.com/dotnet/yarp/pull/3062) Kubernetes watch reconnect on HttpRequestException, merged Oct 29, commit 4a1dacbe5e03590f4e348a997cbdb48222edc03c; informer and two new restart tests.
- [#3063](https://github.com/dotnet/yarp/pull/3063) Autofac removal, merged Oct 26, commit 72f6bdf922fd67cb8da6103b14c6a7455266060f; not broad test framework cleanup.
- [#3056](https://github.com/dotnet/yarp/pull/3056) .NET 10 migration; [#3077](https://github.com/dotnet/yarp/pull/3077) embedded PDBs; [#3079](https://github.com/dotnet/yarp/pull/3079) QUERY route match; [#3075](https://github.com/dotnet/yarp/pull/3075) raw HTTP test CRLF fix; [#3066](https://github.com/dotnet/yarp/pull/3066) CodeQL certificate validation warning suppression, not established security fix. Dependency updates do not establish advisory remediation.

[Compare stable vs main](https://github.com/dotnet/yarp/compare/v2.3.0...6ec4b30efe64088fc6861da0f27e5e69addc8221): main 140 ahead / 2 behind, diverged. GitHub release list newest v2.3.0, Feb 27 2025. Merged changes are source changes, not stable availability. Review backport/release options only after owner approval.