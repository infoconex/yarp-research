# Community Docker foundation — formal acceptance and sequential resumption

**ACCEPTED AND CLOSED (foundation only).** Owner decision 2026-12-03 Pacific time; validation evidence 2026-12-04 UTC. Both experimental packages remain OPEN, all YARP assertions NOT RUN. 8A.1 authorized to resume; 8A.2 authorized to resume only after 8A.1 releases the local lab resources. This is an explicit authorization, not a requirement for a new approval conversation when resource release is verified.

## Owner decision

> I formally accept the validated community Docker foundation, common community contract and both Activity 8A.1 and 8A.2 environment amendments at revision 93d06245b93ca56cc6db8d7001a519b7eb83c7db, including the documented resource profile, connected preparation policy, narrow BuildKit exception and remaining limitations. I explicitly authorize sequential resumption of both experiment packages, beginning with 8A.1 and followed by 8A.2 after resource release. Record the validation evidence, commit and verify formal acceptance, update coordination records and provide applicable revised standalone resumption prompts. Preserve experimental qualification and formal results acceptance gates. Do not execute YARP experiments in this coordination chat.

## Exact accepted baseline

- [Revision 93d06245b93ca56cc6db8d7001a519b7eb83c7db](https://github.com/infoconex/yarp-research/commit/93d06245b93ca56cc6db8d7001a519b7eb83c7db) — validated implementation and documentation, not the current mutable branch tip.
- [Common contract](https://github.com/infoconex/yarp-research/blob/93d06245b93ca56cc6db8d7001a519b7eb83c7db/docs/research/08a-upstream-validation/experiments/labs/amendments/community-contract.md), blob 3a5a4573faf00f13970cfd709ae79638958313d9.
- [8A.1 amendment](https://github.com/infoconex/yarp-research/blob/93d06245b93ca56cc6db8d7001a519b7eb83c7db/docs/research/08a-upstream-validation/experiments/labs/amendments/8a-1-community.md), blob f45efa643fff2b21718f1e9336df714757a71576.
- [8A.2 amendment](https://github.com/infoconex/yarp-research/blob/93d06245b93ca56cc6db8d7001a519b7eb83c7db/docs/research/08a-upstream-validation/experiments/labs/amendments/8a-2-community.md), blob 8195159d38f956c81ce96306206df8cbb8737435.
- Original accepted planning f10f04cc715b5a4b0db77db598da924c522473db; owner design direction f6e369e4267b9fcc521d1955bf522bb63cf14d10; prior foundation closure 09b1ffa0a622ae9c8f54a3e724685e0ec1537bbe and 8A.1 historical resumption 77bcbfc665435d1915413d95bbb0023ae2149837 preserved. 8A.2 previous proposed resource profile is now accepted as incorporated by the replacement amendment.

The exact contract and amendment proposal files at the accepted revision remain unchanged. Their pending language is historical; this record is controlling for acceptance and resumption. No change to the validated executable files.

## Accepted environment delta

- Native AMD64, Docker Linux containers, 2 CPUs/4 GiB/no extra swap/256 pids, >=25 GiB free physical backing and container storage, serial execution; portable host variation under documented conditions.
- Ordinary connected preparation with explicit trusted input sources and checksum verification; residual outbound destination risk accepted. No claim of destination allowlisting. Network none during experimental execution.
- Narrow BuildKit exception for generic OS image bootstrap/base pull only; SDK acquisition, dependency restore, product compilation and tests remain inside capped services. Existing phase and total time budgets unchanged; count cold bootstrap as specified.
- Automatic archive verification, cache reuse, isolated lane workspaces, durable evidence. Original four exact toolchains, source refs, case schedules, hypotheses, controls, repetitions, request limits, evidence caps and acceptance criteria unchanged.

## Qualification disposition

See [validation record](validation.md) and [sanitized evidence](evidence/20261204-community-smoke.md). Cold and warm infrastructure smoke passed, all five archive hashes and all four actual SDK/framework selections verified, two negative controls observed, evidence hashes independently verified, owner confirmed backing storage, cleanup and retained volumes. Exact host-side exit code for intentional failure not captured; failure manifest/log verified, separate missing-preparation exit code 1 observed. Owner accepted this limitation. Actual YARP restore/build/runner/control qualification remains outstanding. No cross-platform equivalence claim.

## Authorization and remaining gates

| Package | Authorization | Outstanding |
|---|---|---|
| 8A.1 | Resume now within accepted scope | Implement package-owned Compose harness, verify dependency restoration/build, exact product/runner, resources, phase budgets and control gates; then execute original PH01–PH15 only |
| 8A.2 | Explicitly authorized, sequentially after 8A.1 releases resources | Verify resource release (not successful scientific outcome); implement package-owned harness and qualify exact restoration/build, controls and runner; then original CR01–CR17 only |

The existing local project volumes yarp-community-cold_state and yarp-community-cold_evidence are retained. Treat evidence as immutable historical input; do not mount the historical state volume as a shared mutable experiment workspace. Reuse verified archive bytes through a narrowly scoped cache transfer/import or separately qualified read-only cache source, rehash against inputs.json; package workspaces/evidence remain independent. Community cold checkout requires no imported cache. Document actual reuse and preserve accounting; never delete historical evidence or use global prune. This is a coordination recommendation, not a change of scientific criteria.

Stop if prerequisites, dependency identity, control or resource enforcement fails; do not change caps, deadlines or toolchains without separate owner decision. Formal results acceptance, product fixes, production implementation, architecture adoption and upstream submissions remain separately gated. Coordination performed no YARP restore/build/test.
