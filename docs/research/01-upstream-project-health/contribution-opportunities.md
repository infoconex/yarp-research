# Prioritized preliminary contribution opportunities

Assessment date 2026-12-03; research-only ranking. User value, feasibility, evidence of maintainer interest and ongoing maintenance considered qualitatively; no statistical acceptance probabilities.

| Rank | Candidate | Value | Complexity (estimate) | Upstream interest | Acceptance outlook / maintenance |
| --- | --- | --- | --- | --- | --- |
| 1 | [#3083](https://github.com/dotnet/yarp/issues/3083) passive health scheduling | High for health-based failover | Moderate; timer races | Unanswered recent report | Uncertain; focused regression/fix, low ongoing burden if accepted |
| 2 | [#1750](https://github.com/dotnet/yarp/issues/1750) cluster reassignment accounting | High for accurate routing telemetry and concurrency | Moderate; semantics need agreement | Historical maintainer triage | Plausible, stale issue; low–moderate maintenance |
| 3 | [#2986](https://github.com/dotnet/yarp/issues/2986) cookie/domain and location rewrites | Useful reusable transform | Moderate; cookie and header semantics | Explicit conditional interest, 2026-02-09 | Plausible if narrowly scoped; extension alternative |
| 4 | [#1096](https://github.com/dotnet/yarp/issues/1096) performance diagnosis FAQ | Broad operational benefit | Low–moderate | Open documentation request, stale | Uncertain; existing docs mean incremental gap review only |
| 5 | [#2721](https://github.com/dotnet/yarp/issues/2721) stream replay diagnostics | High for streamed bodies | High; replay/idempotency/thread safety | Detailed discussion | Uncertain; diagnostics first, avoid automatic unsafe replay |

## Preliminary source corroboration

#3083: inspected DestinationHealthUpdater.SetPassiveAsync, ScheduleReactivation, Reactivate and EntityActionScheduler.ScheduleEntity on [2.3.0](https://github.com/dotnet/yarp/tree/v2.3.0/src/ReverseProxy/Health) and [pinned main](https://github.com/dotnet/yarp/tree/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Health). Both schedule only on changed passive state, call TryAdd and discard replacement entry when same entity already pending, and reset unhealthy passive state to Unknown on callback. This supports reporter's proposed mechanism. Exact traffic impact depends on available-destination policy and concurrent state; no runtime reproduction. Regression test should control time and verify latest failure deadline and timer race behavior; not authorized to implement now.

![Reported scenario](assets/passive-health-reactivation.svg)

#1750: [2.3.0 ForwarderMiddleware](https://github.com/dotnet/yarp/blob/v2.3.0/src/ReverseProxy/Forwarder/ForwarderMiddleware.cs) and [main](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Forwarder/ForwarderMiddleware.cs) both get cluster from route.Cluster for counters/ForwarderInvoke, while sending via reverseProxyFeature.Cluster. This supports the reported mismatch. Need verify supported reassignment semantics and telemetry/concurrency consequences with tests later; no reproduction performed.

#2986: [Issue discussion](https://github.com/dotnet/yarp/issues/2986) supports potential utility of built-in cookie/location rewrites. Existing custom transform alternative noted by reporter. Confirm desired semantics and avoid security regressions.

#1096: [existing diagnostic guide](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/diagnosing-yarp-issues) already covers logging and telemetry. Do not duplicate it; identify specific missing diagnostic scenarios first.

#2721: maintainer describes connection-shutdown race, concurrent content serialization and latency tradeoffs of Expect: 100-continue. Prioritize safe diagnostics or bounded behavior, not indiscriminate retries.

Existing PRs #3073 (HTTP upgrade), #3057 (container logging), #3058 (certificate parsing) are not new contribution candidates; monitor or support them only after coordination. Before activity 3 implementation, recheck open/closed state, duplicates, tests, maintainers' feedback, CLA, and owner authorization. No code, issue or PR submitted. Prefer upstream narrowly scoped changes, otherwise independent extensions rather than permanent fork.
