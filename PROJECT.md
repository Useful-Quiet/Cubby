# Cubby — current project context

GitHub is the persistent source of truth. Start each cycle with [AGENTS.md](AGENTS.md) and the [shared instructions](https://github.com/Useful-Quiet/Standards/blob/main/AGENTS.md); retrieve other guidance and source selectively. Maintain this document and CHANGELOG.md with each cycle. Do not store chat transcripts or personal data.

## Verified state — 2026-12-15

| Item | Evidence / status |
| --- | --- |
| Application source | 0.5.5 candidate; assembly/file version 0.5.5.0 in Cubby.cs. Latest published baseline remains 0.5.4. Application baseline: [5a7f3c1](https://github.com/dlee0864/Cubby/commit/5a7f3c10eccbde00c23bcb5c15f20ae3956f336c). Subsequent framework integration is documentation only. |
| Published release | [v0.5.4](https://github.com/dlee0864/Cubby/releases/tag/v0.5.4), published 2026-12-15 UTC; ZIP and SHA256SUMS.txt verified present. |
| Compilation and automated checks | [Actions run 49441139204](https://github.com/dlee0864/Cubby/actions/runs/49441139204) succeeded at the application baseline. Logs confirm compilation, 36 shortcut/recovery checks and 131 folder checks (167 total); packaging and release jobs succeeded. No new build/tests were run for this documentation audit. |
| Installed version | Not verified. A published release does not establish an installed version. |
| Owner acceptance | David explicitly approved 0.5.4 on 2026-12-15. Individual observations were not supplied. 0.5.5 installed acceptance remains pending. |

Release ZIP SHA-256: `b7535d2acc9ad58ccf8c431bfbdb42e08c1dfd1f0d69a9daa8d7ea794f626cd9`.
Published history includes 0.1.0, 0.2.0, 0.3.0, 0.5.3 and 0.5.4. Intermediate changelog versions describe development stages, not necessarily separate published releases. The 0.5.3 ZIP digest remains unchanged from its original publication.

## Product and preserved decisions

Windows 11 desktop app folders derived from Prysm Folder by Peteboii (MIT). Preserve both Peteboii and David Lee copyright notices, upstream attribution and compatibility. [README.md](README.md) contains installation/data/recovery/update contracts; [CHANGELOG.md](CHANGELOG.md) contains feature history; [NOTICE.md](NOTICE.md) records provenance (supplied upstream source identified as 1.3.3; exact upstream commit not established).

- Managed shortcuts, verified desktop drag/move and restoration, durable deletion recovery, per-folder resizing, independent tile/grid controls, embedded custom/category artwork, manual verified updates, running-version indicator and Move to Desktop remain in scope.
- Shortcut preservation is critical: verify independent copies and persisted state before consuming desktop originals; retain backups and conflicting files. Removing a folder entry is distinct from deleting its target. Uninstall restoration must verify success before cleanup.
- 0.5.4 temporarily supports solid appearance only. `Theme.GlassAvailable = false` gates the retained glass renderer. `Settings.ResolveGlass` writes Glass=0 and retains an existing previous choice once in GlassBeforeSolidMigration. Other preferences are not reset. Do not re-enable glass without approval and light/dark wallpaper validation.
- Approved category artwork uses matte Deep Olive with Sage, Ochre, Rust and Sand. Preserve assets and verify their exact colors before reuse. Runtime UI still follows Windows light/dark palettes with its existing blue accent; the shared brand palette is not authorization to recolor existing UI.
- Migration initiative authorizes compatibility with `dlee0864/Cubby` and `Useful-Quiet/Cubby` only; no ownership transfer. Preserve public releases, settings/data locations and recovery contracts.

## Development and release contract

Read [.github/workflows/build.yml](.github/workflows/build.yml) before preparing a candidate. Group related changes; ordinary source/documentation commits do not trigger builds. Choose one explicit trigger per candidate:
- Prefer manual dispatch with publish=false for acceptance candidates.
- Changing .github/release-request.txt on main explicitly builds and can publish automatically after successful compilation/tests. Manual publish=true on main can also publish. Tags alone do not trigger this Cubby workflow.
- Never combine request, dispatch and tag triggers. Documentation-only changes must not touch release requests, application versions or tags.
- Existing releases/assets must remain intact. Keep genuine failure reporting; do not suppress failed steps. Normal notification settings were not changed by this audit.
- Builds are unsigned. Automated checks use isolated fixtures; they do not replace installed Windows/Explorer acceptance.

Stable publishing remains gated by build success, not a separate owner-acceptance approval; enforce acceptance before using a publishing trigger. Release publication now requires release-notes/<version>.md and fails if absent. Pull requests run the existing Windows build/check/package job without publishing; this is the single candidate trigger for this cycle. Do not dispatch or change release-request.txt for the same candidate.

## Migration compatibility cycle — 2026-12-15

0.5.4 acceptance gate completed by explicit owner approval. No independent installed observations were available in this Linux workspace. Candidate 0.5.5 changes only updater routing/validation, regression fixtures, version-specific release notes and supporting workflow/docs. No installer, data, managed shortcut or recovery implementation changes.

Reference audit at baseline `975ec4f54984bdfdf2e396fe6f62bb3ca1d4965e` (all tracked files including hidden workflow files):

| Reference | Disposition |
| --- | --- |
| GitHubUpdater.cs old API and download prefix | Resolve stable repository ID 1495425085; require matching ID and one of the two exact authorized full names. Use current owner's endpoint and accept only the two authorized HTTPS asset prefixes. |
| FolderFeatureTests.cs old-owner fixtures | Retain legacy fixtures and add destination, identity mismatch, URL authority/path, malformed digest/size/version and executable-version mismatch cases. Existing staging/checksum and recovery tests retained. |
| README.md update contract | Document both authorized locations and manual-upgrade limitation. |
| PROJECT.md release/commit/run links; CHANGELOG.md and NOTICE.md historical owner | Retain historical evidence and attribution. |
| AGENTS.md/shared standards URLs; README.md/NOTICE.md upstream URLs | Retain Useful Quiet standards and Peteboii upstream links. |
| Cubby.cs generic github.com sample shortcuts | Retain sample website references; no repository dependency. |
| build.yml publication repository | Already uses github.repository; release notes now selected by version, missing notes fail closed. |

Validation: [candidate run 49486395356](https://github.com/dlee0864/Cubby/actions/runs/49486395356) succeeded for source `763f1e4634a93c51f49f50d4975c371ca37073d9`: Windows compilation, 36 shortcut/recovery checks and 150 folder/updater checks (186 total), packaging and artifact upload passed; release job skipped. [Candidate artifact](https://github.com/dlee0864/Cubby/actions/runs/49486395356/artifacts/16853648489) is Cubby-release-package (artifact ZIP SHA-256 `40afe8273d35e02b9e45735b0daa03a627695d8652630cb9e2167e268dc10965`). Initial run 49486232809 failed compilation because numeric-to-string concatenation cannot initialize a C# const; fixed with static readonly before the successful run. Tests were skipped on that failed run. Source diff checks passed. No local Windows execution was possible in Linux. Independently downloaded and hashed the existing 0.5.4 ZIP: size 9,663,953, SHA-256 matches the recorded digest; no asset replaced. Latest published baseline remains unchanged.

Owner approval covers 0.5.4. Installed 0.5.5 is not verified: candidate tests use fixtures and do not establish installation, settings preservation or live Explorer recovery. PR #1 remains draft pending that acceptance. This evidence-only update does not trigger another build.

Next: inspect candidate Windows compilation/tests/package results, then install 0.5.5 and verify updates, preferences, shortcuts and recovery using safe fixtures. Publish only after candidate acceptance. Migration is not ready until compatibility release is published, installed and accepted. Destination collision, organization Actions policy/access and transfer checkpoints remain coordinator gates; actual post-transfer newer-version installation is mandatory. No ownership transfer performed.
