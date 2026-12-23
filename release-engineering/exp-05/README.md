# EXP-05 — Container release candidate

Build a locally named NuGet package from the pinned upstream source, publish a sample proxy host and build a Linux container image. CI starts a temporary backend and checks HTTP forwarding through the container.

Run `bash release-engineering/exp-05/run-container.sh` on Linux with Docker, Git, Python 3, curl and access to upstream feeds and Microsoft Container Registry.

The image and packages remain on the ephemeral runner. The job records hashes and the resolved base-image digest in its log. It does not push to a registry. The sample is a qualification fixture with a single route.
