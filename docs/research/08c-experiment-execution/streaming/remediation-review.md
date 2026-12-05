# Preparation remediation review — candidate ready for fresh reservation

Owner authorized the repository correction after the first preparation failed. Reviewed implementation: `4ea65cb0b6f7d4b433b33e956546d9447c39b5ec` (source commit). Previous bound implementation `01af8e7c72635326605b73d7744bf556cbb42002` and [prior static review](harness/static-review-04.md) remain historical. Review is source-level plus focused synthetic Python tests; not successful compilation or qualification.

## Immediate failure and correction

[Observed cold stable lane build log](execution/20261204t202655z/cold-S-host-build.log) reports ASPDEPR004 at RuntimeIdentity.cs(36,28), exit 1. The harness referenced deprecated WebHostBuilder only to select its assembly. RuntimeIdentity.Verify now uses Assembly.Load("Microsoft.AspNetCore.Hosting"), checks exact simple assembly name and file name, and retains existing expected SHA-256, exact 10.0.15 framework directory, platform, product commit and other loaded identity comparisons. The expected hosting digest in preparation/inputs.py still derives from the same pinned Microsoft.AspNetCore.Hosting.dll. No warning suppression or changes to TreatWarningsAsErrors, SDK/runtime pins or upstream product. Actual assembly resolution and C# compilation await authorized preparation.

Scanned all 36 top-level C# harness files for other WebHostBuilder references, selected deprecated hosting, TLS, certificate, network and serialization API names, warning suppressions and assembly anchors. No remaining WebHostBuilder reference in revised source; ProxyHost and SinkHost configure Kestrel via WebApplicationBuilder.WebHost, not WebHostBuilder construction. TLS material uses X509CertificateLoader. This targeted lexical and source inspection is not an exhaustive SDK/analyzer review or a compile test, particularly for the M prerelease SDK.

## Diagnostic remediation

PrepareBudget.call flushes its existing bounded log and exit record, then on nonzero child exit emits a PREPARATION_COMMAND_FAILURE JSON record on stderr with state-relative path (including cold/warm run and lane), exit code, size, truncation status and tail offset. Full content up to 64 KiB; for larger logs at most 4 KiB head plus 64 KiB tail, UTF-8 replacement and escaped single-line JSON. Full original log stays in retained state. Existing Host-Lifecycle Down(final) captures role logs before removing owned containers. No cap increase, new host mount, added helper container, or deletion. Diagnostic I/O failure must not replace the original command failure; complete capture during OOM/kill, Docker log splitting or retention failure is not guaranteed.

Four focused synthetic Python unit tests executed in the assistant's isolated environment, not on the owner engine: exact small error, bounded large error, invalid UTF-8 and empty log, out-of-state paths. All four passed. Tested Git blob IDs matched committed blobs exactly:
- failure_diagnostics.py: 9efec9fc7aaacb7115b2304aa6a823994070571d (SHA-256 b70175f4c732e464d195467331de345a1a099a86a544b791bf861be0a009a0f3)
- test_failure_diagnostics.py: 7749b0ecd9b9a100286d3eb2a398a461536dfda5 (SHA-256 cca3283ed1dea0fecac6892ae647233de93422eb23d8e4c642a58f450959699b)

Reproduction for synthetic checks only, from the activity directory: python -B -m unittest -v harness.preparation.test_failure_diagnostics. No owner action requested. Integration into Docker log export remains source-inspected, not runtime-tested.

## Authority and invariant review

Explicitly retire both prior tokens 8C1-QUAL-20261203-01 and 8C1-QUAL-20261204-02 at preflight, receipt, host qualification and Python qualification/binding checks. This prevents reuse even while the failed grant is still listed active centrally. Preserve live clean-main, source ancestry/diff, exact grant binding and one-use marker checks. Science launch remains false; no changes to scientific controller. Canonical central reservation record blob unchanged (3682078d9207f3792422489204a65d601aaee95d); central coordinator alone may suspend or grant. The failed grant is not formally suspended merely by these source guards.

Verified source commit parent, current main, non-force expected-head update, nine changed paths all in owned directory. All five accepted CSV blobs match the owner-accepted budget revision. Input manifest, project warning policy, qualification/science Compose files, qualification catalog/batches, workload plan, three S02 fixture catalogs, Host-Lifecycle and Invoke-Science unchanged from prior bound source. All previous evidence and accepted workload/traffic/resource/acceptance criteria preserved. No independent human review. No workstation operation, SDK installation, restore, compilation, new preparation, qualification, science or upstream action in remediation session.

## Disposition

Source correction and focused regression tests complete; request central suspension of failed grant and a fresh qualification-only reservation bound exactly to `4ea65cb0b6f7d4b433b33e956546d9447c39b5ec`. The preceding attempt remains INCONCLUSIVE; no successful build/marker/loaded identity or measured qualification. New local preflight, receipt, run ID and clean independent workspace required. Same reviewed safety guards and accepted resource envelope, no automatic retries. No science. See [reservation request](reservation-request.md) and [gate status](qualification-status.md).
