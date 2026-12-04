# Research visualization guidelines

Use Markdown for reports, standalone SVG for technical diagrams and analytical charts, and CSV for supporting quantitative data. Store graphics in each activity's assets/ directory, data in data/, and reference SVGs using relative Markdown image links.

- Make SVGs self-contained: no scripts, external fonts, remote resources or rendering dependencies. Use a viewBox, explicit readable colors/background, descriptive title and desc, and readable labels.
- Verify numbers, date ranges, units, legends, axes and calculations against evidence before committing. Distinguish measured data, assumptions and hypothetical scenarios.
- Use GitHub-compatible image references, meaningful alt text, and link supporting data and evidence. Provide accessible text or tables for critical findings.
- Technical diagrams should identify components, boundaries, traffic direction and relevant failure states. Prefer separate diagrams where clarity requires it.
- Maintain the current SVG source in version control. When evidence changes, correct or replace data, charts and narrative together. Remove superseded or redundant graphics when Git history is sufficient; preserve underlying evidence, counting rules and inputs needed for reproducibility or significant conclusions. Routine visual corrections need no separate approval or duplicate correction record. Material changes to accepted conclusions require renewed owner acceptance under the [continuous improvement policy](coordination/coordination-rules.md#continuous-improvement-and-correction). Avoid AI-generated images for technical evidence.
- Check readability in light and dark viewing environments; use explicit high-contrast canvas/text colors.
- Interactive chat controls are not report assets. Record decisions and approval status as text. Do not imply that a static graphic provides interactive behavior.
- Preserve source links, version/commit identifiers and snapshot dates. For analytical charts, preserve the data and counting rules; regeneration automation can be considered separately if needed.

Approved 2026-12-03 for project-wide research documentation. No product development or CI automation is implied.
