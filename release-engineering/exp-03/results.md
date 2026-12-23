# EXP-03 results

## Outcome

The separate example package `Infoconex.Yarp.ReverseProxy` version `3.0.0-community.1` was built locally in CI. A .NET 10 host registered YARP services and successfully invoked a small library compiled against the official 2.3.0 package.

[Successful CI run](https://github.com/infoconex/yarp-research/actions/runs/51220948122)

## Findings

- Both assemblies reported the public key token `b03f5f7f11d50a3a`.
- Official assembly version was `2.3.0.0`. The locally built assembly reported `42.42.42.42`.
- The renamed NuGet package retained the `Yarp.ReverseProxy` assembly and namespaces.
- The tested legacy consumer constructed a `RouteConfig` successfully. Service registration also succeeded.
- The initial attempt failed because a global package ID override affected other projects. Applying the override only to a separate no-build, no-restore pack step succeeded. [Initial run](https://github.com/infoconex/yarp-research/actions/runs/51220787498)

## Limitations

The smoke test covers one API and registration. It does not establish general binary compatibility. A matching public key token does not establish a valid Microsoft signature or prove publisher authenticity. Cryptographic signature verification was not performed. The local assembly version is unsuitable for a public release without further investigation. No package was published.

## Next experiment

Evaluate release version metadata and exercise the generated package with an actual HTTP forwarding consumer. Preserve independent package identity and verify the resulting assembly metadata.
