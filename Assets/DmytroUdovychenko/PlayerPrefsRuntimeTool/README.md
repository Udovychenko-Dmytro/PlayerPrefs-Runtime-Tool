# PlayerPrefs Runtime Tool

Version 3.3.0

PlayerPrefs Runtime Tool retrieves, inspects and edits Unity `PlayerPrefs` at runtime and in the Editor. It supports Android, iOS, Windows, macOS and WebGL and includes an interactive viewer, a public mutation API, typed JSON export/import and guarded bulk deletion.

## Requirements

- Unity 2022.3 or newer
- `com.unity.nuget.newtonsoft-json` 3.2.1
- Unity UI (`com.unity.ugui`) 1.0.0

Unity Package Manager installs the declared dependencies automatically.

## Installation

Use **Add package from tarball...** for a local build. The Git tag and downloads below refer to the planned distribution. Check that the version is available before using them.

### Git URL after publication

In **Window > Package Manager**, choose **+ > Add package from git URL...** and enter:

```text
https://github.com/Udovychenko-Dmytro/PlayerPrefs-Runtime-Tool.git#v3.3.0
```

Once published, the `v3.3.0` tag will contain the UPM package at the repository root. You can also add it directly to your project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.dmytroudovychenko.playerprefs-runtime-tool": "https://github.com/Udovychenko-Dmytro/PlayerPrefs-Runtime-Tool.git#v3.3.0"
  }
}
```

### Release tarball

Download the matching [`3.3.0 .tgz`](https://github.com/Udovychenko-Dmytro/PlayerPrefs-Runtime-Tool/releases/download/v3.3.0/com.dmytroudovychenko.playerprefs-runtime-tool-3.3.0.tgz) and [`SHA256SUMS`](https://github.com/Udovychenko-Dmytro/PlayerPrefs-Runtime-Tool/releases/download/v3.3.0/SHA256SUMS). Verify the checksum, then choose **+ > Add package from tarball...** in Package Manager.

The [Asset Store listing](https://assetstore.unity.com/packages/tools/utilities/playerprefs-runtime-tool-with-viewer-304550) can be published on a different schedule. Check that it shows version 3.3.0 or newer before using it for this release. Do not clone the public repository's default branch to install 3.3.0; use the package-only tag or release tarball.

## Enable the tool

Add `PLAYER_PREFS_RUNTIME_TOOL` to **Edit > Project Settings > Player > Scripting Define Symbols** for every build target where the tool should be available. Without this symbol, the package assemblies and public API are excluded.

## Quick start

```csharp
using UnityEngine;
#if PLAYER_PREFS_RUNTIME_TOOL
using DmytroUdovychenko.PlayerPrefsRuntimeTool;
#endif

