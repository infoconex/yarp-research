# Implementation and authority

**Repository-only preparation cap adjustment complete for central review; no active reservation.** [Memory amendment](https://github.com/infoconex/yarp-research/blob/6b76fd303be612b6e8d2fcd482ac1bedbd79e30b/docs/coordination/8c-preparation-memory-amendment.md), [focused review](preparation-memory-review.md).

Preparation 2 CPU / 2 GiB memory / 2 GiB memory+swap / 256 PIDs; zero extra swap. Full-profile qualification/science remain 4 CPU / 4 GiB / <=512 PIDs. Existing host safety controls unchanged. [Timing review](operational-timing-review.md) preserves independent command/stall guards and planning estimates only. Compiler correction at 4ea65cb0b6f7d4b433b33e956546d9447c39b5ec retained.

Prior implementation snapshot bbdeb33627916e90aa51219e796d0cd6813c8742; source provenance 9f4bb816b64fa75e78f8a7832c0f8c2e30fbdd0b. Prior five synthetic command tests reported passing, not rerun for memory change. [First failure](execution/20261204t202655z/review.md) ASPDEPR004; [second failure](execution/20261205t032601812z/review.md) host reserve stop. Corrected compilation success not established; qualification/science NOT RUN.

Bind the fresh grant to the complete reviewed source-and-documentation snapshot supplied in handoff, not an earlier source-only revision. Fresh reviewed preflight and preparation evidence/cleanup review required before qualification. All four old tokens retired; no science, acceptance, closure or upstream action.
