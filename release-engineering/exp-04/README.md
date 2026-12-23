# EXP-04 — Package forwarding and version metadata

Build the pinned source with explicit assembly version metadata, package it with a separate example package ID, and run a local HTTP forwarding smoke test using the package as the only YARP dependency.

The CI job uses ephemeral loopback listeners and a temporary package feed. It records assembly identity and the strong-name flag. It does not verify a publisher signature. No package is published.

Run `bash release-engineering/exp-04/run-forwarding.sh` on a disposable Linux host with Git, Python 3 and access to the upstream SDK and NuGet feeds.
