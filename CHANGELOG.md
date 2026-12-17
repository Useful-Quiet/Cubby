# Changelog

## 0.5.7 — final migration-validation release

- Retain 0.5.6 application behavior; increment assembly/file version solely to test a real newer-version update from the corrected 0.5.6 updater.
- Add explicit newer-than-0.5.6 metadata regression coverage; preserve headers, repository/package security, installer, settings, Cubbies, shortcuts and recovery.
- Destination candidate run 49942692480 passed compilation, all 216 checks, actual package/source/manifest verification, upload and source-tag reservation. Exact evidence/digests recorded in PROJECT.md; owner reports installed 0.5.7 looks good and approves proceeding; exact-artifact publication succeeded in run 49943537013 without recompilation; both asset digests and exact source tag independently verified. Owner confirmed actual updater-driven 0.5.6-to-0.5.7 installation, displayed 0.5.7, everything preserved and subsequent latest check passed. Step 16 closed on 2026-12-16 Central; owner-reported Windows evidence. No additional validation release/build needed.


## 0.5.6 — post-migration updater recovery

- Apply User-Agent and Accept to each actual updater HTTP request, adapting Tempo's proven correction for reusable WebClient restricted headers; preserve timeout and updater security checks.
- Add successive identity/release/package request-header probes and explicit newer-version metadata selection from 0.5.5 to existing regression tests.
- Preserve settings, Cubbies, managed shortcuts, recovery, installer behavior and data paths. No unrelated features.
- Destination run 49941744184 passed compilation, all 215 checks, actual package/manifest/source verification, upload and guarded reservation of v0.5.6 at source 3f084fe339723a050c412c1d1d07315851bdd60e. Exact digests recorded in PROJECT.md.
- Observed installed 0.5.5 HTTP 403 after transfer. Owner approved manual verified 0.5.6 recovery without uninstalling and a subsequent minimal 0.5.7 to prove the corrected updater. Owner confirms 0.5.6 resolved 403 and authorizes proceeding; exact-artifact publication succeeded in run 49942463966 without recompilation; both asset digests and unchanged source tag independently verified; migration validation is open and unrelated features deferred.


## Repository migration — documentation/verification only

- Owner transferred Cubby to Useful-Quiet/Cubby after reporting the installed 0.5.5 updater check correctly showed latest. Coordinator verified stable repository ID, unchanged pre-transfer source, six releases/twelve asset fingerprints and six tag targets, legacy redirects, canonical latest release and active workflows. No app/version, build request, release or data changes. Destination CI and installed newer-version update acceptance remain step 16.

## 0.5.5 — migration compatibility release

- Separate candidate-only builds from explicit accepted-artifact publication. Verify repository/workflow/run/artifact identity, both asset digests, package/source manifests and exact source tag; publish unchanged bytes without recompilation.
- Add least-privilege automatic source-tag reservation after successful candidate checks/package upload, requiring unchanged main HEAD and no conflicting tag/release. Live reservation succeeded at exact candidate source b787566d42e5b7eeb24269bf91c730c7616ca41d; no extra credentials.
- Add offline release verification and reservation regression checks alongside existing Windows checks.

- Record owner approval of 0.5.4 on 2026-12-15.
- Resolve stable repository identity and support only authorized dlee0864/Cubby and Useful-Quiet/Cubby update paths. Preserve SHA-256, size, executable-version and safe staging checks.
- Extend existing updater fixtures for migration and invalid metadata; preserve shortcut/recovery behavior and data paths.
- Replace hard-coded publication notes with required version-specific files; use candidate-only request/dispatch validation with the existing Windows job.
- Earlier candidate run 49486395356 passed 186 existing checks. Current main candidate run 49724693903 passed Windows compilation, 19 infrastructure tests and all 186 existing checks (205 total), real package/manifest/source verification, upload and automatic tag reservation. Two initial infrastructure attempts failed at Windows ZIP-name normalization checks and stopped before compilation/reservation; corrected without suppressing failures. Exact artifact/digests and source tag are recorded in PROJECT.md.
- Owner confirmed installed 0.5.5 working correctly and approved publication. Exact accepted-artifact promotion succeeded in run 49726746495, without recompilation. Both published asset sizes/digests and unchanged source tag verified; latest stable is 0.5.5. No ownership transfer.

## Framework integration — historical documentation audit

- Adopt the Useful Quiet Development Framework as the permanent development process; maintain GitHub project context each cycle and retrieve standards/source selectively.
- Reconcile 0.5.4 source, published assets and successful Actions evidence: compilation plus 36 shortcut/recovery and 131 folder checks. Owner confirmed installed-app testing is still pending on 2026-12-15.
- Correct stale glass UI wording, preserve product/design/recovery/attribution decisions, and record acceptance and release-workflow limitations in PROJECT.md.
- No application code/version, workflow, release request, tag or existing release changed; no build or test run requested for this documentation update.


