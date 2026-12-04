# Draft comment — YARP issue #3083

**Status: deferred; not posted or approved for publication.** Owner requested preservation on December 3, 2026. Revisit only with owner direction. Before posting, recheck issue discussion, current upstream state, formal research acceptance and publication authorization. No upstream submission or fix implementation is authorized.

Target: https://github.com/dotnet/yarp/issues/3083

The draft below preserves the latest first-person wording, independent confirmation and technical details for later review.

---

I independently confirmed this issue on both YARP 2.3.0 (`4154b6d`) and the development branch at `6ec4b30` using deterministic regression tests with a controlled `TimeProvider`.

### Reproduction

With a 10-second reactivation period:

| Event | Virtual time |
|---|---:|
| Destination becomes unhealthy | 0s |
| Destination becomes healthy | 4s |
| Destination becomes unhealthy again | 6s |
| Actual reactivation | 10s |
| Expected reactivation | 16s |

The reported root cause is confirmed. `EntityActionScheduler.ScheduleEntity()` rejects the second registration through `_entries.TryAdd()`, disposes the new timer and retains the original deadline.

### Additional scheduler finding

I also identified a related issue in `EntityActionScheduler.TimerCallback()`:

```csharp
if (scheduler._runOnce && scheduler._entries.TryRemove(pair))
{
    entry.Dispose();
}

try
{
    await scheduler._action(entry._entity);
```

The action executes even when the conditional removal fails.

A deterministic test confirmed that a previously captured callback can invoke its action after the original registration has been removed and replaced.

Consequently, simply removing and replacing the existing timer may not be sufficient. A correction should also account for stale callbacks and ensure that an earlier registration cannot reactivate a destination before its latest deadline.

### Routing impact

I confirmed the premature routing behavior using actual YARP HTTP routing with the strict `HealthyAndUnknown` availability policy.

- Before the original deadline: 0 of 10 requests routed to the unhealthy destination.
- After the original deadline, but before the latest deadline: 5 of 10 requests routed to that destination.

I also reproduced the unhealthy–healthy–unhealthy transition sequence using the actual `TransportFailureRateHealthPolicy` with controlled transport outcomes.

### Validation

The research included 15 experimental scenarios, three repetitions per scenario against each tested revision, for a total of 90 executions. The relevant failures were consistent across both revisions, and all 18 existing upstream baseline test results passed.

No YARP product code was modified. Timer delivery was controlled using virtual time; the stale-callback test does not establish the frequency of actual operating-system timer races.

- [Detailed findings and results](https://github.com/infoconex/yarp-research/blob/09c70d9ba7cff4ef277bfcd615855ea14b126398/docs/research/08a-upstream-validation/experiments/passive-health/execution/20261204T022400710Z-14120431/review.md)
- [Deterministic regression test implementation](https://github.com/infoconex/yarp-research/blob/09c70d9ba7cff4ef277bfcd615855ea14b126398/docs/research/08a-upstream-validation/experiments/passive-health/harness/PassiveHealthCases.cs)

I'd be interested in contributing focused regression tests and a correction that addresses both scheduling and stale callback behavior.
