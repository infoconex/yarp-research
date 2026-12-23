# EXP-02 — Upstream development snapshot

## Objective

Determine whether the pinned upstream development revision can produce a core NuGet package and run the .NET 10 core tests on Linux x64.

## Inputs

- Upstream commit `5debb6f658cd209b36f5d39db15473644c04fea7`
- Upstream SDK from global.json, `12.0.100-alpha.1.26609.104`
- Library target, `net10.0`
- Development source and tools remain unmodified. The SDK is a prerelease build.

## Run

Execute `bash release-engineering/exp-02/run-snapshot.sh` in a disposable Linux environment with Git and Python 3. The CI workflow runs on an ephemeral GitHub runner with a 30-minute limit. Network access to upstream SDK and package feeds is required.

The script checks the commit, uses upstream build scripts to package the core, inspects the package metadata and target assemblies, and runs the upstream unit and functional tests. Review test counts in the runner output. No package is published.

## Scope

This experiment measures source build feasibility. It does not establish production support, binary compatibility with Microsoft packages, signing equivalence or reproducibility. The upstream application references its own pinned package version and is outside this experiment.
