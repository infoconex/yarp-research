# EXP-04 results

The [CI run](https://github.com/infoconex/yarp-research/actions/runs/51221351682) built the pinned source, created `Infoconex.Yarp.ReverseProxy` `3.0.0-community.1`, and ran an ASP.NET Core host using the generated package.

- Assembly version reported `3.0.0.0` and informational version `3.0.0-community.1`.
- The host forwarded `/api/hello` to a loopback backend and received the expected response.
- An unmatched path returned HTTP 404.
- The PE strong-name signed flag was true. Cryptographic publisher signature verification was not performed.

The build explicitly overrides version metadata. The assembly still carries the Microsoft public key token. Review signing, publisher identity and licensing before distributing a package. The test covers a minimal HTTP route and one backend. No public package was released.
