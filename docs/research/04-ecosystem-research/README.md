# Activity 4 — Existing YARP Ecosystem and Extensions

**Status: Research complete at bounded screening depth — awaiting final owner acceptance.** 2026-12-03. Owner approved proposed methodology and artifact structure ("Use all your recommendations") and continuation through authorized research. No adoption or production authorization. Upstream [main baseline](https://github.com/dotnet/yarp/tree/6ec4b30efe64088fc6861da0f27e5e69addc8221); stable YARP 2.3.0; Activity 1 closure d381a24b9526a84fb214ee0521f0366f91697c4f.

## Executive summary

23 cataloged projects/integrations, 10 management-related candidates (depth varies), 18 enterprise coverage entries, five adjacent technology products. Six candidates/comparators merit further management feasibility work: YA-RP-UI, ReverseProxy.Store (3 preview, not stable 2.x), ByProxy, YarpAdmin, FastGateway and Aneiang.Yarp. Avoid another generic configuration editor before evaluating reuse. Existing implementations demonstrate embedded editors, immutable revisions, transactional rollback, local commit-confirm, shared-counter policies, and master/worker snapshot acknowledgement. None inspected establishes all requirements for secure independently operated fleet management, validated revision activation, geographic failure isolation and coordinated local quota enforcement. No universal gap/market absence claim.

![Ecosystem landscape](assets/ecosystem-landscape.svg)

Use native YARP and ASP.NET Core extension seams first. P06 Microsoft service discovery source/tests corroborate resolver and forwarder factory integration. Aspire source defaults to nightly YARP container; pin deployment artifacts. Aneiang Redis limiter fails open; FastGateway limiter is local, and some worker updates restart runtimes. Existing session admission and policy integrations are not general concurrency budgets. Large-payload inspection, overload and geo-failover remain research/experiment questions.

Activities 2 and 3 formally closed; their accepted assessments reconciled. Prefer existing upstream contribution paths for correctness and diagnostics. No further activity initiated. See [recommendations and limitations](recommendations-and-limitations.md) for exact acceptance scope.

## Deliverables

- [methodology](methodology.md)
- [ecosystem landscape](ecosystem-landscape.md)
- [project catalog](project-catalog.md)
- [microsoft dotnet integrations](microsoft-dotnet-integrations.md)
- [management interface landscape](management-interface-landscape.md)
- [enterprise capability coverage](enterprise-capability-coverage.md)
- [version compatibility](version-compatibility.md)
- [licensing and dependencies](licensing-and-dependencies.md)
- [maintenance and sustainability](maintenance-and-sustainability.md)
- [adjacent technologies](adjacent-technologies.md)
- [reuse and contributions](reuse-and-contributions.md)
- [multidisciplinary review](multidisciplinary-review.md)
- [recommendations and limitations](recommendations-and-limitations.md)
- [evidence](evidence.md)

Structured [inventory](data/ecosystem-inventory.csv), [discovery log](data/discovery-log.csv), [maintenance](data/project-maintenance.csv), [versions](data/version-compatibility.csv), [management](data/management-capabilities.csv), [enterprise](data/enterprise-capabilities.csv), [licenses](data/licensing-and-dependencies.csv). Six self-contained SVG figures in assets/. Final CSVs and final follow-up tables supersede initial screening entries where revised.

## Acceptance gate

All approved artifact categories addressed, not an exhaustive census or security audit. Runtime compatibility, exact release-to-source mapping for some packages, deep component maintenance, license questions, full dependency review, and independent experiments remain unresolved. No independent tests or human expert review. No software installed or executed; no external repo changes. All writes restricted to this activity. Owner acceptance is required before recording formal closure; no Activity 5–8 work authorized here.
