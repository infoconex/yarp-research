# Activity 8A.1 — community package qualification review

**Disposition:** Qualification PASS; scientific execution remains paused pending owner disposition. This is not formal scientific results acceptance.

## Evidence and authorized revision

Run 20261204T021413793Z-d6d62740; checkout 6bbce6b2e3481aa355bb719c43849b3a4ea46169. Authorized implementation 0d9af6f9ccebe75b82c174b56e8148fcc4af6d07; comparison confirms only the authorization document was added before this run. Accepted specification f10f04cc715b5a4b0db77db598da924c522473db; accepted community revision 93d06245b93ca56cc6db8d7001a519b7eb83c7db. Additional attempt authorized in [additional-attempt-authorization.md](additional-attempt-authorization.md); consumed successfully. Prior failures and original NOT RUN artifacts retained.

Owner-provided ZIP yarp-8a-1-20261204T021413793Z-d6d62740.zip, 165456 bytes; SHA-256 695039bb7f84525eab18eb942b38dfe10e195e7fc3795012e92e7071f419e3a8 matched console. ZIP CRC clean. Independently recomputed 129/129 export and 86/86 container checksums, with complete coverage apart from respective checksum manifests. Raw archive retained by owner; no raw host logs or personal paths published. Both manifests record qualify mode, matching input fingerprints and run revision; runner status QUALIFIED_REVIEW_REQUIRED and EXACT_BINDINGS_AND_NAMED_CONTROLS_PASS. Both process exits 0; cleanup recorded no problem.

## Verified qualification

All five SDK/runtime archive hashes reported by preparation match the accepted repository input manifest. The runner reports successful rehash before offline qualification. Actual SDK version logs, native runtime identity reports, resolved dependency records and source acquisition/build logs reviewed.

| Lane | SDK | Target | Actual runtime | Product | Packages | Build seconds |
|---|---|---|---|---|---:|---:|
| S-unit | 10.0.100-preview.3.25125.5 | net8.0 | 8.0.11 | source-built 2.3.0 | 31 | 12.762 |
| M-unit | 12.0.100-alpha.1.26555.106 | net10.0 | 10.0.15 | source-built 3.0.0-dev | 39 | 12.807 |
| S-functional | 10.0.100 | net10.0 | 10.0.15 | released 2.3.0 net8 asset | 3 | 5.188 |
| M-functional | 12.0.100-alpha.1.26555.106 | net10.0 | 10.0.15 | same M-unit product | 4 | 3.131 |

Every build exited 0, zero compiler warnings and errors. Stable and main unit build logs report the required Git revisions before and after build (4154b6d1eaa0712597e3482f817b400b55268cae and 6ec4b30efe64088fc6861da0f27e5e69addc8221). All four identity files record the correct runtime version, core and ASP.NET shared framework paths, and product. Stable released product informational version includes the stable commit. Main product SHA-256 identical across unit and functional lanes: 4f0c1686abd3e659ddb46007439b172ff55874652fd4465e8db6913a1ca3a067. Stable unit product 043135f6bc876c96a306bda2da8945ee56b871e9d096669ea7a33dff229ba7e8; released stable product 9605717516fe01c60d2a32d5a891f8d253ac83b50fb2434f0db36151c7662ada.

Independently parsed all 14 native reports: seven named upstream control methods per lane, nine individual passing results per lane including all three parameterized same-state cases. VSTest TRX and MTP xUnit XML reports valid; no skipped or failed control result. All 90 scientific case rows remain NOT RUN; assertion results CSV contains header only.

Dependency inventory files match recorded lane graphs. SHA-256 fingerprints of exported inventories and resolved graph files (retain original ZIP and local qualified graph for revalidation):

| Lane | packages.json | resolved-graph.json |
|---|---|---|
| S-unit | 9a0ae6a4a3fd4cacc27aa2e3d9c11d372600749a706d0e45abfa2c960b262f98 | 377eaa1ec51db6b2bcc22fc77c5183f8d062bb0b9b836004d81bedf1ca0a0f8c |
| M-unit | 5686d07012264e501acaf63777fc9113e855e02034f6b6cc4948e680766b1705 | 9adb73497283a24a94a43817d4d58bcb4f933a32bf8cd0c482d4bd5106bba0c0 |
| S-functional | cd8e6e904c776acf14d1ae6510e74a1e44d2e288377939c35b8532654afe1b9e | 68b09f162ead61b38f19841f93cc9a8d471296764f292c87a7e52a68c6d6ebcc |
| M-functional | 73803d2b41f503f048f0f56b26d81e8194bc338d61d23a8789da962c852d42b3 | cd0e709427b5dfe48d21e394ad283a8c1d0da5352974c000491e86c0ae2765f5 |

## Resource and security review

Actual inspect records and cgroups verify 2 CPUs, 4294967296 bytes memory, no extra swap, 256 PIDs, nonroot 10001:10001, all capabilities dropped, no-new-privileges, not privileged, no published ports. Prepare connected bridge with state/evidence and read-only cache seed; runner network none with state/evidence only. Both image identities sha256:ec2192991a3f065695b98b6e531a2c2db9749a8d77f6fef10e4fbb1b98f1a5e7. Physical free bytes 592585719808 reported; container free bytes >1 TB. Preparation elapsed 306.662 s, runner completion 344.337 s, host cleanup wall 349.662 s. ZIP within 200 MiB cap. Zero OOM/kill events. Preparation memory peak 4295663616 bytes with 18792 max events; slight sampled peak above limit and reclaim pressure noted, cgroup limit remained enforced. Runner peak 213655552 bytes, no max events.

## Limitations and next gate

Independent review verifies exported records and checksums, not a separate execution or direct rehash of every unexported SDK/package binary. NuGet content hashes are restore-derived; signature-entry detection does not constitute independent cryptographic signature validation. Connected preparation uses approved trusted feed configuration, not network egress allowlisting. Functional identity checks establish load/binding, not functional scenario correctness. This successful qualification does not validate PH01–PH15 behavior or establish a product defect. Original test definitions, resource envelope and accepted limits unchanged. Do not purge qualified graph, cache, state or previous evidence. Any subsequent scientific execution must repeat preparation, graph comparison against retained qualified state, exact bindings and controls before cases, and halt on prerequisite mismatch. No additional automatic qualification retry. Recommend owner review of this disposition and explicit authorization to proceed with the original scientific package in a separate bounded execution; do not start scientific execution on the qualification-only authorization. Formal acceptance of results remains separate; no upstream submission or implementation change authorized.
