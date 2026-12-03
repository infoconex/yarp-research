# Baseline and platform support

Assessment date 2026-12-03. Approved [specification](../../coordination/prompts/7a.md), [coordination rules](../../coordination/coordination-rules.md), [visualization guidelines](../../visualization-guidelines.md). Research snapshot a9584308a97ce182ff1b3f679745a256d0301139. Four closure commits compared with this HEAD: all ancestors, behind=0, ahead respectively 17, 7, 6, 3. Read closure READMEs and required A2/A4 detailed records at accepted revisions; coordination consolidation and validation register govern unresolved claims. Research-plan review focused on relevant approved scope.

| Predecessor | Accepted closure |
|---|---|
| A1 | d381a24b9526a84fb214ee0521f0366f91697c4f |
| A2 | 860ede3620db68487221723edb0b066632a65d65 |
| A3 | 13bd620f9be3c1e50ec1027f38d7ec28549b37cb |
| A4 | 4228747866d21e018e7f20a396595ae4ccd3ffea |

Upstream releases API (five latest) lists v2.3.0 (2025-02-27) first, no 3.0 release. Main ref remains 6ec4b30efe64088fc6861da0f27e5e69addc8221. Directly retrieved TFMs.props at both stable 4154b6d1eaa0712597e3482f817b400b55268cae and main: stable release net6/7/8, main net10. Stable executable project targets net8/9 and declares win/linux x64/arm64 RIDs, not an assertion all corresponding images exist. Stable package support and runtime lifecycle are distinct. A2 inspected core framework reference and version-sensitive middleware; A4 identified nightly Aspire image and nonshipping Kubernetes toolkit. No source build or package restore.

## Runtime and OS

Official lifecycle [E01] shows .NET 8 and 9 support ended November 10, 2026; 6 and 7 earlier. .NET 10 LTS and 11 STS active through November 14, 2028 in the observed table. The lifecycle page lists 10.0.15 while a download page returned 10.0.11; do not freeze a patch number based on inconsistent snapshots. Resolve serviced artifact at adoption. A net8 library asset may be consumable by a net10 host; that is not an explicit verified support matrix or tested combination. .NET 11 is a secondary compatibility candidate; main 3.0 source is development-only. Verify support policy, package dependency resolution, private-reflection integration, TLS, GC and middleware behaviors for the exact host. Framework-dependent images use ASP.NET runtime (not just base .NET runtime); self-contained artifacts must be rebuilt to service embedded runtime. Pin digest and record SBOM, rebuild on patches. SDK images are build-stage only.

Linux candidate mcr.microsoft.com/dotnet/aspnet:10.0 (Ubuntu 24.04 default; .NET 10 Debian tags discontinued); compare chiseled/Alpine variants only after globalization, ICU, time zone, DNS, native dependencies, diagnostics and crypto validation. Non-root and read-only filesystems where compatible. Windows Nano Server 2022 and 2025 ASP.NET images are documented; Server Core variant candidate only with explicit tag verification and OS dependency need. Nano Server has reduced APIs. Process-isolated Windows containers require compatible node/kernel and image versions; match LTSC2022 to Windows Server 2022 and verify exact matrix. Kubernetes Windows support is process isolation, not Hyper-V container isolation. Do not infer COM, .NET Framework, IIS modules, Windows integrated auth or filesystem encryption compatibility from YARP support. Linux proxy can reach Windows backends over HTTP independently of OS. Replacing Windows-only host middleware is outside scope. Confirm arm64 image/host support separately; x64 is illustrative.

## Platform observations

| Platform | Documented foundation | Conditions |
|---|---|---|
| Self-managed Linux Kubernetes | Deployments, Services, HPA, PDB, probes, spread | Operator owns control plane, CNI, upgrades, DNS, ingress and security; version-pin all features |
| Mixed Windows/Linux Kubernetes | Linux control plane; Windows workload nodes | OS selectors, taints, matching image, Windows-specific runtime/CNI/security differences; no assumption of Linux-equivalent enforcement |
| Managed Azure AKS | Managed control plane, node pools, zones where available, autoscaling | Region/version/SKU quota; Windows 2019 support ended March 1 2026; Windows NPM support ended September 30 2026; verify supported CNI/policy (Calico candidate) |
| Azure Local AKS | Arc-managed Kubernetes on local VMs; 23H2+; Azure Linux 3.0 images since 2507 | Version 2610 lists 1.32.10/11, 1.33.6/7, 1.34.3/4; inclusion is not guarantee of current lifecycle; query supported versions for exact release/location |
| Azure Local Windows | Feature opt-in from 2509, Windows VHD download | 2019 SKU support ended March 2026 per release notes, despite older generic tables; investigate 2022 pool; gMSA unsupported on 23H2/24H2 per feature docs, no assumption of newer support; disabled feature can block upgrades |
| VM/service or container host without Kubernetes | ASP.NET host on supported OS | External HA, service supervisor, health-aware LB, restart/patch/drain automation owned by operator |

Azure Local release-specific notices override stale generic comparison table. Its management appliance, Arc Resource Bridge, Azure identity and cloud management dependencies differ from managed AKS. Semi-connected operation can preserve established local data path and some scaling, but cloud-driven updates, policy, IP pool changes and telemetry may be impaired. Beyond 30 days disconnected is unsupported; not a claim that data traffic stops exactly then. Azure Local versions not updated within six months are unsupported per policy. Verify exact service limits and disconnected operation against release-specific docs and vendor before commitments. Local registry mirror, local DNS, local secrets and telemetry buffer are candidates, not claims of complete offline support.

Azure Local availability sets provide weak VM anti-affinity; physical placement can temporarily converge during maintenance/capacity shortage. Kubernetes hostname spread only distinguishes worker VMs. Map VMs to physical servers, racks, power and switch domains; independently assess control-plane quorum. Do not equate two rack zones with surviving quorum. Managed AKS zone availability depends on region/SKU. Platform capability matrix is documented, not laboratory-verified. See [evidence](evidence.md) and [CSV](data/platform-support.csv).
