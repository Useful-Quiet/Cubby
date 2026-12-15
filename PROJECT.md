# Cubby — current project context

GitHub is the persistent source of truth. Start each cycle with [AGENTS.md](AGENTS.md) and the [shared instructions](https://github.com/Useful-Quiet/Standards/blob/main/AGENTS.md); retrieve other guidance and source selectively. Maintain this document and CHANGELOG.md with each cycle. Do not store chat transcripts or personal data.

## Verified state — 2026-12-15

| Item | Evidence / status |
| --- | --- |
| Application source | 0.5.4; assembly/file version 0.5.4.0 in Cubby.cs. Application baseline: [5a7f3c1](https://github.com/dlee0864/Cubby/commit/5a7f3c10eccbde00c23bcb5c15f20ae3956f336c). Subsequent framework integration is documentation only. |
| Published release | [v0.5.4](https://github.com/dlee0864/Cubby/releases/tag/v0.5.4), published 2026-12-15 UTC; ZIP and SHA256SUMS.txt verified present. |
| Compilation and automated checks | [Actions run 49441139204](https://github.com/dlee0864/Cubby/actions/runs/49441139204) succeeded at the application baseline. Logs confirm compilation, 36 shortcut/recovery checks and 131 folder checks (167 total); packaging and release jobs succeeded. No new build/tests were run for this documentation audit. |
| Installed version | Not verified. A published release does not establish an installed version. |
| Owner acceptance | David confirmed on 2026-12-15 that 0.5.4 has not yet been tested. Installed appearance, settings preservation and normal Windows/Explorer behavior remain pending. |

Release ZIP SHA-256: `b7535d2acc9ad58ccf8c431bfbdb42e08c1dfd1f0d69a9daa8d7ea794f626cd9`.
Published history includes 0.1.0, 0.2.0, 0.3.0, 0.5.3 and 0.5.4. Intermediate changelog versions describe development stages, not necessarily separate published releases. The 0.5.3 ZIP digest remains unchanged from its original publication.

## Product and preserved decisions

Windows 11 desktop app folders derived from Prysm Folder by Peteboii (MIT). Preserve both Peteboii and David Lee copyright notices, upstream attribution and compatibility. [README.md](README.md) contains installation/data/recovery/update contracts; [CHANGELOG.md](CHANGELOG.md) contains feature history; [NOTICE.md](NOTICE.md) records provenance (supplied upstream source identified as 1.3.3; exact upstream commit not established).

- Managed shortcuts, verified desktop drag/move and restoration, durable deletion recovery, per-folder resizing, independent tile/grid controls, embedded custom/category artwork, manual verified updates, running-version indicator and Move to Desktop remain in scope.
- Shortcut preservation is critical: verify independent copies and persisted state before consuming desktop originals; retain backups and conflicting files. Removing a folder entry is distinct from deleting its target. Uninstall restoration must verify success before cleanup.
- 0.5.4 temporarily supports solid appearance only. `Theme.GlassAvailable = false` gates the retained glass renderer. `Settings.ResolveGlass` writes Glass=0 and retains an existing previous choice once in GlassBeforeSolidMigration. Other preferences are not reset. Do not re-enable glass without approval and light/dark wallpaper validation.
- Approved category artwork uses matte Deep Olive with Sage, Ochre, Rust and Sand. Preserve assets and verify their exact colors before reuse. Runtime UI still follows Windows light/dark palettes with its existing blue accent; the shared brand palette is not authorization to recolor existing UI.
- Preserve updater repository `dlee0864/Cubby`, public release URLs, settings/data locations and recovery contracts. Useful Quiet framework adoption does not transfer the repository.

## Development and release contract

Read [.github/workflows/build.yml](.github/workflows/build.yml) before preparing a candidate. Group related changes; ordinary source/documentation commits do not trigger builds. Choose one explicit trigger per candidate:
- Prefer manual dispatch with publish=false for acceptance candidates.
- Changing .github/release-request.txt on main explicitly builds and can publish automatically after successful compilation/tests. Manual publish=true on main can also publish. Tags alone do not trigger this Cubby workflow.
- Never combine request, dispatch and tag triggers. Documentation-only changes must not touch release requests, application versions or tags.
- Existing releases/assets must remain intact. Keep genuine failure reporting; do not suppress failed steps. Normal notification settings were not changed by this audit.
- Builds are unsigned. Automated checks use isolated fixtures; they do not replace installed Windows/Explorer acceptance.

Known workflow limitations: stable publishing is gated by build success, not a separate owner-acceptance approval; enforce acceptance before using a publishing trigger. Release notes are currently hard-coded for 0.5.4; make them version-specific in the next approved application development cycle before publishing another version. These gaps are recorded, not changed by this documentation-only integration.

## Next work

Complete the existing 0.5.4 acceptance cycle: install/update, confirm the displayed version, solid readability on light/dark backgrounds, saved settings, folder/menu behavior, tile/grid/icon quality and shortcut/recovery behavior using safe test shortcuts. Record observations and any regressions separately from automated results. No new feature or application change is approved by framework integration.
