# Trial planning — source-only

plans.py maps accepted schedule rows to per-attempt descriptors and ordered batches; reserves full accepted offered-byte upper bounds, retains explicit proxy replay separately from generator sends, excludes the proxy in direct mode, and keeps both lanes/three independent repetitions and original sequence. No entry point or traffic execution. The Python functions have not been run. The accepted input SHA-1 blob IDs are checked with CRLF normalization, not treated as a security signature.

qualification-batches.json expands the six accepted control categories into 18 planned batches for both lanes, with exact original 116 attempts/11345428480 bytes. Authoring-time arithmetic checked each category against the accepted CSV. This is not a qualified 15-minute workload. Identity/marker/isolation reservations still need detailed operations and independent assertions, plus exact startup/drain, control timing, and telemetry/evidence budgeting.

Engineering interpretations (not changes to accepted criteria): H1 clear for representative streaming, H1 TLS for small identity controls, exact H2 TLS; 1 MiB/s no-fault download for approximately 100 s and 120 s qualification-only total deadline; warmup rate rounded down to ensure at least 15s. For fault windows, the full approved 10 MiB each-direction upper bound is retained except continuous total-deadline cases. Review exact fixture/fault semantics and budget before enabling any runtime runner.

No fresh reservation or owner-local execution. Controller lifecycle, runtime role entry, effective limits, event gating integration, TLS generation, full assertions, and evidence/cleanup remain incomplete.