## 0.5.4

- Temporarily disable acrylic and see-through modes, retaining their source behind a release flag.
- Migrate existing glass users to solid without changing other preferences; retain the previous glass choice.
- Keep palettes, icons, shortcuts, recovery, updates and folder settings.
- Build only on explicit release requests or manual dispatch; publish after compilation and isolated checks. Preserve existing releases and normal failure reporting.

## 0.5.3

- Add Move to Desktop to the context menu for items inside a Cubby.
- Verify desktop shortcuts before removing the selected Cubby entry; preserve name conflicts and shared backups.
- Create links for referenced files/folders and internet shortcuts for website entries.
- Pass 36 shortcut/recovery and 125 folder/integration checks.

## 0.5.2

- Show the running executable version directly below Check for updates in General settings.
- Verify compilation and inspect the rendered menu.

## 0.5.1

- Remove association-wide icon refresh from ordinary Cubby saves and drops to prevent desktop-wide flashing.
- Keep targeted file/image refreshes and skip invalid icon-cache indices.
- Preserve global association refresh during install/uninstall.
- Build and focused shortcut/recovery checks passed.

## 0.5.0

- Move explicitly dropped desktop shortcuts by default after copy, Cubby-save and recovery-record verification; retain originals on failure.
- Restore shortcuts when desktop Cubbies are deleted or recycled, using durable snapshots outside the install folder.
- Follow live Cubby renames/moves, allow a deletion grace period, preserve name conflicts and retain shared backups.
- Keep the verified restore-on-uninstall choice.
- Add General > Check for updates for newer stable releases in dlee0864/Cubby, with repository restrictions, SHA-256 and executable-version verification.
- Replace installed executables atomically and retain the previous executable.
- Pass 36 shortcut/recovery checks and 116 folder/integration checks.

## 0.4.2

- Dismiss settings and context menus using the actual Windows foreground window rather than stale ActiveForm state.
- Retain popups during image selection and release click-away protection if settings close while the picker returns.
- Ignore stale settings actions on closing/disposed folders and guard against disposal during save notifications.
- Embed full-resolution category PNGs and draw large tiles directly from embedded artwork instead of the desktop ICO.
- Upgrade recognized 0.4.1 category images automatically without changing arbitrary custom images.
- Pass 21 shortcut and 104 folder checks, including focused regressions for both reported problems.

## 0.4.1

- Replace all eight category icons with approved matte earth-tone artwork.
- Preserve the original category designs and use Deep Olive, Sage, Ochre, Rust and Sand.
- Verify icon formats, embedded resources and package contents; no application behavior changes.

## 0.4.0

- Give both preview grids identical outer padding and combined icon coverage.
- Use proportional artwork and caption regions in both closed tile sizes.
- Refresh existing previews on helper startup with an updated rendering signature.
- Use Cubby for new settings and managed-shortcut directories; preserve old data and include legacy backups in uninstall restoration.
- Add eight matching category icons, a visual settings picker, installed ICOs and PNG copies in the package.
- Pass 21 shortcut checks and 78 folder-feature checks, including rendering, category installation and selection, and legacy configuration preservation.

## 0.3.0

- Integrate folder controls into the original glass settings, using General and This Cubby tabs.
- Remove the separate native appearance dialog.
- Add larger closed 2x2 and 3x3 desktop tiles, with dragging and saved positions.
- Keep the original desktop file accessible underneath each tile for helper-stop recovery.
- Separate the closed desktop footprint from the per-folder preview grid.
- Show the selected 2x2 or 3x3 preview grid regardless of the number of apps.
- Keep custom/live icon choices and open-window dimensions in the same settings surface.
- Pass isolated desktop-child, rendering, persistence and shortcut tests.

## 0.2.0

- Resize each folder window with a lower-right grip or saved width and height.
- Reflow items into columns and scroll when they do not fit.
- Choose a custom image or the Cubby icon instead of the live desktop preview.
- Embed custom images in `.appfolder` files, preserving them when source images move or are deleted.
- Add per-folder automatic-size and live-preview resets.
- Decode PNG-compressed Windows icons directly to avoid a .NET Framework large-icon issue.
- Pass 21 shortcut checks and 46 folder-appearance checks, including persistence and rendering fixtures.

## 0.1.0

- Introduce the Cubby name, executable metadata and installer registration.
- Preserve existing `.appfolder` files, settings and managed shortcut copies.
- Migrate prior personal-build startup/uninstall entries.
- Keep the custom multi-resolution icon and removed-updater behavior.
- Import shortcuts as independent copies and restore them safely on uninstall.
- Include isolated tests and reproducible Windows build scripts.

## Imported development stages

The repository history records the reviewed source, updater removal/custom icon,
managed shortcut behavior, and the Cubby rename as separate import commits.
These are source snapshots of this project's development, not upstream release tags.

