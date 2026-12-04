# Activity 8A.1 — Implementation review

**Candidate authored. No local product build, native runner or PH assertions executed by chat.** Verified authority 63c6f545d8452bf6e2088bcc0b4655a7420fdc6a; accepted foundation 93d06245b93ca56cc6db8d7001a519b7eb83c7db; original spec f10f04cc715b5a4b0db77db598da924c522473db. Issue #3083 retrieved during work, open, last update 2026-11-26.

| Cases | Implementation |
|---|---|
| PH01–04 | Original and repeated transition/same-state traces |
| PH05–06 | Real scheduler, captured callback, replacement, gated order and action counts |
| PH07 | Applied config listener, old/new runtime identity, real availability (functional fallback) |
| PH08 | Disposed updater/scheduler, captured retired callback, detached characterization |
| PH09–10 | Independent keys, periodic rearm, change, unschedule, dispose |
| PH11 | Real TransportFailureRate with fake updater; max(P,W), cancellation, HTTP 500, success |
| PH12–13 | Real loopback, native strict/panic and RoundRobin, neutral passive policy |
| PH14 | Real middleware policy, scripted outcomes, actual error feature, bounded history |
| PH15 | Native availability, active/passive state, manual active monitor |
| Qualification | Actual loaded product/framework identity, package graph, native runner report, named baseline controls |

Source review: pinned stable/main DestinationHealthUpdater, EntityActionScheduler, ClusterDestinationsUpdater, TransportFailureRateHealthPolicy, global.json and project files. Duplicate key attempts create then dispose a timer; registration count is not live timer count. Ordinary delivery only from armed due entries. Explicit queued seam for retired callbacks, not OS behavior. Main availability API renamed; shared interfaces used. H1/H2 remain source-derived hypotheses. The actual actions under test return completed Tasks in pinned code, so callback return is used as bounded synchronous completion, not a general scheduler drain claim.

Deliberate choices: original friend assembly for internal unit seam; permitted PH07 functional fallback; public stable functional API; normalize only eligible candidate order; actual native routing/policy, manual monitor and neutral policy only for controlled cases. Preserve generated and effective test runtimeconfig. First actual dependency graph establishes qualification record; subsequent differences block. Exact product DLL matching required. Conservative all-package stop on invalid control or build failure. No automatic retry; one infrastructure retry permissible only after evidence review. Optional read-only seed archive transfer only; no shared mutable workspace. Standard Compose service build context; generic OS bootstrap exception only. Actual build/restore inside capped services. Portable host instructions plus Windows evidence wrapper. No shared-file changes.

Preflight outstanding: local compilation, dependency availability and package provenance, actual VSTest adapter/MTP report support, runtime binding, Compose build/inspect, host resource/timing, configuration/loopback/actual policy controls. Direct owner Docker unavailable; local container cannot resolve raw GitHub for independent compilation. No claim syntax/compile/test success or human peer review. Static inspection and repository readback only. Historical evidence stays unchanged. Initial local qualification-only run verifies actual lane build and named controls; no PH assertions until reviewed qualification. Correct test-only implementation defects within scope, do not alter SDKs, product source or criteria. Formal results acceptance and upstream contribution remain separate.
