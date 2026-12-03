# Questions requiring later experiments

No experiments, builds, test runs, benchmarks or failure injections conducted. These are proposed hypotheses/scenarios for Activity 8 approval; related analysis belongs to Activities 5–7. Numeric limits and performance SLOs must be agreed with owner before tests, not invented from source.

| ID | Question | Proposed method | Proposed acceptance evidence |
| --- | --- | --- | --- |
| V1 | 100 MB+ body streaming | Large request and response transfer across HTTP/1.1, HTTP/2, TLS; compare slow consumers | Byte-for-byte fidelity; bounded measured RSS/GC/allocations and connection/queue metrics against agreed budget; no full-body buffering in baseline |
| V2 | Early inspection and limit ordering | Read controlled prefix before YARP LimitsMiddleware; vary server feature and route limits; malformed/oversize inputs | Reject oversize before unbounded read; preserve all bytes; correct selected destination; no parser entity expansion |
| V3 | Config reload and in-flight state | Pause between initialization and forward; change destination address or remove it; record models and exact revision | Characterize interleaving; prove behavior meets proposed drain/reload contract before production |
| V4 | Size-only reload | Change only MaxRequestBodySize on stable vs main; inspect endpoint model and send threshold-crossing request | Establish whether active policy changes; no silent limit mismatch in accepted configuration |
| V5 | Apply-time failure | Inject filter/validator, factory and listener failures at controlled stages; multiple providers | Record loaded/applied errors and observed runtime; determine safe recovery/rollback semantics |
| V6 | Availability and passive recovery | All unhealthy; compare HealthyOrPanic/HealthyAndUnknown; repeated failures before reactivation; deterministic time | Confirm explicit availability intent and recovery deadlines; reproduce or refute #3083 |
| V7 | Reassignment correctness | Cluster-only vs route+cluster; differing auth, counters, affinity and health; instrument target | Correct authorization and telemetry; no unexpected cross-cluster use; reproduce/refute #1750 |
| V8 | Admission and isolation | Distinct route/cluster/handler/process; saturate one pool with slow streams; mixed HTTP versions | Measure unrelated path latency/error/queue/CPU/memory against owner-agreed thresholds; no leaked permits |
| V9 | Timeouts and cancellation | Client abort, connect timeout, idle timeout, active transfer, total host deadline, response-started failure | Bound cleanup and release; expected error/status/reset, no unintended retry; compare main timeout change |
| V10 | Connection lifecycle / metadata reload | Change config and metadata with requests and active probes in flight; rotate credentials; observe pools | No unintended old credentials or premature disposal; document reuse and convergence |
| V11 | Version and host compatibility | Compile public extension contract sample for stable and future main/release on serviced host; named policy validation | Detect method/signature changes, runtime reflection failures, config semantics; no unintended nightly dependency |
| V12 | Multi-instance operational behavior | Independent health/counters, config changes and network partition; observe per-instance views | Establish state boundaries and revision convergence; no claim of global enforcement without approved mechanism |
| V13 | Observability and direct forwarding | Compare configured pipeline and direct forwarding logs, error feature, activities and event counters | Identify event gaps; stable route/cluster/destination labels; avoid sensitive data and unbounded cardinality |

Each experiment must record exact YARP version/commit, host runtime/OS, dependency versions, protocol, configuration, load profile, instrumentation, observed results, control/baseline, reproducible steps and limitations. Distinguish correctness from performance, successful test from representative production validation. Use nonconfidential synthetic inputs. No experiment authorization implied.
