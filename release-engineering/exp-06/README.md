# EXP-06 — Release candidate automation

Build a candidate from an immutable upstream commit, run the source tests, package under the example community identity, build a local container and verify HTTP forwarding. The output directory contains the NuGet package and a JSON manifest. The container remains in the local Docker image store.

Run on a disposable Linux host with Git, Docker, Python 3, curl, and access to upstream SDK and NuGet feeds.

```bash
OUTPUT_DIR=/tmp/yarp-candidate-1 bash release-engineering/exp-06/build-candidate.sh
```

The defaults use the tested YARP 3.0 development revision and `3.0.0-community.1`. Set `UPSTREAM_COMMIT` to a full upstream commit SHA and `CANDIDATE_VERSION` to a matching `3.0.0-community.N` version. The script checks the upstream version prefix. It refuses a nonempty output directory.

CI runs the same process on changes to this experiment. A manual workflow entry point is also defined for use when the workflow is present on the default branch. CI prints the manifest and discards the temporary runner. Publishing to NuGet or a registry is deliberately absent. The package retains the upstream assembly name and public key token. Publisher signing and support policy require separate review.
