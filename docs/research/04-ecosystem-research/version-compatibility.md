# Version compatibility

Baseline YARP stable 2.3.0 (2025-02-27). Source commit vs NuGet metadata vs runtime support are separate; no dependency restore/build conducted. [Microsoft lifecycle](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) and Activity 1 govern supported runtimes; favor .NET 10 LTS for new work and verify at adoption. Older targets may run on newer hosts but are not evidence of supported combinations.

| ID | Version | YARP | Target assets / source |
| --- | --- | --- | --- |
| P01 | 0.4.1 | 2.3.0 | net10.0 |
| P02 | 2.3.0.30 observed | 2.3.0 | net8.0;net9.0 |
| P03 | 3.0.0-preview.1; stable 2.3.0 | 2.3.0 | net10.0 preview |
| P04 | WIP | 2.0.0 | net7.0 |
| P05 | 17.0.0 observed | source central reference; package >=2.3.0 | net10.0 observed package |
| P06 | 11.0.1 | >=2.3.0 | net8.0;net9.0;net10.0;net11.0 |
| P07 | upstream main sample | main; stable deployment version not established | unknown |
| P08 | 4.3.1 metadata; 4.3.3 discovery lead | 4.3.1 >=2.3.0 | not verified |
| P09 | 2.3.0 | 2.3.0 release | not verified |
| P10 | source 1.0.0; release 1.0.2 | net9:2.2.0; net10:2.3.0 | net9.0;net10.0 |
| P11 | source snapshot | 2.3.0 | net10.0 |
| P12 | 1.25.2 | 2.3.0 | net10.0 |
| P13 | source snapshot | 1.1.1 dashboard | net6.0;net7.0;net8.0 |
| P14 | 1.0.4 | 2.3.0 | net6.0;net7.0;net8.0;net9.0;net10.0 |
| P15 | 4.0.1 | 2.3.0 | net10.0 |
| P16 | source snapshot | not verified | net7.0 |
| P17 | source snapshot | not verified | not verified |

Do not force transitive package upgrades without testing. Exact stable tag source versus current main must be reconciled before adoption. ReverseProxy.Store 3 preview and released 2.x are different architectural baselines.

## Final version reconciliation

- P18: v2.15.0 release; main snapshot; 2.3.0 main; net11.0 main.
- P19: 8.2.0; 2.3.0; net8.0.
- P20: 2.0.1; 2.0.1; net6.0;net7.0.
- P21: PoC; 1.0.0; net6.0.
- P22: 3.2.20 package; older YARP sample; 2.1.0 sample; net8.0 sample; net8/9/10 package.
- P23: 0.1.4 GitHub release; main snapshot; 2.2.0 main; net8.0.
- P03 stable 2.3.0 tag resolves to 4e8a097c3969e15440ec227cf48b8b5bf96a1374; core net9.0/YARP 2.3.0. InStoreConfigProvider uses mutable store + token reload, not 3.0 preview revisions. Preview .NET 10 is a different baseline.
- P10 v1.0.2 tag resolves to ca49a8a4e1bfc2b8b46c7d7bd9fd21d578e28798, project metadata says 1.0.0; published NuGet lookup unavailable; do not assume identical artifacts.
- P12 v1.25.2 tag matches inspected 861fed5f765f439b68a86b0fff679db717dc1928.
- P05 17.0.0 explicit NuGet page lists net10.0 and Nov 18 2026; older gallery snapshots may show 13.6.1. Pinned source default container is mcr.microsoft.com/dotnet/nightly/yarp:2.3-preview.
- P06 source exists in dotnet/extensions at c209c80ca2acafdb8dfa417c3e1e55b902d32986; package build linkage not verified. P16/P17 updated source findings in inventory. Use data/version-compatibility.csv as controlling current matrix; earlier table is the initial screen. No compatibility tests run.
