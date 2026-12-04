# Retained image and engine storage inventory

Owner-supplied read-only Docker CLI output; central grant active at 2500f160414b1255bb0df1b8bff3637bd4225f53. No independent live inspection.

Foundation image tag yarp-8a-2-foundation:local resolves to sha256:332a32d7a3dee1c0d94e0f70fa90dd77702a509957c2be4d2f43de847407383c, linux/amd64. Availability and architecture established, not full provenance. Accepted 8A.2 [review](https://github.com/infoconex/yarp-research/blob/50a192796847bdec0e285cc2d1be0f74cebdd802/docs/research/08a-upstream-validation/experiments/cluster-reassignment/execution/20261204T042136569Z-5dc92506/review.md) records a different, derived package image sha256:81f8b7657ad83fc20057dbbf1212d5313c2f5ef65d6e5a4c01117603ec6ceb39; do not equate the foundation with the package image or infer foundation hash verification.

| Docker system df category | Total | Active | Size | Reclaimable |
|---|---:|---:|---|---|
| Images | 11 | 5 | 1.807GB | 226.1MB (12%) |
| Containers | 13 | 0 | 360.4kB | 360.4kB (100%) |
| Local Volumes | 11 | 5 | 12.6GB | 11.99GB (95%) |
| Build Cache | 267 | 0 | 3.392GB | 2.587GB |

Units preserved as reported; no summation of potentially overlapping storage categories. Reclaimable is not permission to prune. Five images/volumes referenced by containers do not imply running containers. Physical backing free 587650142208 bytes in initial preflight; system df measures Docker usage, not actual Linux filesystem free space. Need review stopped Compose project inventory (one project previously reported), then capped, offline, read-only archive verification and filesystem free-space measurement. Avoid starting prior projects or touching their state. Latest idle memory baseline favorable but narrow; repeat resource check immediately before any helper. No preparation or qualification until gate review. No volumes, containers, images or caches deleted; all historical evidence preserved.
