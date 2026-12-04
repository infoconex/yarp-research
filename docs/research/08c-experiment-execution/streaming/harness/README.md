# Streaming lab implementation — in progress, no execution entry point

This directory contains candidate library code and immutable dependency/resource inputs, not a complete runnable experiment. No restore, compile, container build, qualification or science has been performed. Repository-only implementation continues while the central reservation is suspended. Do not run or invoke any part of the experiment on a workstation. No executable entrypoint, Compose service or CI workflow is supplied in this increment.

- inputs.json projects the accepted exact archive hashes, pinned lanes and resource ceilings, preserving the original source manifest identity.
- StreamingLab.csproj declares the separate stable package/source-built development references, common target framework and locked-restore intent. Actual graph, exact installed frameworks, product source provenance and loaded identity still must be established. A lockfile is not yet generated.
- BoundedStreams.cs supplies bounded pre-read capture, cap wrapper, exact prefix replay and streaming digest primitives. The caller must enforce single-reader/single-replay ownership, cancellation/deadline and trace semantics. These are not proof of configured routing or correct full-body validation.
- Admission.cs provides the early effective Kestrel cap and final synthetic-role equality helper; actual coarse guard and middleware ordering still must be wired.

Full parser/fixture, configured routes, sink validation/ledger, TLS/framing, raw transport, fault gates, generator, controller, preparation, marker/isolation/evidence and scheduler work remains. No scientific threshold or schedule changed. No new reservation requested.
