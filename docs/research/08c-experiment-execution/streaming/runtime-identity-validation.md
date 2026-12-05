# Focused validation of runtime identity remediation

Source candidate 4989033e2c7c042b537077f9f63652e25188610a; direct parent b58ef3265ad94d5985f982e682445a646ba21d34. Validation performed in assistant-local Python 3.13.5, not on owner workstation. No Docker, .NET compiler or PowerShell available. Tests use temporary synthetic JSON and marker files; no network, payloads, real authorization, state volume, container or product execution.

## Executed tests

Verified Git blob SHA-1 (including standard blob size prefix) of exact files copied from candidate:
- harness/orchestration/authority.py — 609106a2c3fb525961eec3ec932b2858230b34d9
- harness/preparation/identity.py — 35c891d6903f23272b0e6a8ec2399f7e5e54b898
- harness/preparation/test_identity.py — 3eab726efe7b18dbf7f264b2cf3e072588d6a61a

Command: PYTHONDONTWRITEBYTECODE=1 python -m unittest -v harness.preparation.test_identity

```
test_all_five_tokens_retired ... ok
test_cold_and_warm_evidence_required ... ok
test_invalid_binding_cannot_create_marker ... ok
test_marker_binds_cold_and_warm_and_is_one_use ... ok
test_retired_run_rejected ... ok
test_expected_identity_both_lanes ... ok
test_flags_fail_closed ... ok
test_loaded_identity_mismatches ... ok
test_missing_extra_and_negative_control_evidence ... ok
test_probe_exactly_one_record ... ok
test_valid_proof ... ok
Ran 11 tests in 0.008s
OK
```

These are Python proof/marker tests, not .NET negative control execution. Subtests reject missing fields, extras, false/incorrectly typed flags, incorrect runtime/architecture/hashes, missing controls, missing/duplicate/malformed probe, missing or bad cold/warm/graph hashes, changed binding, repeat consume and retired tokens/run IDs. Actual C# Validate is designed to exercise 15 negative cases during preparation; **not yet executed**.

## Static/source checks

Compared complete non-truncated Git trees at central parent and candidate. Exactly 10 changed paths, all owned: 8 modifications and 2 additions, all guarded. 103 prior guarded blobs, 105 candidate guarded blobs. Unchanged existing 5 workload CSVs, all prior execution evidence, pinned input manifest, Compose configurations, Dockerfile, release status, qualification catalog, host lifecycle, command watchdog, scientific runner/admission/export code and accepted scientific workload. Exact host qualification diff only adds fifth retired token and failed run ID; prior attempt budgets NOT added. Per-run profiles/caps and existing science authorization unchanged.

Checked 10 source invariants: C# Reject list equals Python expected list; all original runtime predicates retained; safe diagnostic allowlist/value bound and fallback type-only logging; same Verify invoked by role and probe; effective runtimeconfig precedes probe, proof precedes build record; both independent build flavors and both lane proofs precede marker; host guard unchanged except retirement; science/workload and protected blob identities unchanged; catalog 18 trials/116 requests/11345428480 bytes; serial restore and single-worker compilation preserved. These are static textual/tree checks, not compiler/parser validation, independent security assurance, or actual runtime correctness. Cold evidence hashes included in preparation marker and recomputed at admission. C# negative controls have not been run and no actual production-lane identity failure has been resolved. 
