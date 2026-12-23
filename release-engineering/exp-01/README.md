# EXP-01 — YARP 2.3.0 baseline build

**Status:** baseline build and scoped tests passed. See [results](results.md) for evidence and limitations.

## Objective

Determine whether an independent public-source build can restore, compile, and package the released YARP core library, and run its upstream tests under a bounded Linux CI environment. This is a baseline feasibility experiment, not a production release or a guarantee of binary equivalence to Microsoft's official build.

## Immutable input

- Upstream: https://github.com/dotnet/yarp
- Official tag: v2.3.0
- Exact commit: `4154b6d1eaa0712597e3482f817b400b55268cae`
- Original SDK: `10.0.100-preview.3.25125.5` (upstream global.json).
- Library targets: net6.0, net7.0, net8.0.
- First qualification target: upstream core unit and functional tests, net8.0, Linux x64. Historical toolchains are used only in the ephemeral experiment; no runtime service is exposed.
- Original release reference package: `Yarp.ReverseProxy` 2.3.0 from NuGet.org.

## Procedure

Run `bash release-engineering/exp-01/run-baseline.sh` in a disposable Linux environment with Git, curl, Python 3 and access to public GitHub, NuGet and the upstream SDK/feed endpoints. CI uses an ephemeral runner. The upstream build scripts bootstrap the pinned toolchain; no SDK or dependency upgrades or signing overrides are silently applied.

1. Check out the release tag, assert the precise commit, capture source configuration.
2. Build and pack the core library with the upstream script and unmodified source.
3. Retrieve the official reference package; compare package ID and lib target assets; record local/reference versions, package hashes and per-assembly hashes. Differing signatures, metadata or binary hashes are expected and are not masked.
4. Run the two upstream test projects against net8.0 using the upstream build/test script. Capture failures independently.
5. Record all stage exit codes and the source cleanliness check.

No package is pushed to NuGet, GitHub Releases, or container registries. Locally generated packages are deleted when the disposable run finishes; only evidence/reporting is intended to be public. Package identity and signing must be investigated separately before any community distribution.

## Acceptance and limitations

- Exact source identity and no tracked source edits.
- Build/pack completes; one valid core package includes the three expected YARP DLL targets; official reference package matches those target assets.
- Both upstream test projects execute with nonzero discovered tests and zero failures (verify the actual runner output, not merely an exit code).
- Capture runtime and package identity, hashes, build/test evidence and any limitations. Nonzero stage exit status or missing test counts => not qualified.
- No proof of reproducibility from a single successful run; no Windows, net6/net7/net9 test execution, supported-runtime validation, signing equivalence, or production readiness implied. The historical net8 runtime is scoped to the isolated baseline only.

## Repository scope

Experiment work is retained on `release-engineering/exp-01-baseline-build` and may be integrated into the exploration branch. Changes to `main` and public package publication remain subject to owner approval.
