# Streaming lab implementation — incomplete, no execution entry point

Repository-only candidate code while central reservation is suspended. No restore, build, container launch, preparation, qualification or science performed. No executable entrypoint, Compose service, or CI workflow supplied. Do not run any component on a workstation.

- inputs.json: accepted archive hashes, lanes, limits, role allocations.
- StreamingLab.csproj: exact stable package or development source DLL reference, net10, runtime configuration intent.
- BoundedStreams.cs, Admission.cs: bounded prefix/replay and effective pre-read cap primitives.
- fixtures/ and FixtureRecipes.cs: 46 S02 recipes mapped to 66 cells, static hashes and byte/split offsets.
- JsonAuthority.cs, XmlAuthority.cs, Classification.cs, FullBodyValidation.cs: narrow synthetic parsers, deadline, full-body validation and streaming hashes.
- PayloadPlan.cs: incremental synthetic body/response recipes and expected digest.
- ProxyHost.cs, SinkHost.cs, SyntheticIdentity.cs, RoleTransport.cs: candidate configured routing, synthetic authorization, full validation before commit, transport profile and trust policy.
- GeneratorClient.cs, BudgetLedger.cs, Journal.cs, RoleMetrics.cs: generator and evidence/resource primitives.
- workload-plan.json, WorkloadPlan.cs: static descriptors for all accepted cells, NOT execution authority.

See [interim static review](static-review.md) for missing runtime integration, raw transport, fault gates, preparation and qualification, control assertions and evidence orchestration. No readiness claim; no reservation requested. Preserve accepted input CSVs and historical evidence.
