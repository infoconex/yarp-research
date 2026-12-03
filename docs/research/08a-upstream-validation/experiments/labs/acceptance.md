# Foundation acceptance record

**Status: COMPLETE — owner accepted and formally closed 2026-12-03.** Accepted implementation: [d6d8009ea0df6bb2181803958daffc53ae691f5a](https://github.com/infoconex/yarp-research/commit/d6d8009ea0df6bb2181803958daffc53ae691f5a). This closure covers only the generic foundation and observed infrastructure behavior. Both experiments remain OPEN/SUSPENDED, all assertions NOT RUN.

## Evidence and closure checklist
- [x] Requirements from accepted 8A.1/common protocol and 8A.2 handoff incorporated; original specs and results untouched.
- [x] Shared Compose, Dockerfiles, version matrix, smoke/evidence tools and documentation authored.
- [x] Foundation-only resource amendment approved; original experimental budgets unchanged.
- [x] Local Docker engine preflight and revised resources verified.
- [x] Base digest resolved, build succeeded (205.3 s), image identity and 133-entry package inventory captured.
- [x] Generic smoke exited 0; 15/15 checks PASS; actual inspect confirms resource limits, no published ports/mounts, no privilege, network none.
- [x] Evidence archive integrity and 15 checksum comparisons verified (3 inner, 12 outer). Missing lab-git-status.txt addressed by separate owner-provided clean status after run; contemporaneous status file not available.
- [x] Owner-provided cleanup output confirms container removed, second clean finds nothing, Test-Path for exported smoke.json True. Persistence demonstrated for that file, not rehashed entire directory after cleanup.
- [x] Owner explicitly accepts validated foundation and authorizes amendment preparation only.

See [validation evidence](evidence/20261203T234115779Z.md). Original ZIP remains in owner custody; only sanitized summary committed. No credentials or workstation paths published.

## Owner decision
> I formally accept the validated shared Docker lab foundation. Commit and verify formal closure, and prepare both experiment-specific Docker environment amendments using the recommended resource profiles. Preserve separate approval gates and do not execute YARP experiments.

## Separate outstanding gates
- [ ] 8A.1-specific Docker amendment accepted; explicit owner resumption; exact lane qualification.
- [ ] 8A.2-specific Docker amendment accepted; explicit owner resumption; exact lane qualification.

The observed Ubuntu 24.04.5 LTS container and shared WSL2 kernel differ from the original Ubuntu 24.04.3 VM. No historical SDKs or actual YARP builds/tests performed. Bash and toolchain provisioning remain untested; Windows smoke only. No experiment resource qualification, defect reproduction, production readiness, upstream action or experimental acceptance implied. The coordinator reviewed supplied evidence, not independent access to the owner's Docker engine.

Prepared after closure under owner direction: [8A.1 and 8A.2 proposed environment amendments](amendments/README.md). No amendment acceptance or resumption recorded.
