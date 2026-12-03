# Preliminary sustainability assessment

![Assessment summary](assets/sustainability-summary.svg)

| Discipline | Initial finding | Assessment |
| --- | --- | --- |
| .NET | Newer runtime targets | Positive |
| Architecture | Extensible library, established codebase; detailed review deferred | Positive, provisional |
| Open-source maintenance | Declining commit activity | Concern |
| Networking | Recent HTTP/TLS maintenance | Positive |
| Security | Published policy and MSRC process | Positive; actual response history pending |
| Infrastructure | Cross-platform build configuration | Positive |
| Kubernetes | Recent controller recovery work | Positive |
| SRE/operations | Extended GA release gap | Concern |
| Performance | Regression results not evaluated | Unverified |
| Governance | No confirmed next release date | Concern |

Public evidence supports active maintenance and meaningful development. It does not establish long-term staffing, funding or release commitments. Product maturity, reduced resources, work shifting to .NET, and undisclosed priorities are competing explanations; no internal plans inferred.

Continue research, especially dependency on future upstream releases. Do not make an unconditional production commitment. Production suitability for any specific workload remains unvalidated. Final review and owner acceptance pending.

## Increment 2 interpretation

The October 26 maintenance statement ([#3064](https://github.com/dotnet/yarp/issues/3064#issuecomment-6422157133)) explicitly identifies core maturity and team capacity/competing priorities. Continued maintenance is supported by that statement and recent merged work; it is not a formal designation of maintenance-only mode. Selective development continues.

The CODEOWNERS change from two named reviewers to one, seven selected merges by the same code owner, and reduced issue/PR throughput elevate continuity and release-delivery risks. Other member approval and successful nonmember-associated contributions are counterevidence to total dependence on one engineer. Do not equate organization association with employer or staffing. Recommendation remains conditional continuation of research; not production authorization.
