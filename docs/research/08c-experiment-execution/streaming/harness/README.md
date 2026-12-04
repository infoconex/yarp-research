# Streaming lab implementation — in progress, no execution entry point

Candidate library code and immutable inputs, not a complete runnable experiment. No restore, compile, container build, qualification or science performed. Repository-only implementation while the central reservation is suspended. Do not run any part on a workstation. No executable entrypoint, Compose service or CI workflow in this increment.

- inputs.json projects accepted exact archive hashes, pinned lanes and resource ceilings.
- StreamingLab.csproj declares separate stable package/source-built development references, common target framework and locked-restore intent. Actual graph, installed frameworks, product source provenance and loaded identity still needed. No lockfile generated.
- BoundedStreams.cs supplies bounded capture, cap wrapper, exact replay and streaming digest primitives; caller must enforce single ownership, cancellation and trace semantics.
- Admission.cs supplies effective early Kestrel cap and final synthetic role equality; ingress identity and routing order remain unwired.
- fixtures/ and FixtureRecipes.cs define all 46 S02 byte recipes and all 66 accepted cells; no HTTP split or parser outcomes observed.
- JsonAuthority.cs and XmlAuthority.cs implement candidate bounded synthetic authority readers. XML uses DTD-prohibited, resolver-null XmlReader and a conservative lexical byte guard. XML is deliberately limited to the synthetic SOAP element shape, not general SOAP interoperability. XML exact-boundary read-ahead, incomplete-token rejection, BOM/declaration behavior and full live async reader behavior require explicit qualification. JSON partial state and exact token boundary require verification.
- Classification.cs joins bounded prefix read and parse under a combined two-second deadline and checks synthetic SOAP action consistency. Content-Type charset versus detected XML encoding is not yet independently enforced; must be corrected before readiness.

Full streaming sink validation/ledger, configured routes, TLS/framing, large fixtures, raw transports, fault gates, generator, controller, preparation, marker/isolation/evidence and scheduler remain incomplete. No scientific threshold or schedule changed. No new reservation requested.
