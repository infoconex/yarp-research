# 8A.2 — scientific implementation inventory

**Intermediate candidate; no scientific execution enabled.** Initial qualification at c7147e06830daec3da9ad6902eca0cc94a2466b7 remains an observed result for the earlier identity/control-only build. All 132 planned repetitions remain NOT RUN. Original spec and amendment unchanged.

| Case | Unit lane candidate | Functional lane candidate |
|---|---|---|
| CR01 | Gated native forwarder N A/N B/R/C, distinct invoker/options/transformer and endpoint, counters, event and activity | Not applicable |
| CR02 | Paired gates, direct B control, C perturbation, exact cleanup | Not applicable |
| CR03 | Empty B N/R/C, status/error, no send, counter/event/structured warning and activity | Pending default/custom real HTTP |
| CR04 | Real passive middleware, distinct spies, all three specified enable combinations; default host comparison pending | Not applicable |
| CR05 | Actual TransportFailureRate, actual async updater drained after each callback, strict available list, threshold and period permutations with recorded clock | Pending |
| CR06 | Native policy 500/client-cancel/success/uncanceled timeout classification; disabled effective B control | Pending |
| CR07 | Real RoundRobin and load balancing middleware, direct rotations, interleaved N A/R and N A/C, N B/C | Pending real HTTP |
| CR08 | Distinct policy spies and exact candidate/state identity, single candidate bypass | Not applicable |
| CR09 | Native LeastRequests and P2C with real held b1, two candidates | Not applicable |
| CR10–11 | Not applicable | Pending |
| CR12 | Real affinity middleware and native provider-created response transform, request/failure/response policy spies and canceled/disabled controls | Not applicable |
| CR13–14 | Not applicable | Pending |
| CR15 | Gated normal/returned/thrown/canceled/timeout paths and passive post-await spy; additional state/error observations pending | Pending |
| CR16–17 | Not applicable | Pending |

Source checked on both pinned baselines for ForwarderMiddleware, ProxyPipelineInitializerMiddleware, LoadBalancingMiddleware, PowerOfTwoChoicesLoadBalancingPolicy, and upstream existing ForwarderMiddleware and passive controls. Stable P2C explicitly redraws until the second index differs, as does main, so two candidates guarantee comparison of both. The source-derived C accounting/log mismatch and RR identity hypotheses remain untested. Unit fixture uses real initializer and terminal middleware, synthetic endpoint metadata and custom marker transformer, native balancing and passive middleware, deterministic signal gates and no-network invokers. Synthetic transform marker is actually invoked by the fake forwarder; real HTTP transform validation is separate. Reference tokens are lab-assigned, not object hash codes. Event/activity listeners are registered before fixture pipeline execution. Fresh provider per fixture; all direct controls first. Baseline control failure throws and must invalidate dependent rows. No attempt to infer authorization from synthetic endpoint metadata.

Known limitations and review work: candidate C# not compiled; inspect analyzers, actual event payloads/activity correlation, error feature type and logger field names on next local qualification. CR04 default pipeline and CR03 functional equivalence outstanding. CR15 real policy destination-fault classification belongs to CR06, not spy results. Fixture cleanup on exceptional gates, request cap accounting, telemetry coverage, full runner and stage-specific controls require further implementation/review. Do not run candidate cases with a custom filter outside approved package runner. No changes to scientific scope, thresholds, timing, toolchain or resource limits; no fixes or upstream action. Only test harness additions in owned directory. Package preparation will compile the candidate sources but scientific mode stays rejected; actual new build and controls need qualification before any scientific assertion.

## Additional unit candidate work

CR05–06 use a forwarding adapter that captures and awaits the actual internal SetPassiveAsync task; the native transport policy still makes the decision, the real updater and availability policy perform the state change, and the clock uses ordinary eligible callback delivery only. No stale callback seam is exercised. CR12 uses actual native transform provider and request middleware, while direct test invocation of the provider-created response transform isolates policy capture (not proof of real HTTP cookie behavior). Candidate methods now exist for all eleven applicable unit groups. Full unit implementation review and native compilation remain outstanding; CR04 default host and CR15 classification details still require cross-checks. All eleven functional case groups and the final scientific dispatcher/resource/evidence gates remain outstanding. No scientific test has run.

## Observed intermediate compilation qualification

[Unit candidate compilation review](qualification/unit-build-20261204T031213358Z-2535da77.md): all eleven unit groups compiled on both pinned baselines, four actual bindings and ten named controls passed, no dependency or product drift. Earlier statements that the unit candidate has not compiled are historical. Scientific candidate methods have not been invoked, and the runtime control/instrumentation reviews remain outstanding. Functional host is still identity-only. No new scientific evidence.

## Functional candidate — loopback foundation

Added public ASP.NET Core loopback host, trusted per-request plan registry, native default/custom pipelines, real forwarding through controlled handlers, request/counter/state instrumentation, synthetic authorization policy callbacks, native affinity config, real health updater decorator and deterministic drain, config revision barriers, read-only pinned counter inspection and scoped key cleanup. CR03 and CR07 functional candidate methods plus direct/route+cluster/empty default qualification controls. No CR case dispatch permitted. The remaining functional methods are added below; scientific runner pending. Code not compiled; DI descriptor and lifecycle assumptions require qualification. Synthetic transport ConnectTimeout is an explicitly scripted cancellation exception, not elapsed activity timeout measurement. Reflection reads only pinned internal counter values for functional lifecycle evidence; not production API guidance.

