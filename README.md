# Cubby

Phone-style app folders for the Windows 11 desktop, with managed shortcut moves, desktop-deletion recovery, and an option to restore shortcuts when uninstalling.

Cubby is a community modification of [Prysm Folder by Peteboii](https://github.com/Peteboii/Prysm-Folder), distributed under the MIT license. It is not an official Prysm Folder release.

## Features

- Compact desktop folders with live miniature icon grids.
- Open by hovering or double-clicking; hovering can be disabled.
- Solid appearance, animation controls, and rounded or sharper corners.
- Managed copies of `.lnk` and `.url` files, allowing desktop originals to be removed after confirming the copies work.
- Collision-safe desktop restoration during uninstall. Failed restoration preserves the managed copies and cancels uninstall.
- Custom embedded app icon.
- Per-folder window resizing, with saved dimensions and automatic sizing.
- Larger closed desktop tiles with independent 2x2 or 3x3 footprints and saved positions.
- Custom desktop folder icons from ICO, PNG, JPEG or BMP images, embedded in the folder file.
- Manual, verified GitHub release updates under General settings; no automatic background update checks.

## Install

Extract a Cubby release package and run `Cubby.exe`. Installation copies the app to `%LOCALAPPDATA%\Programs\Cubby`, registers its file type, and starts a helper with Windows. The optional administrator prompt adds machine-wide file associations for the Windows 11 New menu. Installation can restart Explorer and close File Explorer windows.

Create a folder using the desktop context menu, then add apps or shortcuts. Open existing folders after upgrading so their still-existing shortcut references can be copied before removing originals. Already-broken entries must be repaired or re-added.

## Compatibility and data

Existing `.appfolder` files and their settings remain compatible. For upgrades from the earlier personal builds, the legacy settings keys, file format and mutex identifiers are retained:

- Managed shortcuts: `%LOCALAPPDATA%\Cubby\ManagedShortcuts`
- Folder configurations: `%APPDATA%\Cubby`
- Settings: `HKEY_CURRENT_USER\Software\AppFolder`

Cubby replaces the previous personal build's startup/uninstall registration. Existing Prysm Folder directories are preserved to protect old references. Old configurations are copied as needed without overwriting current settings; existing shortcut references are copied into Cubby storage when opened. Uninstall restoration includes both storage directories. New data uses Cubby directories. The `.appfolder` association is shared; running separate legacy versions alongside Cubby is not supported.

## Folder size and icon

Open a folder, click its gear, then select **This Cubby**. All controls use the same solid settings surface; there is no separate appearance dialog. **General** retains hover, animation and corner preferences and shows solid appearance. Right-clicking empty space and choosing **Folder size and icon...** also opens **This Cubby**.

**Closed Cubby size** changes the desktop footprint: **Icon** uses the regular Windows icon, while **2x2 tile** and **3x3 tile** create larger closed desktop tiles. Drag a tile to move it. Its position is saved with the folder. Place tiles in a clear desktop area; they do not reserve cells or rearrange neighboring icons. Tiles require the background helper and a Cubby file directly on the desktop. The original file remains underneath its tile and becomes accessible as a normal icon if the helper stops; it is never hidden or deleted by the tile feature.

**Preview grid** changes the mini-icons *inside* the closed icon or tile. Choosing 2x2 or 3x3 always uses that grid, even with fewer apps. It does not change the desktop footprint.

Under **Folder icon**, select **Image.** to choose an ICO, PNG, JPEG or BMP, **Cubby** for the built-in icon, or **Live** for the item preview. Custom images are embedded inside that folder's `.appfolder` file, so deleting or moving the original image does not break them.

Choose **Category icons...** for a visual gallery of Games, Productivity, Social, System, Media, Creative, Development, and Utilities. These are embedded in the executable and installed as multi-resolution ICO files under `%LOCALAPPDATA%\Programs\Cubby\Icons`. The package also includes 512-pixel PNG copies. The chosen image is embedded into each Cubby file.

Both preview grids have the same outer padding and combined icon coverage. Closed tiles reserve a proportional caption strip to make artwork coverage consistent across both sizes.

Under **Open Cubby window**, use the width/height minus and plus buttons, or drag the open folder's lower-right grip. Items wrap and scroll as needed. Turn **Automatic size** on to reset it. Dimensions use logical pixels and fit within the current screen. All controls in **This Cubby** are saved separately for each folder.

## Uninstall

Choose **Cubby** in Windows Settings > Apps, then choose whether to restore managed shortcuts to the desktop. Different files with the same name are kept with numbered names; identical copies are reused. Managed copies are only cleaned up after all restoration succeeds and each restored file is verified. Choosing No, or using quiet uninstall, retains managed copies for manual recovery. Folder files remain on the desktop.

Documents, actual folders, executables and plain website addresses remain references; Cubby does not duplicate their contents. Removing an entry from a Cubby folder retains any managed shortcut copy until uninstall.

For current source, release, test evidence and owner acceptance, see [PROJECT.md](PROJECT.md). Development follows [AGENTS.md](AGENTS.md) and the Useful Quiet Development Framework.

## Build and test

Run `build.ps1` from PowerShell on Windows 11 with .NET Framework 4.8 and Windows metadata references present. No external package downloads are performed. The build creates `Cubby.exe` without launching or installing it. `make-icon.ps1` regenerates the app ICO. `make-category-icons.ps1` extracts the eight icons from CategorySheet.png and builds seven-resolution ICOs.

Run `test.ps1` for isolated shortcut-storage and folder-appearance tests. They do not modify your actual desktop, registry or installed app. Appearance tests use offscreen fixture windows and save screenshots under `test-output`. Interactive installation and live Explorer integration still require manual validation. Builds are unsigned.

## Versions and provenance

The candidate source version is **0.5.6**; the latest published release remains **0.5.5**. Cubby began at 0.1.0, based on reviewed Prysm Folder 1.3.3 source. Earlier source stages are recorded as import commits made when this repository was established, not as original upstream history. See [CHANGELOG.md](CHANGELOG.md) and [NOTICE.md](NOTICE.md).

The 0.5.3 source includes the changes since the 0.3.0 baseline, documented in CHANGELOG.md.

Version 0.4.1 replaces the category artwork with the approved matte earth-tone designs: Deep Olive folders with Sage, Ochre, Rust and Sand symbols. This is an artwork-only update; existing custom images already embedded in Cubby files keep their saved image. To use the new artwork in an existing Cubby, select it again under Settings > This Cubby > Category icons...

Version 0.4.2 fixes popup dismissal when focus moves outside Cubby and protects against settings callbacks after a folder closes. Category artwork is embedded at 512 pixels and large tiles render the embedded image directly, avoiding enlargement of the 256-pixel Windows desktop ICO. Existing 0.4.1 category images are recognized and upgraded automatically; arbitrary custom images retain their current saved data. Reselect an original custom image if its earlier saved copy was reduced in size.

Validation for 0.4.2 (historical): 21 shortcut checks and 104 folder checks, including regression cases for stale popup focus, modal picker completion after closure, disposed-folder settings callbacks, category-image upgrades and sharp 512-pixel tile rendering. These are isolated checks; the current installed app and desktop were not altered.

## Move shortcuts and desktop deletion recovery (0.5.0)

Dragging desktop `.lnk` or `.url` files into Cubby now moves them by default. Cubby first saves and verifies an independent copy, saves the Cubby file and its recovery record, then removes the desktop original. On any failure the original stays in place. Documents, programs, actual folders, plain web addresses and shortcuts outside the desktop remain references or copies. The Add apps file picker does not consume originals. Existing desktop originals are not removed retroactively; dropping one again completes the move after verification.

Deleting a Cubby from the desktop, including moving it to the Recycle Bin, restores its managed shortcuts after a short grace period (normally 4-6 seconds). A background helper must be running for immediate recovery; durable snapshots also allow recovery when it next starts. Conflicting names are numbered and identical shortcuts are reused. Backups stay available for other Cubbies and uninstall. Completed recovery is recorded so it does not repeatedly recreate desktop shortcuts.

The running helper follows renames and moves off the desktop so these do not trigger deletion recovery. If you move a Cubby elsewhere while the helper is stopped, open it or move it back before starting Cubby again: an absent previously tracked desktop file can otherwise be treated as deleted and its shortcuts restored. An unavailable desktop is retried later. Deleting a Cubby while the app is uninstalled cannot trigger immediate restoration.

Recovery records are stored in `%LOCALAPPDATA%\Cubby\Recovery`, outside the installation. The uninstall restore choice continues to cover all managed shortcut copies and verifies restoration before cleanup. Choosing No keeps the backups.

## Updates from GitHub

Run a newer `Cubby.exe` to upgrade an existing install; uninstalling first is unnecessary. After installing 0.5.0, choose **Settings > General > Check for updates**. It resolves stable repository ID `1495425085`, permits only `dlee0864/Cubby` and `Useful-Quiet/Cubby`, then checks the latest stable published release under the current authorized owner, accepts only a newer version, asks before installing, verifies GitHub's asset SHA-256 digest, checks the executable version, and runs the bundled installer over the existing installation. Cubbies, settings, recovery records and managed backups are outside the replacement operation. Open Cubby windows close during an update. The previous installed executable is retained as `Cubby.exe.previous`.

Publish each future version as a stable GitHub release tagged `vX.Y.Z` with an uploaded `Cubby-X.Y.Z.zip` asset containing the matching `Cubby.exe`. GitHub supplies the asset digest used for verification. Source-only tags and draft/prerelease releases do not supply updates. This local package does not itself publish a GitHub release. Private repository authentication is not supported by the in-app updater.

Validation for 0.5.0: 36 shortcut/recovery checks and 116 folder/integration checks. These cover source preservation on failure, durable deletion recovery, name collisions, actual Windows rename tracking, Recycle Bin handling, popup and image regressions, release selection, staging and checksum rejection. Live installation/uninstallation and an online update have not been exercised on the current desktop.

Version 0.5.1 uses only per-file/per-image notifications during ordinary saves and drops. It does not send an association-wide refresh after each save. Failed icon-cache lookups no longer fall back to an unrelated cache index. Desktop shortcut movement and deletion recovery retain their 0.5.0 behavior. Live Explorer redraw behavior still needs confirmation after installation.

Version 0.5.2 displays the running app version directly below Check for updates in General settings. This label reads the executable version automatically.

## Move an individual item to Desktop (0.5.3)

Right-click an item inside a Cubby and choose **Move to Desktop**. Existing .lnk/.url shortcut files are copied back and verified. Programs, documents and actual folders get a desktop shortcut to their current location; plain website entries get an internet shortcut. Actual targets are not relocated. Conflicting names are numbered and identical shortcut copies are reused. Cubby removes only that item's entry after the export and Cubby save succeed. Managed backups are retained for other Cubbies and uninstall restoration. If export or save fails, the item is retained and an error is shown; a desktop copy already created during a failed save is kept for safety.

Validation for 0.5.3: 36 shortcut/recovery checks and 125 folder/integration checks, including desktop export, collisions, shared-backup preservation, website/document links, persisted removal, missing targets and failed Cubby saves.


## Appearance and development

Acrylic and see-through modes are temporarily unavailable. Saved glass users migrate to solid while other settings and palettes remain intact. The glass renderer and previous preference are retained for future work.

Group related changes before requesting one candidate build through .github/release-request.txt or manual Build Cubby dispatch. Candidate builds never publish. Successful checks, package verification and upload are followed by guarded lightweight version-tag reservation at unchanged main HEAD. A reserved source tag is not a stable release or installed acceptance. After installed acceptance, a separate publication request promotes exactly that artifact without rebuilding; see [.github/PROMOTION.md](.github/PROMOTION.md). Existing releases are never replaced and failures remain visible.


Cubby is now hosted at [Useful-Quiet/Cubby](https://github.com/Useful-Quiet/Cubby). Download stable versions from [GitHub Releases](https://github.com/Useful-Quiet/Cubby/releases). Older clients that skip the 0.5.5 compatibility release may require a verified manual upgrade without uninstalling. Post-transfer migration validation requires an actual newer update; a same-version check does not validate installation.
