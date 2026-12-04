# Kestrel source-bound parser attribution

Pinned v10.0.15 source inspected, not executed:

- [KestrelTrace.BadRequests.cs](https://github.com/dotnet/aspnetcore/blob/v10.0.15/src/Servers/Kestrel/Core/src/Internal/Infrastructure/KestrelTrace.BadRequests.cs), blob 3f32af7a47f20f40faf388795363c4ff4c7eb654: structured ConnectionBadRequest (17), minimum data rates (27,28).
- [KestrelTrace.Http2.cs](https://github.com/dotnet/aspnetcore/blob/v10.0.15/src/Servers/Kestrel/Core/src/Internal/Infrastructure/KestrelTrace.Http2.cs), blob e6d75c62ba0ab6cbbd1c77290fd353773b95329f: connection error (29), stream error (30), HPACK decoding error (31).
- [HttpProtocol.cs](https://github.com/dotnet/aspnetcore/blob/v10.0.15/src/Servers/Kestrel/Core/src/Internal/Http/HttpProtocol.cs), blob 9d65db8f00e0a113e70d91977103e34e33d93e61: bad request state logs connection rejection.
- [Http2Stream.cs](https://github.com/dotnet/aspnetcore/blob/v10.0.15/src/Servers/Kestrel/Core/src/Internal/Http2/Http2Stream.cs), blob 872cf980234471f73c05c0dd9c1eb217f90311fc: too many/few body bytes produce protocol errors.

Connection middleware records generated connection ID and numeric peer port on open/close, raw client records its local port. Exact unique port-to-ID association in an isolated single-fault trial is required; no inference from generic HTTP 400 or missing middleware events. Structured provider retains only allowlisted event names/IDs, never messages or exception strings. Provider and transport association still require actual qualification; ambiguous association must be INCONCLUSIVE.
