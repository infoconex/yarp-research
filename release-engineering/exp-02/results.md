# EXP-02 results

## Outcome

The pinned upstream development snapshot built and packed on Linux x64. Both scoped .NET 10 test projects completed successfully.

| Check | Result |
|---|---|
| Upstream commit | `5debb6f658cd209b36f5d39db15473644c04fea7` |
| Core package | `Yarp.ReverseProxy` `3.0.0-dev`, with `lib/net10.0/Yarp.ReverseProxy.dll` |
| Unit tests | 2,007 passed, 0 failed, 0 skipped |
| Functional tests | 270 passed, 0 failed, 2 skipped |
| Source changes | No tracked changes |

[CI run and logs](https://github.com/infoconex/yarp-research/actions/runs/51220197945) contain the build output, package hash and test summaries. The skipped tests require Windows HTTP.sys and a manually installed IIS Express certificate, respectively.

## Implications

The current source can produce a .NET 10 library package under the upstream package identity. The generated version was `3.0.0-dev`. The build used the upstream .NET 12 alpha SDK pin. The resulting package has not been published. The SDK pin and package feeds may change availability.

## Limitations

The test commands built the test projects in Debug while the package used Release. Windows, other runtimes, signature verification, binary compatibility, dependency security and reproducibility were not evaluated. The tests were run against source project references. They did not exercise the generated package as a consumer dependency.

## Next experiment

Evaluate a distinct community package identity and a consumer's ability to load the resulting assembly, including a consumer compiled against the stable package. No publication is authorized.
