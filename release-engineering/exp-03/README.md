# EXP-03 — Package identity and compatibility

Build the pinned development source under a distinct example package ID and test a consumer. The consumer includes a library compiled against official YARP 2.3.0.

The experiment runs on Linux x64 with the upstream SDK pin. It records assembly identities and whether the old consumer loads against the new assembly. Successful loading covers only the tested API. No public publication or signing equivalence is implied.

Run `bash release-engineering/exp-03/run-compatibility.sh` in a disposable Linux environment with Git, Python 3 and access to upstream SDK and NuGet feeds. CI uses a 30-minute limit.
