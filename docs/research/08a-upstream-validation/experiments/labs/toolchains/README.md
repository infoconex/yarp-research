# Historical lane inputs (local only)

Do not download or install historical SDKs as part of the generic smoke. Each future approved amendment must verify availability and provenance. Use exact Microsoft release/build archives and independently published SHA-512 from trusted metadata; for historical CI builds verify the actual official feed and checksum provenance, not a hash invented from an untrusted download. See https://learn.microsoft.com/dotnet/core/tools/dotnet-install-script and https://learn.microsoft.com/dotnet/core/install/linux-scripted-manual. If authentic artifacts/checksums cannot be obtained, mark that lane BLOCKED; no substitutions.

For each lane create a separate local directory (e.g. toolchains/S-unit) with exact SDK archive, ASP.NET Core runtime archive (contains both shared frameworks), and lock.json:
```json
{"lane":"S-unit","archives":[{"kind":"sdk","version":"10.0.100-preview.3.25125.5","file":"dotnet-sdk-10.0.100-preview.3.25125.5-linux-x64.tar.gz","source":"https://...","checksum_source":"https://...","sha512":"<128 verified hex characters>"},{"kind":"aspnetcore-runtime","version":"8.0.11","file":"aspnetcore-runtime-8.0.11-linux-x64.tar.gz","source":"https://...","checksum_source":"https://...","sha512":"<128 verified hex characters>"}]}
```
The template is deliberately not executable with placeholders. Review all provenance before use. Versions in ../versions.json are controlling. The installer checks archive identity, exact SDK and both runtime inventories; actual framework binding, native dependencies, selected product DLL and restore graph still require experiment-specific qualification. Preserve lane image ID/digest, lock, inventory and binary SHA-256 in evidence. Never upload archives, key rings or large binaries.

