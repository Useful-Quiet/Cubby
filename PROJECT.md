# Cubby — current project context

## Current checkpoint — 2026-12-16 Central
- Published and last owner-confirmed installed version: **0.5.7** ([release](https://github.com/Useful-Quiet/Cubby/releases/tag/v0.5.7)). No open candidate recorded; migration and step 17 closed in shared [MIGRATION.md](https://github.com/Useful-Quiet/Standards/blob/main/MIGRATION.md).
- Owner confirmed real 0.5.6 → 0.5.7 update, displayed version, retention of settings, Cubbies, shortcuts and recovery records, and subsequent latest check. Owner-reported Windows evidence.
- Candidate [49942692480](https://github.com/Useful-Quiet/Cubby/actions/runs/49942692480): 216 checks, compilation, verified package/upload and guarded tag reservation at source 1fe014985f9b627320ad0a184bc6cb5751326510; [promotion 49943537013](https://github.com/Useful-Quiet/Cubby/actions/runs/49943537013) succeeded without rebuild. Exact ZIP and checksum asset digests in [archived validation](docs/validation/migration-through-0.5.7.md).
- No next feature approved in this repository's current record. Review open [issues](https://github.com/Useful-Quiet/Cubby/issues) and [ROADMAP.md](ROADMAP.md); confirm scope before implementation. Verify live source, release and outstanding candidate before work.

## Product and preserved decisions
Windows desktop folders derived from Prysm Folder by Peteboii, MIT. Preserve both copyright notices and upstream attribution (README, LICENSE, NOTICE). Managed shortcuts, independent tile/grid controls, custom/category artwork, manual verified updater, version indicator and Move to Desktop.
- Shortcut preservation is critical: prove independent copies and persistence before consuming originals; preserve conflicting files and backups. Removing entries differs from deleting targets. Uninstall recovery must verify restoration before cleanup.
- Solid appearance only; dormant glass remains disabled until approved light/dark wallpaper and rendering validation. Preserve prior glass preference and other settings. Matte Olive/Sage/Ochre/Rust/Sand category artwork; runtime follows Windows palettes. Do not recolor or invent color values.
- .NET Framework WinForms; preserve native desktop and data/recovery behavior. See README for data/installation/recovery contracts.

## Release and validation
Follow shared [AGENTS.md](https://github.com/Useful-Quiet/Standards/blob/main/AGENTS.md), [RELEASE.md](https://github.com/Useful-Quiet/Standards/blob/main/RELEASE.md), and local .github/PROMOTION.md. Candidate-only release request or manual dispatch; compile/check/package, upload immutable ZIP + SHA256SUMS.txt, reserve exact lightweight tag at unchanged main HEAD. Explicit owner acceptance before separate promotion of the same artifact. Verify repository ID 1495425085 and authorized original/canonical paths, HTTPS, package digests/size/executable version, safe staging, source manifest and both assets. No new credentials, overwritten tags/releases or builds for documentation. 0.5.5 HTTP 403 recovery: verified manual 0.5.6 upgrade without uninstalling; apply required headers per actual request. No claim of successful 0.5.5 auto-update.

Historical migration, candidate and promotion details: [validation archive](docs/validation/migration-through-0.5.7.md). Version history: [CHANGELOG.md](CHANGELOG.md). Machine-readable checkpoint: [STATUS.json](STATUS.json).
