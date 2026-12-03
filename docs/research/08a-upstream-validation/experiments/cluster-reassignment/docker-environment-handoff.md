# Activity 8A.2 — Docker environment handoff

**Status: PAUSED — OPEN. Environment amendment pending; no execution or environment-specific infrastructure development.** Owner directive received 2026-12-03. This is a requirements handoff to central coordination, not an environment amendment, approval, infrastructure design or test result.

## Controlling decision

Owner approved Docker-based local labs as the project experimental standard. Central coordination owns shared infrastructure, repository layout, execution standards, security, resource management and evidence collection. Stop further experimental execution and environment-specific test infrastructure development. Retain existing execution authorization subject to acceptance of the experiment-specific Docker environment amendment. Do not formally close Activity 8A.2. Owner will resume the activity after acceptance of shared foundation and applicable amendment.

## Preserved state

- Prior [blocked preflight commit](https://github.com/infoconex/yarp-research/commit/0331e907f399dd53f48cd84fe1a355d4575be01f) is the historical baseline. [Report](report.md), [manifest](manifest.json), [case/lane dispositions](results.csv), and [environment observations](raw/preflight/environment.txt) are preserved byte-for-byte. Their BLOCKED status describes the prior environment, not a Docker trial.
- 17 cases; 44 applicable case/lane combinations; zero assertions evaluated, repetitions executed or synthetic requests. All case/lane rows NOT RUN. No harness, build, restore, test execution or experimentally confirmed/refuted defect.
- Prior blockers: Debian 13.3 container rather than the then-approved dedicated Ubuntu 24.04.3 VM, 4 GiB rather than 8 GiB, missing exact SDKs/runtimes, inability to verify VM/toolchain/artifact identity. Docker standard approval alone does not resolve these or establish readiness. Availability of owner-controlled Docker, exact historical SDKs, runtime binaries, compatible feeds and host capacity remains unverified.
- Accepted [specification](https://github.com/infoconex/yarp-research/blob/f10f04cc715b5a4b0db77db598da924c522473db/docs/research/08a-upstream-validation/8a-2-cluster-reassignment.md) and [common protocol](https://github.com/infoconex/yarp-research/blob/f10f04cc715b5a4b0db77db598da924c522473db/docs/research/08a-upstream-validation/baseline-and-method.md) remain unchanged. Upstream stable 4154b6d1eaa0712597e3482f817b400b55268cae (released 2.3.0); main 6ec4b30efe64088fc6861da0f27e5e69addc8221 (development source). Issue #1750 and draft #3040 were open at prior preflight; refresh before execution, not treated as new verification here.

## Requirements for the shared foundation

These are capabilities and constraints derived from the accepted plan; central coordination selects implementation. No Dockerfile, Compose file, image build, runner, or test harness is created here.

| Requirement | Activity-specific need / acceptance implication |
|---|---|
| Platform and provenance | Linux x86-64 execution; prior Ubuntu 24.04.3 VM selection is subject to the amendment, not silently replaced. Record container image digest, base distribution, host kernel/architecture, engine/runtime version and resource allocations. A container shares host kernel; document any relevant differences from original VM. No silent architecture emulation or OS/toolchain substitution. |
| Four independent lanes | Exact toolchains below, isolated dependency and runtime resolution; no implicit SDK/runtime roll-forward or replacement with available later releases. |
| Source builds and test runners | Clean detached stable/main source snapshots, only test-harness additions; stable VSTest, main Microsoft.Testing.Platform via pinned repository scripts. Capture clean-tree evidence and test-only diff. Support historical Arcade/Helix restore dependencies. Stable functional lane uses released NuGet 2.3.0 net8 assembly on approved net10 host; main functional uses unchanged main source-built assembly. Verify selected product DLL identity, hash, resolved graph, SDK/runtime binaries. |
| Isolation and repeatability | Dedicated process per lane/scenario, fresh DI/state and DataProtection key ring, deterministic seed 1750, fixed candidate ordering, virtual-clock callback delivery and gated asynchronous forwarding. No shared mutable clocks, counters, key rings or policy state between runs or other packages. Three independent repetitions per deterministic case. |
| Networking | Loopback HTTP/1.1, synthetic backend IDs, scripted HttpMessageHandlers, real Kestrel for auth and transport controls. Support ephemeral local listeners, actual invoker/response transforms, request cancellation/disconnect and transport errors without external endpoints. No public ports or dependency on DNS for synthetic addresses. Trusted feeds during restore only; enforce isolation from external runtime traffic afterward. |
| Identity and instrumentation | Enable EventListener/ActivityListener before host start, structured logs and exact state tokens, counters before/during/after gates, policy arguments, available lists after convergence, endpoint and auth decisions, cookie metadata with hashed values, response/error features, cancellation and config reload/recreation identities. Preserve monotonic event ordering and virtual ticks separately from UTC. |
| Resources and timing | 4 vCPU, 8 GiB RAM, 25 GiB free per package; no oversubscription that invalidates isolation or timing. 120 min total (40 restore/build, 40 unit, 40 functional); <=2,000 synthetic requests/lane, max 4 in-flight, 5s gate and 30s case cap; <=250 MiB compressed evidence. Core accounting max 2 in-flight. Retain approved stop conditions and retry limit. Independent isolated package allocations or serial scheduling. |
| Evidence export | Durable per-lane/case/run evidence outside disposable processes; approved manifest, config/harness hashes, raw stdout/stderr, JSONL, traces, counters, runner output, result CSV, SVGs and SHA256SUMS. Retain evidence on failure or timeout. Redact credentials and synthetic cookie values; no committed key rings, large binaries or secret material. No fabricated measurements. |
| Security | Unprivileged test processes, no real credentials or production access, test-only routing and identities, controlled target allowlist and no externally reachable reassignment control. Shared foundation defines concrete security controls. |

### Unchanged lane matrix

| Lane | Product | SDK | Target / framework runtime versions |
|---|---|---|---|
| S-unit | Stable pinned source | 10.0.100-preview.3.25125.5 | net8.0 / Microsoft.NETCore.App and Microsoft.AspNetCore.App 8.0.11 |
| M-unit | Main pinned source | 12.0.100-alpha.1.26555.106 | net10.0 / both frameworks 10.0.15 |
| S-functional | Released Yarp.ReverseProxy 2.3.0 | 10.0.100 GA | net10.0 / both frameworks 10.0.15 |
| M-functional | Unchanged main source-built product | 12.0.100-alpha.1.26555.106 | net10.0 / both frameworks 10.0.15 |

Stable Arcade/Helix 10.0.0-beta.25125.2; main Arcade/Helix 12.0.0-beta.26569.6. Availability not verified. If an exact requirement cannot be met, preserve blocked lane status and seek separate owner approval before any material substitution. No SDK, resource or acceptance-criteria change is proposed.

## Outstanding validation

All approved CR01–17 remain pending: original/effective route identity, gated counters and invoker, passive outcome/eligibility, native RoundRobin identity and destination-count policies, affinity policy/transform and cookie controls, real endpoint auth and explicit target authorization guard, cleanup on normal/throw/cancel/timeout paths, in-flight reload and removal/recreation, default versus custom pipeline. Retain baseline N, cluster-only C and route-plus-cluster R controls and separate assertions. No accounting mismatch alone proves health, policy, affinity or authorization effects. Existing schematics remain planning illustrations.

## Resume gate (all required)

1. Central shared Docker foundation accepted by owner.
2. Activity 8A.2-specific environment amendment accepted, explicitly reconciling isolation/platform and evidence changes with unchanged approved cases, upstream versions, SDKs, resources and acceptance criteria.
3. Owner resumes this activity; retained authorization becomes actionable under the accepted amendment.
4. Verify current repo tree, accepted document identity, exact environment, toolchain/artifact/feeds and upstream overlap. Complete previously deferred predecessor and source/test review; stop on any shared failure. Execute named controls before perturbations and preserve all evidence as specified.
5. Seek formal experimental acceptance only after bounded results are committed and verified. No fixes, upstream contact, production commitments or subsequent activities authorized.

Handoff only. No shared infrastructure or environment-specific test code, Docker inspection/build/run, or experiment execution performed under this directive. The central coordinator owns shared status updates. This file records requirements, not independent evidence of Docker readiness.
