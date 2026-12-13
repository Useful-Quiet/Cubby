# Changelog

## 0.3.0

- Integrate folder controls into the original glass settings, using General and This Cubby tabs.
- Remove the separate native appearance dialog.
- Add larger closed 2×2 and 3×3 desktop tiles, with dragging and saved positions.
- Keep the original desktop file accessible underneath each tile for helper-stop recovery.
- Separate the closed desktop footprint from the per-folder preview grid.
- Show the selected 2×2 or 3×3 preview grid regardless of the number of apps.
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
