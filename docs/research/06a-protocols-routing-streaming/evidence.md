# Evidence, baseline and method

Date 2026-12-03. Research main at start [a9584308a97ce182ff1b3f679745a256d0301139](https://github.com/infoconex/yarp-research/commit/a9584308a97ce182ff1b3f679745a256d0301139); public repository, push permission confirmed, initial recursive tree complete and assigned path absent. All four closure revisions compared to start HEAD: status ahead, behind 0; each README confirms formal owner acceptance.

- A1: [closure record](https://github.com/infoconex/yarp-research/blob/d381a24b9526a84fb214ee0521f0366f91697c4f/docs/research/01-upstream-project-health/README.md)
- A2: [closure record](https://github.com/infoconex/yarp-research/blob/860ede3620db68487221723edb0b066632a65d65/docs/research/02-source-code-architecture/README.md)
- A3: [closure record](https://github.com/infoconex/yarp-research/blob/13bd620f9be3c1e50ec1027f38d7ec28549b37cb/docs/research/03-contribution-opportunities/README.md)
- A4: [closure record](https://github.com/infoconex/yarp-research/blob/4228747866d21e018e7f20a396595ae4ccd3ffea/docs/research/04-ecosystem-research/README.md)

Approved [execution specification](https://github.com/infoconex/yarp-research/blob/a9584308a97ce182ff1b3f679745a256d0301139/docs/coordination/prompts/6a.md) (blob 56b9242a7a6c67f0f531c90499e167e4d5127dc6); reviewed root README, plan, visualization guidance, coordination index, rules, dependencies, consolidation and validation register. Consumed A2 request-pipeline, forwarding-and-streaming, extension-points (selected entries), validation-questions; A3 replay candidate and validation plans (selected entries); A4 enterprise coverage at closure refs. A4 earlier interim citations are superseded by its final additions. No reliance on parallel unaccepted findings.

Upstream tag v2.3.0 resolves to [4154b6d1eaa0712597e3482f817b400b55268cae](https://github.com/dotnet/yarp/commit/4154b6d1eaa0712597e3482f817b400b55268cae); latest release API returned v2.3.0 dated 2025-02-27; latest five include no 3.0 preview. Main HEAD [6ec4b30efe64088fc6861da0f27e5e69addc8221](https://github.com/dotnet/yarp/commit/6ec4b30efe64088fc6861da0f27e5e69addc8221) matches approved development baseline. Development is configured 3.0.0-preview.1 per accepted A2; no released-preview claim. Stable package compatible with .NET 8+ (use supported serviced runtime); development targets .NET 10 per A2. Host and runtime dependencies are not binary-validated here.

## Pinned source evidence

| ID | Stable 2.3.0 | Development | Relevant code |
|---|---|---|---|
| E01 | [Routing/ReverseProxyIEndpointRouteBuilderExtensions.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Routing/ReverseProxyIEndpointRouteBuilderExtensions.cs) | [same path](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Routing/ReverseProxyIEndpointRouteBuilderExtensions.cs) | MapReverseProxy default/custom overloads; initializer, callback, limits, terminal |
| E02 | [Limits/LimitsMiddleware.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Limits/LimitsMiddleware.cs) | [same path](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Limits/LimitsMiddleware.cs) | Invoke: writable size feature only; -1 maps to null |
| E03 | [Configuration/RouteConfig.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/RouteConfig.cs) | [same path](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Configuration/RouteConfig.cs) | Equals/GetHashCode: stable omission of MaxRequestBodySize; development includes it |
| E04 | [Routing/ProxyEndpointFactory.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Routing/ProxyEndpointFactory.cs) | [same path](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Routing/ProxyEndpointFactory.cs) | CreateEndpoint: header/query metadata and timeout policies |
| E05 | [Forwarder/HttpForwarder.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/HttpForwarder.cs) | [same path](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Forwarder/HttpForwarder.cs) | SendAsync/CreateRequestMessageAsync/SetupRequestBodyCopy/HandleRequestFailureAsync: protocol, content, cancellation, error handling |
| E06 | [Forwarder/StreamCopyHttpContent.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/StreamCopyHttpContent.cs) | [same path](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Forwarder/StreamCopyHttpContent.cs) | SerializeToStreamAsync: Interlocked one-consumption guard; streaming-specific limits and cancellation |
| E07 | [Forwarder/StreamCopier.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/StreamCopier.cs) | [same path](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Forwarder/StreamCopier.cs) | CopyAsync: 65536-byte rent, zero-byte read optimization, awaited writes, content length and timeout checks |
| E08 | [Forwarder/ForwarderHttpClientFactory.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/ForwarderHttpClientFactory.cs) | [same path](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Forwarder/ForwarderHttpClientFactory.cs) | CreateClient/CanReuseOldClient: pooled invoker, defaults, config-based reuse |
| E09 | [Forwarder/ForwarderRequestConfig.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/ForwarderRequestConfig.cs) | [same path](https://github.com/dotnet/yarp/blob/6ec4b30efe64088fc6861da0f27e5e69addc8221/src/ReverseProxy/Forwarder/ForwarderRequestConfig.cs) | ActivityTimeout, Version and VersionPolicy |
| E10 | [Forwarder/ForwarderMiddleware.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Forwarder/ForwarderMiddleware.cs) | Not re-read; A2 accepted | Invoke: selection, counters, 503, SendAsync and finally |
| E11 | [Configuration/RouteMatch.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/src/ReverseProxy/Configuration/RouteMatch.cs) | Not re-read; A2 accepted | Methods, hosts, path, query and headers only (stable directly read; main endpoint evidence) |

Source method: fetched stable and development files E01–E09, inspected targeted lines and stable full relevant sections (not exhaustive diff). E10–E11 stable sections inspected. E01 lines 29–54; E02 lines 36–45; E03 equality around 122–145; E05 lines 30–32, 129–136, 442–448, 526–592, 600–635, 639ff; E06 lines 131–190, 236–253; E07 lines 20–140; E08 lines 36–82. Main E05 explicitly recognizes ASP.NET Core timeout token in linked cancellation branch and returns 504 rather than treating it as client abort. Main E03 includes equality/hash of MaxRequestBodySize; runtime reload effect still needs test.

## Test source inventory (not executed)
- T01 [StreamCopyHttpContentTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Forwarder/StreamCopyHttpContentTests.cs): CopyToAsync_InvokesStreamCopier, AutoFlushing, AsyncSequencing, AllowDuplex, cancellation tests. Names identified, A2/A3 inspected selected assertions.
- T02 [HttpForwarderTests.cs](https://github.com/dotnet/yarp/blob/4154b6d1eaa0712597e3482f817b400b55268cae/test/ReverseProxy.Tests/Forwarder/HttpForwarderTests.cs): ReplaceBody, ModifiesRequestContent_Throws, WrongContentLength, WithoutContentLength, RequestWithBody_KeptAliveByActivity, RequestWithBodyTimedOut_Returns504, Expect100ContinueWithFailedResponse_ReturnResponse, response-body failures before/after start. Names located; no new assertion audit.
- I01 [#2721](https://github.com/dotnet/yarp/issues/2721) refreshed open; A3 reviewed maintainer discussion and test evidence. A seekable incoming stream does not reset outgoing content state. Related #1683 diagnostics and #56 safe retries are prior A3 research. No new upstream contact.

## Official documentation and standards
Living documents consulted 2026-12-03; applicable framework view when available. Not commit-pinned runtime source; no claim that every current doc statement applies identically to both builds.

- D01: [HTTP versions and independent connections](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/yarp-overview?view=aspnetcore-10.0)
- D02: [HTTP/3 transport dependencies](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/http3?view=aspnetcore-10.0)
- D03: [HTTP/1.1 upgrade and HTTP/2 extended CONNECT](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/websockets?view=aspnetcore-10.0)
- D04: [gRPC protocol requirements](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/grpc?view=aspnetcore-10.0)
- D05: [hop-by-hop and forwarded header handling](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/header-guidelines)
- D06: [supported middleware and wrapping](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/middleware?view=aspnetcore-10.0)
- D07: [IHttpForwarder boundary](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/direct-forwarding?view=aspnetcore-10.0)
- D08: [host body limit, IsReadOnly and IIS hosting](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel?view=aspnetcore-10.0)
- D09: [Kestrel buffers, rate and size limits](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/security-considerations?view=aspnetcore-10.0)
- D10: [EnableBuffering threshold, disk spill and limit](https://devblogs.microsoft.com/dotnet/re-reading-asp-net-core-request-bodies-with-enablebuffering/)
- D11: [decompression size constraints](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/request-decompression?view=aspnetcore-10.0)
- D12: [XML resolver, DTD and character quotas](https://learn.microsoft.com/en-us/dotnet/fundamentals/runtime-libraries/system-xml-xmlreadersettings)
- D13: [partial UTF-8 JSON and parser state](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.utf8jsonreader.-ctor?view=net-8.0)
- D14: [JSON depth and options](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonreaderoptions)
- D15: [activity vs request timeout](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/timeouts)
- D16: [request deadline and cancellation](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts?view=aspnetcore-10.0)
- D17: [SOAP 1.1 HTTP binding section 6.1.1](https://www.w3.org/TR/soap11/)
- D18: [SOAP 1.2 action media parameter](https://www.w3.org/TR/soap12-part2/)
- D19: [outbound version, policy, handler options](https://learn.microsoft.com/aspnet/core/fundamentals/servers/yarp/http-client-config)
- D20: [diagnostic providers](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/diagnosing-yarp-issues?view=aspnetcore-9.0)

## Evidence quality
Source inspection is evidence of code paths, not execution; docs establish described contracts, not observed behavior. Recommendations and synthetic numeric scenarios are explicitly proposed. No installation, build, benchmark, test, traffic capture, independent security audit, or human review. Existing-extension coverage bounded to accepted A4 catalog; no universal absence claim. No exhaustive semantic comparison, direct inspection of all .NET transport internals, full SOAP binding/MTOM interop or parser implementation. Documentation links retrieved via public search; pinned YARP paths verified by connector; predecessor links verified by fetch; remaining cross-references checked structurally. SVGs generated with fixed geometry and inspected structurally; independent visual rendering not performed.
