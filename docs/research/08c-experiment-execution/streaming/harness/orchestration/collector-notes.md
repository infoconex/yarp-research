# Candidate collector integration

RoleRuntime now has explicit boot-bound start, stop, client-abort and per-batch release signals. Generator cannot advance to the next batch without a new signal. Role metrics and actual occupancy counters are attached to data-plane roles. RequestPlans binds the accepted per-attempt descriptions to candidate transport, body and response oracles, fault phases, raw/gzip drivers and specific main-only lock feature. RuntimeIdentity checks actual loaded framework and product DLL hashes/commit/architecture at future runtime.

collector.py implements bounded incremental role journal reads, boot/sequence validation, readiness checks, specific gate decisions and a positive-control reducer. It does not yet implement the complete main-case event reduction, aggregate watchdog, actual retirement/replacement or automatic batch release. Native predispatch idle and header-prefix-deadline controls deliberately hold rather than improvise. Positive control pass does not authorize scientific execution. Cross-role monotonic clock calibration, exact receiver split, response/commit ordering, transport resets and timing must be established in qualification. No execution entry point enabled.

The raw H2 driver records frame types, lengths and reset/GOAWAY codes but does not fully decode response HPACK/status; this is an outstanding S03 evidence blocker. Intentional replay handler observes logical sends and sink attempts, not every possible lower-level automatic transport attempt. Shutdown must prove old process exit and new boot, not just a gate decision or Task cancellation.

No builds, tests, containers, network operations or science performed. No current reservation.
