# EXP-06 results

## Outcome

The [final CI run](https://github.com/infoconex/yarp-research/actions/runs/51223283239) completed the candidate pipeline on Linux x64. It built the package, ran source tests in Release, verified the consumer restored the same package bytes, built a local container and forwarded an HTTP request.

| Check | Result |
|---|---|
| Upstream | `5debb6f658cd209b36f5d39db15473644c04fea7` |
| Candidate | `Infoconex.Yarp.ReverseProxy` `3.0.0-community.1` |
| Unit tests | 2,007 passed, 0 failed |
| Functional tests | 270 passed, 0 failed, 2 skipped |
| Container forwarding | Passed |
| Publication | None |

## Corrections

The first runs caught an XML namespace mismatch and an invalid Docker tag. The script now handles namespaced MSBuild metadata and uses a valid unique local image tag.

The library and legacy symbols package were byte-identical in the earlier run. The final run confirmed the symbols archive contained no YARP PDB and duplicated the library package. The pipeline now excludes it from the candidate output and records that status in the manifest. Symbol distribution remains unresolved.

## Limitations

The candidate manifest records source, SDK, package hashes, base image digest, local image ID and test counts. The CI job discards its temporary outputs. A local run can retain the candidate in the requested output directory.

The pipeline does not publish, sign, scan for vulnerabilities, produce an SBOM or verify a publisher signature. It does not establish reproducible binaries, comprehensive compatibility, production support or Windows coverage. The upstream .NET 12 alpha SDK is required by the pinned source. The source tests and package-based container smoke test provide different coverage.

## Decision

The proof of concept demonstrates a local candidate build process. Public release requires a decision on ownership, package identity and signing, supported runtimes, maintenance and security response, and publishing credentials. No public packages, images or releases have been created.
