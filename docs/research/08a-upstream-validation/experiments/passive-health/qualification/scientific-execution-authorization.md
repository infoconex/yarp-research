# Activity 8A.1 — qualification acceptance and scientific execution authorization

Owner explicitly accepted the qualification review and authorized scientific execution on December 3, 2026 (Pacific time):

> I accept the Activity 8A.1 qualification review at commit 52741fcbef2acdd6201f325484417178e6487a9e and authorize scientific execution of the originally approved PH01–PH15 experiment package under unchanged acceptance criteria, resource limits and security restrictions. Preserve all prior evidence and maintain separate formal results acceptance.

Accepted qualification review: [qualification-review-20261204T021413793Z.md](qualification-review-20261204T021413793Z.md) at `52741fcbef2acdd6201f325484417178e6487a9e`. Qualified executable implementation: `0d9af6f9ccebe75b82c174b56e8148fcc4af6d07`. Only documentation has changed since that implementation revision. Original approved specification and accepted community amendment remain controlling. The qualification-only retry allowance is exhausted; this authorization is for the original bounded scientific execution, not an additional qualification retry or an expansion of the retry allowance.

## Execution gate

Execute the existing package entry point in execution mode (-Execute) on the approved environment with all established limits, pinned inputs, and offline runner. Retain the previously qualified graph and archive cache; repeat preparation, dependency graph comparison, actual runtime binding and upstream baseline controls before scientific cases. Stop on prerequisite mismatch or other controlling stop conditions. Run only the originally approved 90 applicable case/lane/repetition rows with seed 3083. Preserve all prior evidence, including failed qualification attempts and historical NOT RUN records. Export and review the new evidence even on failure. Do not automatically rerun a blocked or incomplete execution; obtain disposition. Do not modify production source, submit upstream changes, execute another activity, or accept scientific results on the owner's behalf.

Formal scientific results acceptance and closure remain separate owner decisions. Qualification does not establish scientific outcomes; the documented evidence and security limitations remain applicable.
