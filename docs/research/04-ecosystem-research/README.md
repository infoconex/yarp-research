# Activity 4 — Existing YARP ecosystem and extensions

Status: research in progress, increment 1. Owner authorized the proposed structure and methodology on 2026-12-03 ("Use all your recommendations"). Final acceptance is a separate gate.

Baseline: [accepted Activity 1 closure](https://github.com/infoconex/yarp-research/commit/d381a24b9526a84fb214ee0521f0366f91697c4f); upstream [6ec4b30efe64088fc6861da0f27e5e69addc8221](https://github.com/dotnet/yarp/commit/6ec4b30efe64088fc6861da0f27e5e69addc8221); stable YARP 2.3.0. Parallel activity directories observed at research HEAD 5b8c0e276cee10b9b373d8c0599a2b336c9ef763; no findings from them consumed yet.

## Initial findings

Existing management implementations span an embedded UI (YA-RP-UI), full gateway/plugin framework (Aneiang.Yarp), early WIP (SharpyProxy), and revision-based control plane (ReverseProxy.Store 3.0 preview). Do not assume a new UI is needed. Evaluate released and development code separately. Aneiang Redis rate limiting fails open and keys by route/client IP; this is not a globally allocated local admission budget. No adoption or implementation decision.

- [Methodology](methodology.md)
- [Management landscape](management-interface-landscape.md)
- [Maintenance snapshot](maintenance-and-sustainability.md)
- [Evidence](evidence.md)
- [Inventory](data/ecosystem-inventory.csv)
- [Discovery log](data/discovery-log.csv)

No independent execution, installation, upstream changes or production validation. Research is bounded, not complete.
