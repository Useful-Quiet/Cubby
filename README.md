# Cubby

Phone-style app folders for the Windows 11 desktop, with independent shortcut copies and an option to restore them when uninstalling.

Cubby is a community modification of [Prysm Folder by Peteboii](https://github.com/Peteboii/Prysm-Folder), distributed under the MIT license. It is not an official Prysm Folder release.

## Features

- Compact desktop folders with live miniature icon grids.
- Open by hovering or double-clicking; hovering can be disabled.
- Glass or solid appearance, animation controls, and rounded or sharper corners.
- Managed copies of `.lnk` and `.url` files, allowing desktop originals to be removed after confirming the copies work.
- Collision-safe desktop restoration during uninstall. Failed restoration preserves the managed copies and cancels uninstall.
- Custom embedded app icon.
- Per-folder window resizing, with saved dimensions and automatic sizing.
- Larger closed desktop tiles with independent 2×2 or 3×3 footprints and saved positions.
- Custom desktop folder icons from ICO, PNG, JPEG or BMP images, embedded in the folder file.
- No built-in updater or automatic release checks.

## Install

Extract a Cubby release package and run `Cubby.exe`. Installation copies the app to `%LOCALAPPDATA%\Programs\Cubby`, registers its file type, and starts a helper with Windows. The optional administrator prompt adds machine-wide file associations for the Windows 11 New menu. Installation can restart Explorer and close File Explorer windows.

Create a folder using the desktop context menu, then add apps or shortcuts. Open existing folders after upgrading so their still-existing shortcut references can be copied before removing originals. Already-broken entries must be repaired or re-added.

## Compatibility and data

Existing `.appfolder` files and their settings remain compatible. For upgrades from the earlier personal builds, the legacy settings keys, file format, mutex identifiers and shortcut storage path are intentionally retained:

- Managed shortcuts: `%LOCALAPPDATA%\Prysm Folder\ManagedShortcuts`
- Legacy folder configurations: `%APPDATA%\Prysm Folder`
- Settings: `HKEY_CURRENT_USER\Software\AppFolder`

Cubby replaces the previous personal build's startup/uninstall registration. The old managed shortcut directory is outside either installation directory and is preserved during upgrade. The `.appfolder` association is shared; running separate legacy versions alongside Cubby is not supported.

## Folder size and icon

Open a folder, click its gear, then select **This Cubby**. All controls use the same glass settings surface; there is no separate appearance dialog. **General** retains the hover, animation, look and corner preferences. Right-clicking empty space and choosing **Folder size and icon...** also opens **This Cubby**.

**Closed Cubby size** changes the desktop footprint: **Icon** uses the regular Windows icon, while **2×2 tile** and **3×3 tile** create larger closed desktop tiles. Drag a tile to move it. Its position is saved with the folder. Place tiles in a clear desktop area; they do not reserve cells or rearrange neighboring icons. Tiles require the background helper and a Cubby file directly on the desktop. The original file remains underneath its tile and becomes accessible as a normal icon if the helper stops; it is never hidden or deleted by the tile feature.

**Preview grid** changes the mini-icons *inside* the closed icon or tile. Choosing 2×2 or 3×3 always uses that grid, even with fewer apps. It does not change the desktop footprint.

Under **Folder icon**, select **Image…** to choose an ICO, PNG, JPEG or BMP, **Cubby** for the built-in icon, or **Live** for the item preview. Custom images are embedded inside that folder's `.appfolder` file, so deleting or moving the original image does not break them.

Under **Open Cubby window**, use the width/height minus and plus buttons, or drag the open folder's lower-right grip. Items wrap and scroll as needed. Turn **Automatic size** on to reset it. Dimensions use logical pixels and fit within the current screen. All controls in **This Cubby** are saved separately for each folder.

## Uninstall

Choose **Cubby** in Windows Settings > Apps, then choose whether to restore managed shortcuts to the desktop. Different files with the same name are kept with numbered names; identical copies are reused. Managed copies are only cleaned up after all restoration succeeds and each restored file is verified. Choosing No, or using quiet uninstall, retains managed copies for manual recovery. Folder files remain on the desktop.

Documents, actual folders, executables and plain website addresses remain references; Cubby does not duplicate their contents. Removing an entry from a Cubby folder retains any managed shortcut copy until uninstall.

## Build and test

Run `build.ps1` from PowerShell on Windows 11 with .NET Framework 4.8 and Windows metadata references present. No external package downloads are performed. The build creates `Cubby.exe` without launching or installing it. `make-icon.ps1` regenerates the multi-resolution ICO from the included PNG.

Run `test.ps1` for isolated shortcut-storage and folder-appearance tests. They do not modify your actual desktop, registry or installed app. Appearance tests use offscreen fixture windows and save screenshots under `test-output`. Interactive installation and live Explorer integration still require manual validation. Builds are unsigned.

## Versions and provenance

The current version is **0.3.0**. Cubby began at 0.1.0, based on reviewed Prysm Folder 1.3.3 source. Earlier source stages are recorded as import commits made when this repository was established, not as original upstream history. See [CHANGELOG.md](CHANGELOG.md) and [NOTICE.md](NOTICE.md).
