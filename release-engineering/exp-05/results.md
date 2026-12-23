# EXP-05 results

The [Linux CI run](https://github.com/infoconex/yarp-research/actions/runs/51221861339) built the sample host from the separately named NuGet package and created a local container. The health check and HTTP forwarding smoke test passed.

- Upstream source `5debb6f658cd209b36f5d39db15473644c04fea7`
- Base image `mcr.microsoft.com/dotnet/aspnet@sha256:48d998547a4ababd526e52f9d11420393ca8671648025978813ec7f46feae8b4`
- Local image ID `sha256:4ab1d2d9a4ad22ee85e3b995fac94e044f42d2d211cdfd136c6ff8a0107c1734`
- Package SHA-256 `8643fc552d1f52eaf315dc4fa95209efa920c265d427a47bbcde1c1f5f165e0a`
- Forwarded response `backend:/api/hello`

The build resolved the base image tag to a digest and built against that digest. The job removed its local image and temporary files. The image ID is a local image identifier, not a registry manifest digest.

This test covers one Linux container, one route and one backend. Image scanning, signing, multi-architecture builds, production configuration and registry publication remain untested. No package or image was pushed.
