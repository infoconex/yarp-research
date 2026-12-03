# Failure scenarios

Each diagram is a separate conceptual view, not a trace or test. Regions A/B follow candidate C except deliberately unsafe cascade and shared authority D.

## Normal autonomous operation

![Normal autonomous operation](assets/s-normal.svg)

Both regions active. Async signed config / quota grants. Both 60 below capacity 90; no WAN request hop. Continue local serving. Evidence: E1 Y2 (see [register](evidence.md)).

## Degraded local destination

![Degraded local destination](assets/s-degraded.svg)

A backend member fails. Local health changes; no whole-region withdrawal. Unknown health is not known healthy. Reduce A admission; verify spare before shift. Evidence: Y1 Y5 (see [register](evidence.md)).

## Contain regional overload

![Contain regional overload](assets/s-overload.svg)

A demand exceeds capacity. Keep probes independent; no blind failover. 429 entitlement / 503 capacity. Preserve healthy region reserve. Evidence: E3 Y2 (see [register](evidence.md)).

## Unsafe cascading failover

![Unsafe cascading failover](assets/s-cascade.svg)

A overload triggers uncontrolled redirect. Bad steering shifts all traffic. 54/s excess attempts; reject early. Bound redirect, preserve B capacity, limit retries. Evidence: E3 E4 (see [register](evidence.md)).

## Controlled regional drain

![Controlled regional drain](assets/s-maintenance.svg)

A planned maintenance. Withdraw A; observe client convergence. Measure active requests and drain deadline. Stop only after drain or documented abort. Evidence: E2 E7 (see [register](evidence.md)).

## Management dependency outage

![Management dependency outage](assets/s-management-loss.svg)

Global management unreachable. Config delivery and ACK interrupted. Expired security state fails closed. Alert drift; startup requires trusted snapshot. Evidence: Y4 E6 (see [register](evidence.md)).

## WAN partition and quotas

![WAN partition and quotas](assets/s-partition.svg)

A/B cannot reach coordinator. No grants or premature reallocation. Global bound 100; no double spending. After expiry deny or use reserved emergency budget. Evidence: E5 (see [register](evidence.md)).

## Shared authority outage

![Shared authority outage](assets/s-dependency.svg)

Required synchronous authority unavailable. Shared policy/identity/data authority unavailable. Common dependency affects both regions. Separate local path only when policy permits. Evidence: E5 E6 (see [register](evidence.md)).

## Regional outage

![Regional outage](assets/s-outage.svg)

A power/network failure. Steering withdraws A; cache persists. 30/s original excess before retries. No replay of ambiguous writes; measure RTO/RPO. Evidence: E2 E3 E4 (see [register](evidence.md)).

## Controlled recovery and failback

![Controlled recovery and failback](assets/s-recovery.svg)

A restored but not eligible. Canary then staged weight ramp. Check drift, capacity, error, lag. Halt or roll back on regression; restore split. Evidence: E7 E8 Y4 (see [register](evidence.md)).

Operational constraints: for maintenance check survivor per-class reserve, withdraw traffic, stop new admissions, wait for actual in-flight work and connections, enforce documented deadline, stop and monitor. Config removal or Kubernetes readiness false is not proof of completed drain. For sudden failure, existing requests may be ambiguous and DNS cannot move them. Recovery restores dependencies, validates actual policy and keys, fences old ownership and quota epochs, reconciles accepted operations, verifies capacity, then stages traffic. Failback is a controlled change, not automatic green-probe action.

## Replica overlap during rolling deployment

![Quota overlap and safe transfer](assets/s-rollout-overlap.svg)

An old and new generation overlap; a naive allocation exceeds the regional/global entitlement even though each replica enforces its local cap. Keep new generation at zero or pre-reserved capacity until old rights safely released/fenced. See accepted 6B and 7A.

## Mixed runtime revision and stale receipts

![Mixed effective revisions](assets/s-mixed-revision.svg)

Publisher delivers a new generation; A verifies effective policy, B reports loaded/applied callback but effective limit is stale or partial. Wrapper revision need not equal publisher revision. Pause rollout, mark B mixed/unknown and quarantine when required, reconcile actual policy and rollback using a new generation; no fleet atomicity. See accepted 5 and 6C.

## Drain with a missing instance

![Missing instance during drain](assets/s-missing-drain.svg)

Withdraw new traffic and establish a per-generation admission barrier. A missing proxy cannot be counted as zero; fence it at a downstream or ingress authority that prevents late work, account for possible in-flight side effects, or keep drain incomplete. Only confirmed completion or explicit forced abort permits the corresponding disposition. See accepted 6C and 7A.
