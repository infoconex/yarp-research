# Qualification retry — main native reporter option mismatch

## Observed evidence

Run 20261204T020504041Z-640281ce, package revision b59a4f3d66f30062556d6c1bf9b8239a7ce666cd. ZIP SHA-256 145418555c4536adb6ee32e5601155e70950190381ad7171d645d5e10b9fb5b3 verified, ZIP CRC clean, 94/94 export and 50/50 container SHA-256 checks passed. Raw ZIP retained outside public repository. Preparation succeeded in 275.8975 s, all four lanes restored and built with zero compiler warnings/errors. Package counts S-unit 31, M-unit 39, S-functional 3, M-functional 4. Offline verification completed before identity probes; runner inspect network none. No OOM/kill events; preparation memory pressure at approved 4 GiB ceiling. Runner stopped at 295.3900 s.

Stable unit VSTest identity test passed (one test, zero failed/skipped), with actual .NET and ASP.NET Core 8.0.11 paths, matching source-built YARP 2.3.0 DLL. Main unit identity command exited 5 before executing the test: unsupported --report-xunit and --report-xunit-filename. Actual MTP help registered --report-xunit-xml and --report-xunit-xml-filename, alongside filter-method, results-directory, seed and parallel. The previous help guard checked substrings, allowing the unsupported prefix to match registered longer options. Functional actual bindings and upstream named controls not reached; all 90 PH rows NOT RUN.

## Implementation correction

Use the registered xUnit XML reporter switches; require exact option lines from the actual application's help; include native exit code and log location in missing-report diagnostics. No changes to XML format expected by parser, case selection, seeds, runner mode, package versions, source revisions, security or resource limits. Checked option regex against archived native help: old option absent, all six corrected required options present. Actual corrected native execution and XML parser compatibility remain unverified. No claim of successful qualification.

## Stop and disposition

The single infrastructure retry was consumed by this run. This is an orchestration defect, not an observed YARP correctness result. Preserve the failed evidence, state and caches. Correction is committed for review only; do not invoke another qualification or experimental run without explicit owner authorization for an additional bounded qualification attempt. Recommend one additional qualification-only run under unchanged limits, then evidence review; no automatic retries or scientific cases. Formal results acceptance remains separate.
