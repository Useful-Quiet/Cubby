# Cubby — current project context
Baseline: source 0.5.4, commit 5a7f3c10eccbde00c23bcb5c15f20ae3956f336c (before documentation migration). Published and installed versions have not been independently verified in this audit.
Windows 11 desktop app folders derived from Prysm Folder (Peteboii, MIT). README.md is the detailed architecture, data, installation, recovery and updater reference; CHANGELOG.md records decisions and versions.
Current features: managed shortcuts, verified drag/move and desktop restoration, deletion recovery, per-folder resizing and tile/grid controls, embedded category artwork, manual verified updates, version indicator and Move to Desktop.
0.5.4 disables acrylic/see-through, migrates preferences to solid, retains glass source and other settings. Do not re-enable until approved and validated on light/dark backgrounds.
Build: build.ps1; isolated checks: test.ps1. README records historical results; rerun relevant checks for new work. Actual Windows/Explorer behavior needs installed-app validation. Build workflow triggers only on release-request changes on main or manual dispatch. Manual dispatch defaults to nonpublication; request push can publish. Keep releases intact.
Next: reconcile release/installed status in Cubby chat; collect owner acceptance for 0.5.4 if outstanding. No new features approved by this migration.