public sealed class PlayerPrefsDebugMenu : MonoBehaviour
{
    public void Open()
    {
#if PLAYER_PREFS_RUNTIME_TOOL
        PlayerPrefsRuntime.ShowAllPlayerPrefs();
#endif
    }
}
```

The runtime viewer creates its own Canvas and Event System. The Editor viewer is available at **Tools > PlayerPrefs Runtime Viewer > Open Viewer** without entering Play Mode.

The included demo scene is under `Demo/DemoScene.unity`, relative to the package root. For a UPM installation, Unity displays it at:

```text
Packages/com.dmytroudovychenko.playerprefs-runtime-tool/Demo/DemoScene.unity
```

## Inspecting data safely

See the [illustrated manual](PlayerPrefsRuntimeTool.pdf) for the Editor, runtime viewer, entry details and import preview.

- **Tools > PlayerPrefs Runtime Viewer > Open Viewer** works outside Play Mode. Select **Read-only** to protect this window. Click a key or value to copy the complete text. The type filter combines with search. Click **Value** to sort numbers numerically.
- In game, call `PlayerPrefsRuntime.SetReadOnly(true)` to block changes across the tool for the session. Direct calls to Unity's `PlayerPrefs` remain independent. Use `SetReadOnly(false)` to allow tool writes again. In global read-only mode the tool skips `PlayerPrefs.Save()`, so exports may omit unsaved changes. Reapply the mode and subscribe to events at the start of each play session.
- Open a filtered view with `PlayerPrefsRuntime.ShowAllPlayerPrefs("player.")`. **Clear** resets the search. Select active type filters again to clear them. Both interfaces disable **Delete All** while filters are active. Exports include all supported keys.
- Import previews new, replaced and skipped entries before writing. Duplicate JSON properties reject the document. Date-like strings stay strings. The API imports directly. Inspect `BackupPath` and `Errors` because import may continue after a partial or unsuccessful backup.
- Use sample data for debugging. The viewer no longer dumps values automatically to the Unity Console. The iOS and macOS bridges log only fixed diagnostic messages. Explicit **Log All** output can include private values. Keep clipboard contents, exports and backups private.

## Public API

All methods are on `DmytroUdovychenko.PlayerPrefsRuntimeTool.PlayerPrefsRuntime`.

| Member | Behavior |
|---|---|
| `Version` | Package version constant (`"3.3.0"`) |
| `IsVisible` | Whether the runtime viewer is currently visible |
| `GetAllPlayerPrefs()` | Returns the available entries as `Dictionary<string, object>` |
| `LogAllPlayerPrefs()` | Logs the available entries to the Unity Console |
| `SetReadOnly(bool)` | Block or allow tool writes for this session |
| `IsReadOnly` | Read the global restriction |
| `ShowAllPlayerPrefs(filter)` | Open the viewer with an initial search |
| `ShowAllPlayerPrefs()` | Opens or refreshes the runtime viewer |
| `SetInt/SetFloat/SetString(key, value)` | Writes a value and calls `PlayerPrefs.Save()` |
| `DeleteKey(key)` | Deletes one key and saves immediately; no automatic backup is created |
| `DeleteAll()` | Attempts the guarded Delete All operation |
| `TryDeleteAll()` | Returns whether guarded deletion succeeded or the store was verified empty |
| `ExportToJson()` | Returns a versioned, typed JSON document |
| `ImportFromJson(json)` | Imports valid entries and returns a `PlayerPrefsRuntimeImportResult` |
| `OnEntryChanged` | Raised after tool-mediated changes; a `null` key represents Delete All |
| `EnableGestureTrigger()` | Enables the opt-in three-finger, two-second hold gesture |
| `DisableGestureTrigger()` | Disables the gesture |
| `IsGestureTriggerEnabled` | Whether the gesture component is active |

`PlayerPrefsRuntimeImportResult` exposes `BackupPath`, `ImportedCount`, `Errors` and `HasErrors`. Every `PlayerPrefsRuntimeImportError` contains the affected `Key` (empty for document-level errors) and a human-readable `Message`.

## Backup and deletion behavior

- `DeleteKey()` deletes immediately and does not create a backup.
- `DeleteAll()` and `TryDeleteAll()` proceed only after the active platform fetcher reports a complete snapshot and the tool writes a complete JSON backup to `Application.persistentDataPath`. A verified empty store succeeds without writing a backup.
- `ImportFromJson()` attempts a best-effort backup before applying entries. A missing, partial or unverifiable backup is returned as an import error, but valid entries are still imported.
- On iOS and macOS, skipped or unreadable values make the snapshot incomplete. If native allocation fails, the read fails safely and Delete All is blocked.

## Viewer features

- Search, name/type sorting and Int/Float/String filters
- Add, edit, copy, confirmed single-key deletion and guarded Delete All
- Typed JSON export/import with per-key errors
- JSON pretty-printing and safe display of very large values
- Data-size indicators and a virtualized row list
- Optional three-finger hold gesture for touch devices

## Package paths and customization

Paths in this document are relative to the package root. Installed Git and tarball packages are normally cached under `Library/PackageCache` and should be treated as read-only.

To customize `Scripts/PlayerPrefsView/PlayerPrefsRuntimeViewConstants.cs`, copy the installed package to:

```text
Packages/com.dmytroudovychenko.playerprefs-runtime-tool
```

Remove the `@<version>` suffix when copying from the package cache and commit the embedded package with your project. Do not edit `Library/PackageCache` directly.

## Platform notes

- **Android:** reads `${Application.identifier}.v2.playerprefs` SharedPreferences; unsupported types are stringified.
- **iOS** reads strings and finite numbers from UserDefaults. The merged domain cannot prove ownership of every key, so guarded Delete All remains disabled.
- **macOS** reads the application’s UserDefaults domain at runtime without a 1 MiB JSON cutoff. The Editor reads XML and binary plist files. A recently saved change may reach the file later.
- **Windows:** reads the Unity PlayerPrefs registry location and best-effort decodes Unity values.
- **WebGL:** parses the binary PlayerPrefs file from the Emscripten `/idbfs` mount; incomplete or damaged data prevents guarded Delete All.
- **Other Editor platforms:** runtime enumeration is unavailable outside Windows and macOS Editor.

Ordinary reads can return a safely parsed partial result when a platform cannot prove completeness. Never treat `GetAllPlayerPrefs()` as a complete backup for destructive application logic.

## Tests

The package includes EditMode tests under `Tests/Editor` and PlayMode tests under `Tests/Runtime`. Make sure Unity Test Framework is installed. For a non-embedded package, add the package name to the `testables` array in the project manifest:

```json
{
  "testables": [
    "com.dmytroudovychenko.playerprefs-runtime-tool"
  ]
}
```

Keep `PLAYER_PREFS_RUNTIME_TOOL` enabled, then run both tabs from **Window > General > Test Runner**. The development build was verified with 159 passing EditMode tests and 23 passing PlayMode tests in Unity 2022.3, with zero failures or skipped tests.

The printable [PDF manual](PlayerPrefsRuntimeTool.pdf) is included in the package.

## License

PlayerPrefs Runtime Tool is released under the [MIT License](LICENSE.md).
