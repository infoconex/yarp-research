# Experiment-specific environment amendments

**Prepared 2026-12-03; awaiting separate owner acceptance.** Shared foundation accepted at [09b1ffa0a622ae9c8f54a3e724685e0ec1537bbe](https://github.com/infoconex/yarp-research/commit/09b1ffa0a622ae9c8f54a3e724685e0ec1537bbe). These proposals are not execution authorizations.

- [8A.1 passive health amendment](8a-1.md)
- [8A.2 cluster reassignment amendment](8a-2.md)
- [Common execution/qualification contract](common-contract.md) — incorporated into both.

Each package retains its accepted specification, all exact SDKs/runtimes and acceptance thresholds. Proposed 2 CPU / 4 GiB / 25 GiB free per package; native AMD64 Docker Desktop, Ubuntu 24.04.5; serial execution. Neither reduced profile nor historical toolchains qualified. Explicit owner acceptance of each amendment and owner resumption required; staged qualification before tests. Owner may accept one without accepting the other. Recommend 8A.1 first, then 8A.2 after resource release, no dependency on results. See coordination prompts for conditional standalone resumption.

## Community replacement amendments (accepted)

- [Common community delta](community-contract.md)
- [8A.1](8a-1-community.md)
- [8A.2](8a-2-community.md)

Earlier 8A.1 proposal accepted at 77bcbfc; paused by f6e369e. Earlier 8A.2 proposal not accepted. Both replacement amendments and the common contract accepted at 93d06245b93ca56cc6db8d7001a519b7eb83c7db; [formal acceptance and explicit sequential resumption](../community/acceptance.md). Proposal files are intentionally unchanged; acceptance record supersedes historical pending language. 8A.1 authorized now; 8A.2 authorized after resource release. Actual package qualification remains mandatory.