## All functional case method candidates

CR05–06 native health output and asynchronous availability evidence, real handler failure, synthetic ConnectTimeout and actual client disconnect; CR10–11 Cookie/HashCookie, enable combinations, manual cookie replay with value digests, natural path observation, invalid/retired destination and failure policies; CR13–14 real endpoint authentication and policy decisions with optional test-only target guard; CR15 actual forwarding plus explicit thrown-boundary test seam; CR16 exact old/new state/model/invoker identities and held reload/remove-recreate; CR17 default vs explicit middleware pipeline and passive callback observations. All eleven functional case methods are now present. No scientific dispatcher enabled. Candidate is not compiled or runtime-tested; functional source and baseline control qualification must pass, then full scientific runner and per-case trace review before enabling execution. The read-only counter accessor is test instrumentation tied to pinned versions. Scripted transport timeout classifies a native forwarder response to a ConnectTimeout-shaped cancellation; does not measure actual activity-timeout duration. No production security finding. Fresh hosts per permutation, no external network, no raw cookie values persisted. Potential issues: DI descriptor forms, Kestrel cancellation races, cookie parser compatibility and 30-second aggregate case budget; retain failures without tuning approved criteria. No automatic retry. All scientific assertions remain NOT RUN.

## Observed functional compilation, blocked qualification

[Functional qualification evidence](qualification/functional-blocked-20261204T034003889Z-dd84ca5b.md): four builds completed, including all functional candidates; identity records verified. Exact M-unit archive/provenance mismatch stopped offline runner before any baseline control. One bounded retry prepared to reacquire original record, preserving the existing graph guard. Earlier uncompiled statements are historical. No scientific case executed.

## Functional baseline retry and scenario-control package

[Retry review](qualification/functional-retry-20261204T034817510Z-0418c770.md) records successful exact provenance recovery and all 56 real HTTP baseline assertions. The earlier blocked evidence remains unchanged. This revision adds explicit baseline-only dispatch for all 44 case/lane combinations (one control execution each, not scientific repetitions), request caps/accounting, fixed expected baseline request counts, trace completeness checks and completion gates. Cluster-only C is excluded by schedule and guarded at request entry; scientific dispatch remains disabled. N/R permutations are control inputs, including authorization/lifecycle characterizations needed as baseline. Qualification request counts include prior loopback controls. Runtime verification of these new control schedules is required; failures invalidate dependent scenarios. No claim of full scientific readiness, and no changes to approved original scientific criteria or dependency lock. Functional activity correlation and finer-grained instrumentation still need review. The baseline-only qualification is an engineering sequencing choice under existing authority. No new scientific or product scope.

## Scenario-control qualification and execution candidate

[Independent review](qualification/scenario-controls-20261204T035946802Z-611f8170.md): 44/44 baseline runs, 5376/5376 assertions, no cluster-only requests, unchanged exact dependency/product identities. Scientific dispatcher adds explicit opt-in, repeats all controls first, adds three parameterless CR04 health flag controls, charges qualification against both phase limits, records raw per-repetition traces and native reports, exact schedules and all dispositions. Not yet runtime-tested in execute mode. No changes to approved scientific hypotheses or lane mapping. Stop affected stage when evidence incomplete or controls invalid; independent stages may proceed subject to shared prerequisites. Reserve 32 additional unit request equivalents for existing upstream controls. No automatic retry, no rebaseline, no upstream action. Remaining instrumentation limitations in review must be honored in conclusions.

## First scientific execution

[Review](execution/20261204T041050244Z-7d49ae33/review.md) records 52 completed traces; native MTP failure exit2 was incorrectly treated as infrastructure mismatch by the Python wrapper, stopping stages1–4. Independent review reconciles exactly four rows, retains 52 original repetitions, and prepares only the 80 NOT RUN slots with the original immutable C# harness. Python exit-code correction and sealed-resume path require runtime verification; one bounded infrastructure continuation. Prior sealed evidence copied unchanged and cumulative request/time budgets enforced. No product changes, no upstream action, no formal acceptance.

## Completed scientific assessment

[Continuation and combined final review](execution/20261204T042136569Z-5dc92506/review.md): 80/80 outstanding slots completed; total 132/132, 54 PASS and 78 FAIL, 24,834 assertion rows, zero inconclusive, no stage stops; all 44 groups repeat identical failure-label signatures across three repetitions. Correction and one-use continuation worked; no new C# scientific assertions or product source changes. Original run and historical blocked evidence retained. No further execution authorized by this record. Await owner acceptance; do not initiate fixes or upstream submissions.

## Formal closure

Owner accepted the completed assessment at 50a192796847bdec0e285cc2d1be0f74cebdd802. See [formal acceptance and closure](closure.md). All evidence and retained caches preserved; no further execution, fixes or upstream submissions authorized.
