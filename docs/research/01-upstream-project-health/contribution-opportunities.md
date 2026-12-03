# Preliminary contribution opportunities

**Pending evidence review.** No specific contribution has been approved or prioritized yet.

Candidate categories: regression tests and narrowly scoped fixes, networking and reliability improvements, documentation and examples, and diagnostics. Review existing issues, proposals and maintainer feedback first; do not duplicate work.

Assess community value, complexity, maintainer interest, likelihood of acceptance and maintenance burden. Prefer upstream contributions where practical. Detailed investigation belongs to Activity 1 only at preliminary level; Activity 3, implementation and submissions require separate approval.

Source: [upstream contribution guide](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/CONTRIBUTING.md).

## Initial candidates for later prioritization

- [#3083](https://github.com/dotnet/yarp/issues/3083): reported passive health reactivation scheduling defect, with reproduction provided by reporter. Potential focused correctness/regression-test candidate. Not independently reproduced or accepted by maintainers; avoid duplicate work.
- [#3057](https://github.com/dotnet/yarp/pull/3057): existing container logging PR awaiting response; investigate status rather than duplicate.
- [#3058](https://github.com/dotnet/yarp/pull/3058): existing Kubernetes certificate parsing PR; follow existing proposal rather than start another implementation.

These are evidence leads, not approved engineering work. Detailed technical validation and prioritization remain pending.

## Increment 3 — evidence leads

| Candidate | Value | Acceptance evidence / gate |
| --- | --- | --- |
| [3083](https://github.com/dotnet/yarp/issues/3083) passive health | Focused correctness and regression test | Reproduction supplied by reporter; verify, check maintainer interest and existing work |
| [1750](https://github.com/dotnet/yarp/issues/1750) cluster reassignment telemetry | Diagnostic accuracy | Historical member triage acknowledges issue; check current source and test coverage |
| [2721](https://github.com/dotnet/yarp/issues/2721) stream replay behavior | Reliability / clear diagnostics | Substantive maintainer discussion; complexity and safety higher; do not implement indiscriminate retry |
| [1096](https://github.com/dotnet/yarp/issues/1096) performance diagnostics FAQ | Reusable troubleshooting guidance | Open documentation issue; review current docs before proposing work |

These are preliminary leads, not a final ranked list or implementation approval. Existing #3073, #3057 and #3058 PRs should not be duplicated.
