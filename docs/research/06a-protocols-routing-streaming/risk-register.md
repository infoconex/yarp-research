# Risk and limitations register

Qualitative priority (H = serious correctness/security/availability risk; M = material operational/compatibility risk). Not measured likelihood or FMEA. All open pending validation or explicit disposition.

| ID | Risk / trigger | Consequence | Candidate mitigation / validation | Priority |
|---|---|---|---|---|
| R01 | Earlier body read freezes cap | False reject or unauthorized oversize | Apply cap before read; count entire stream; V03 | H |
| R02 | Stable size-only reload | Stale effective policy | Verify active config; V04; 6C handoff | H |
| R03 | Spoofed/mismatched discriminator | Misroute or auth bypass | Trusted selector, endpoint auth, backend contract; V02 | H |
| R04 | XML entity expansion, huge token, deep/late document | CPU/memory exhaustion, external access | DTD prohibit, resolver null, bounds, reject; V03 | H |
| R05 | Parser read-ahead lost or duplicate read | Truncation/corruption | Retain exact physical bytes; hash comparison; V02 | H |
| R06 | Unknown length crosses cap during forwarding | Partial side effects | Count bytes; backend staged commit or spool; V03/V07 | H |
| R07 | Full-body buffering or decompression expansion | Memory/disk exhaustion | Byte/ratio/concurrency/time caps, cleanup; V03/V05 | H |
| R08 | Slow peer, multiplexed traffic or shared pools | Resource exhaustion / unrelated path latency | Admission, time limits, bounded queues, isolation; V05/V06 | H |
| R09 | Idle timeout confused with wall-clock deadline | Long occupancy or premature failures | End-to-end budget before inspection; V06 | H |
| R10 | Ambiguous partial send or lost response | Duplicate business effects | No generic retry, durable idempotency contract; V07 | H |
| R11 | Cancellation or response-started failure | Leaked permits or corrupt response | Observe reset, await cleanup, finally release; V06 | H |
| R12 | Protocol downgrade/ingress limits | Interop failure or unexpected rejection | Validate both legs and intermediaries; V01 | M |
| R13 | Reassignment across cluster policies | Incorrect policy, accounting and authorization | Avoid default reassignment; compare direct path; V08 | H |
| R14 | Logging sensitive bodies/headers or cardinality | Confidentiality and resource costs | Redaction, reason codes and bounded labels; V08 | H |
| R15 | Direct forwarder omits configured lifecycle | Health/pool/metrics behavior gap | Explicit responsibility checklist; V08 | M |
| R16 | Development behavior mistaken as released | Unsupported dependency / false expectations | Pin stable and main separately; V04/V06 | H |
| R17 | gRPC special limit/rate path | Quota bypass if SOAP assumptions reused | Separate policy and tests; V01/V03 | H |
| R18 | MTOM/WS-Security/late duplicates not validated | Wrong route or signature failure | Explicit unsupported contract or full validated path; V02 | H |

No numerical production limit, parser budget, traffic envelope, SLO or retry policy approved. No runtime or security validation of these mitigations. Upstream ownership/release concentration remains accepted A1 risk; runtime CVE/host support review required for any deployment.
