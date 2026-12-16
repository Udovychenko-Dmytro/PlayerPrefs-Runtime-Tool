# Changelog

All notable changes to PlayerPrefs Runtime Tool are documented in this file.

## [3.3.0] - Release candidate

### Added

- Read-only inspection through `SetReadOnly(bool)`, the `IsReadOnly` property and the Editor window toggle.
- `ShowAllPlayerPrefs(filter)`, import confirmation with counts, and `PlayerPrefsRuntimeImportResult.BackupPath`.
- Editor type filters, numeric sorting, visible-row drawing, full-cell copy and an illustrated PDF manual.

### Changed

- Compact the runtime toolbar and rows. Use matching type colors in both viewers, highlight the edited row in the Editor and show Clear only during a search.

### Fixed

- Read the current macOS preferences domain without truncating large JSON documents. Handle unsupported Apple values and memory failures safely.
- Reset viewer state and event subscriptions between play sessions before game initialization. Mark read-only exports as potentially incomplete.
- Prevent stale dialogs from updating a reopened viewer. Keep Unicode key previews intact and reject invalid keys before clearing the Editor form.
- Omit key names from writer, export, Android and WebGL warnings. Keep the explicit Log All command available.

- Remove keys, values, JSON, file paths and dynamic error details from iOS and macOS system logs.
- Keep date-like strings intact, reject duplicate JSON properties, and report float overflow or invalid keys.
- Isolate Apple preference parsing from the host game's JSON converters and number settings.
- Prevent filtered global deletion in both interfaces. Avoid loading oversized values into hidden edit fields.
- Display markup literally and stop automatically logging preference values in the C# viewer.

## [3.2.0] - 2026-07-26

### Added

- Reproducible package-only `v3.2.0` Git distribution and versioned `.tgz` archive with SHA-256 verification.

### Changed

- Aligned the UPM release line with the latest fixes and tests from the full-project `main` release line.
- Updated the package-local installation, API, safety, platform and testing documentation, printable PDF manual, and release metadata for the 3.2 distribution.

### Fixed

- Preserved bounded Windows Registry enumeration, Editor file-I/O error reporting, compact viewer tools, non-overlapping header text, and their PlayMode regression coverage.

## [3.1.0] - 2026-07-24

### Added

- Full runtime and Editor CRUD UI, including add and confirmed delete operations.
- Typed JSON export/import with automatic backups and per-key error reporting.
- Public mutation API and `OnEntryChanged` event.
- Editor window that works without entering Play Mode.
- WebGL PlayerPrefs enumeration.
- Optional three-finger gesture trigger.
- Type filters, size indicators, JSON pretty-printing, and a virtualized list.
- EditMode unit tests and PlayMode smoke tests.
- Unity Package Manager manifest and reproducible `.tgz` distribution.

### Changed

- All writes now use a shared mutation core.
- Delete All now requires a verified complete snapshot and complete JSON backup; single-key deletion remains immediate, while import uses a best-effort backup.
- Newtonsoft.Json is declared as a direct package dependency.
- Installation documentation now uses the package-only `v3.1.0` Git URL and versioned release tarball as the canonical public distribution.

### Fixed

- Hardened Windows registry, macOS plist, Android SharedPreferences, iOS bridge, and WebGL UPP parsing.
- Prevented large values, missing fonts, external Canvas destruction, and throwing event subscribers from breaking the viewer.
- Regenerated the PDF manual with current UPM installation, public API, safety, platform and testing guidance.
