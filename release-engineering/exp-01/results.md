# EXP-01 results

## Outcome

The independent Linux x64 build of the pinned YARP 2.3.0 source succeeded. The core package contained the expected .NET 6, 7 and 8 assemblies. The scoped .NET 8 tests completed with zero failures.

| Check | Result |
|---|---|
| Source | `4154b6d1eaa0712597e3482f817b400b55268cae` (v2.3.0), tracked files unchanged |
| Core build and pack | Passed with upstream scripts and pinned SDK |
| Package contents | Expected three target assemblies present |
| Unit tests, net8.0 | 1,970 passed, 0 failed, 0 skipped |
| Functional tests, net8.0 | 265 passed, 0 failed, 2 skipped |

## Evidence

- [Final CI run](https://github.com/infoconex/yarp-research/actions/runs/51219394677) records the package hashes and test counters. The workflow uses TRX counters to reject empty or failing test runs.
- [Earlier successful build and test commands](https://github.com/infoconex/yarp-research/actions/runs/51218908401) lacked test counts.
- [First rerun](https://github.com/infoconex/yarp-research/actions/runs/51218631055) built the package and stopped because the checker counted the symbols package as a second library package.
- [Initial run](https://github.com/infoconex/yarp-research/actions/runs/50933850895) failed due to the relative project path passed to Arcade. The script now supplies absolute project paths.

## Package comparison

The independently built and official packages share the package ID, version and target assembly paths. Their DLL hashes differ. The final local package SHA-256 was `8b3e1189b181b14023aca167374aa8dce47abfb07f4e237fc4c1bcc952fee04f`. The official reference package SHA-256 was `ff12ef5f9c46c3f3e815575a45b7598c68043b9eb101a9aab18ed3bd8c025a24`.

The earlier independent build also had different DLL hashes. Reproducibility, binary compatibility and signing identity remain unverified. Investigate build paths, generated metadata and signing before distributing any package.

## Limitations

Only Linux x64 and the net8.0 test targets were exercised. The two skipped functional cases were not characterized in this run. No Windows, other runtime test execution, production security assessment or independent signature verification was performed. Historical SDK and runtimes are scoped to this isolated build. No packages were published. CI logs have a retention period and may expire.

## Next experiment

Build a pinned unreleased upstream revision and inspect the resulting package identity, target frameworks and test results. Keep publication disabled.
