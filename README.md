# PlayerPrefsRuntime Tool

<div align="center">

### Read and Edit PlayerPrefs on the Device

A runtime viewer and editor for every PlayerPrefs entry, on device and in the editor

[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black?style=flat-square&logo=unity&logoColor=white)](#requirements)
[![version](https://img.shields.io/badge/version-3.3.0-blue?style=flat-square&label=Version)](CHANGELOG.md)
[![license](https://img.shields.io/badge/license-MIT-brightgreen?style=flat-square&label=License)](LICENSE)
![platform](https://img.shields.io/badge/Platform-Runtime%20%2B%20Editor-blue?style=flat-square)

<!-- Enable the download badge after publication.
[![download](https://img.shields.io/badge/download-PlayerPrefs_Runtime_Tool_3.3.0-2ea44f?style=for-the-badge&logo=unity&logoColor=white&labelColor=555555)](https://github.com/Udovychenko-Dmytro/PlayerPrefs-Runtime-Tool/releases/download/3.3.0/PlayerPrefsRuntimeTool-3.3.0.unitypackage)
-->

</div>

---

## Overview

This source tree targets version 3.3.0. The versioned Git tag and download examples are intended for distribution after publication. For local testing use the supplied source or package archive.

**PlayerPrefsRuntime Tool** is a Unity plugin that allows you to retrieve and edit all `PlayerPrefs` at runtime across multiple platforms, including Android, iOS, Windows, macOS and WebGL (with Windows/macOS also supported in the Unity Editor). This tool is invaluable for debugging, analytics, testing, and managing player preferences within your Unity projects.

---

## Requirements

The tool requires Unity **2022.3 LTS or newer**. It is verified on Unity **2022.3.62f3**, which is
also the editor this project is pinned to.

It needs the built-in **Unity UI** (`UnityEngine.UI`) package and **Newtonsoft.Json**
(`com.unity.nuget.newtonsoft-json` 3.2.1), which is declared as a direct dependency in
`Packages/manifest.json`.

The whole API is compiled behind the `PLAYER_PREFS_RUNTIME_TOOL` scripting define — add it in
**Player Settings > Scripting Define Symbols** to enable the tool.

---
## Inspecting data safely

See the [illustrated manual](Assets/DmytroUdovychenko/PlayerPrefsRuntimeTool/PlayerPrefsRuntimeTool.pdf) for the Editor, runtime viewer, entry details and import preview.

- **Tools > PlayerPrefs Runtime Viewer > Open Viewer** works outside Play Mode. Select **Read-only** to protect this window. Click a key or value to copy the complete text. The type filter combines with search. Click **Value** to sort numbers numerically.
- In game, call `PlayerPrefsRuntime.SetReadOnly(true)` to block changes across the tool for the session. Direct calls to Unity's `PlayerPrefs` remain independent. Use `SetReadOnly(false)` to allow tool writes again. In global read-only mode the tool skips `PlayerPrefs.Save()`, so exports may omit unsaved changes. Reapply the mode and subscribe to events at the start of each play session.
- Open a filtered view with `PlayerPrefsRuntime.ShowAllPlayerPrefs("player.")`. **Clear** resets the search. Select active type filters again to clear them. Both interfaces disable **Delete All** while filters are active. Exports include all supported keys.
- Import previews new, replaced and skipped entries before writing. Duplicate JSON properties reject the document. Date-like strings stay strings. The API imports directly. Inspect `BackupPath` and `Errors` because import may continue after a partial or unsuccessful backup.
- Use sample data for debugging. The viewer no longer dumps values automatically to the Unity Console. The iOS and macOS bridges log only fixed diagnostic messages. Explicit **Log All** output can include private values. Keep clipboard contents, exports and backups private.

## Features

- **Cross-Platform Support:** Compatible with `Android`, `iOS`, `Windows`, `macOS` and `WebGL` (plus Windows/macOS Editor).
- **Runtime Access:** Retrieve all `PlayerPrefs` as a dictionary directly from the device/build (or editor storage on Windows/macOS).
- **Live Editing (v3.0):** Edit, save, and delete `PlayerPrefs` entries directly from the runtime UI.
- **Full CRUD (v3.1):** Add new entries, delete all entries with confirmation, and edit existing ones.
- **Export / Import (v3.1):** Export all PlayerPrefs to typed JSON (clipboard + file) and import them back; automatic backups, with Delete All requiring a complete snapshot before it proceeds.
- **Editor Window (v3.1):** `Tools > PlayerPrefs Runtime Viewer > Open Viewer` — view/edit/export PlayerPrefs without entering Play Mode.
- **Public API (v3.1):** `SetInt/SetFloat/SetString/DeleteKey/DeleteAll/TryDeleteAll/ExportToJson/ImportFromJson` and the `OnEntryChanged` event.
- **Device Gesture (v3.1):** Opt-in 3-finger 2-second hold opens the viewer on devices without a keyboard.
- **Logging:** Display all `PlayerPrefs` data in the Unity Console for debugging purposes.
- **Interactive UI Viewer:** Visual interface with search, sorting, type filters, detailed entry inspection, and edit mode.
- **Type Validation:** Automatic validation for Int, Float, and String values with error feedback.
- **Virtualized List (v3.1):** Smooth scrolling even with thousands of entries.
- **UPM Distribution (v3.2):** Install from the package-only Git tag or a checksummed `.tgz`; declared dependencies are resolved automatically.
- **Extensible Architecture:** Easily extendable to support additional platforms or functionalities.

### UI Viewer Features

The PlayerPrefsRuntime Tool includes a comprehensive visual UI viewer that provides:

**Real-time Search & Filtering**
- Live search across key names, types, and values
- Case-insensitive filtering with instant results
- Clear button to reset search
- Shows filtered count vs total count in header

**Sorting Capabilities**
- Toggle between "Sort: Name" and "Sort: Type" modes
- Secondary sorting (type within name, or name within type)
- Alphabetical ordering using ordinal comparison

**Compact Header**
- "Tools" button next to the close button shows/hides the action bar (Add / Export / Import / Delete All)
  and the type filter bar
- Those bars are hidden by default; the header shrinks and the entry list gets the space back
- The button stays highlighted while the bars are shown

**Visual Design & Theming**
- Dark theme with accent colors (blues, cyans)
- Alternating even/odd row colors for readability
- Type badges (Int, String, Float)
- Safe area support for mobile devices

**Interactive Features**
- Click on any entry to view detailed information in a dialog
- Toggle edit mode with the "Edit" button
- Modify Int, Float, and String values directly
- Save changes with the "Save" button
- Delete entries with the "Remove" button
- Real-time validation with error messages
- Automatic UI refresh after saving or deleting
- Close button to hide the viewer and clean up resources
- Sort button to toggle between sorting modes
- Search field with placeholder text

## Notes & Limitations

- The tool is compiled conditionally behind the `PLAYER_PREFS_RUNTIME_TOOL` define constraint (see `PlayerPrefsRuntime.asmdef`). If the define isn't set, the API won't exist in your project.
- Windows reads `PlayerPrefs` from the registry (`HKCU\Software\{company}\{product}` in player, and `HKCU\Software\Unity\UnityEditor\{company}\{product}` in editor) and strips Unity's hashed suffix from keys (e.g. `_h123`). Returned values are best-effort decoded and may include `int`, `long`, `float`, `string`, or `byte[]`.
- Android reads SharedPreferences from `${Application.identifier}.v2.playerprefs` and supports `int`, `float`, and `string` (other types are stringified).
- **iOS** reads strings and finite numbers from UserDefaults. The merged domain cannot prove ownership of every key, so guarded Delete All remains disabled.
- **macOS** reads the application’s UserDefaults domain at runtime without a 1 MiB JSON cutoff. The Editor reads XML and binary plist files. A recently saved change may reach the file later.
- WebGL reads the binary PlayerPrefs file from the Emscripten `/idbfs` mount (no JavaScript plugin needed). If the file is damaged or the format diverges, ordinary reads return the safely parsed prefix (possibly empty) with a warning, while `TryDeleteAll()` cancels because the snapshot is incomplete. Don't forget to add `PLAYER_PREFS_RUNTIME_TOOL` to the WebGL define symbols.

### Platform Support Details

| Platform | Implementation | UI Viewer | Method |
|----------|---------------|-----------|--------|
| **Android**      | `PlayerPrefsRuntimeFetcherAndroid` - SharedPreferences via AndroidJavaObject | ✅ | Runtime |
| **iOS**          | `PlayerPrefsRuntimeFetcherIOS` - Native P/Invoke to UserDefaults             | ✅ | Runtime |
| **macOS**        | `PlayerPrefsRuntimeFetcherMacOS` - Native P/Invoke to UserDefaults           | ✅ | Runtime |
| **Windows**      | `PlayerPrefsRuntimeFetcherWindows` - Registry access with binary parsing     | ✅ | Runtime |
| **WebGL**        | `PlayerPrefsRuntimeFetcherWebGL` - UPP binary file parsing from /idbfs       | ✅ | Runtime |
| **Editor (Win)** | `PlayerPrefsRuntimeFetcherWindowsEditor` - Registry access                   | ✅ | Editor only |
| **Editor (Mac)** | `PlayerPrefsRuntimeFetcherMacOSEditor` - plist file parsing (XML/binary)     | ✅ | Editor only |

**Platform-Specific Features:**

**Android:**
- Accesses `SharedPreferences` using package name
- Handles URI-encoded keys and values
- Supports standard int, float, string types

**iOS/macOS:**
- Native JSON export via P/Invoke (`PlayerPrefsRuntimePlugin.mm`)
- Native plugins located in `Assets/DmytroUdovychenko/PlayerPrefsRuntimeTool/Plugins/iOS/` and `Plugins/macOS/`
- Both bridges keep readable entries when they encounter unsupported values. An incomplete snapshot or native allocation failure blocks Delete All.

**Windows:**
- Registry-based access at `Software\{company}\{product}`
- Custom binary parsing for Unity's PlayerPrefs format
- Best-effort decoding: `int`, `long`, `float`, `string`, and sometimes `byte[]`

**Data Type Handling:**
- Automatic normalization across platforms via `PlayerPrefsRuntimeJsonHelper`
- Type consistency: Ensures long→int, double→float conversions
- Null safety: Graceful handling of missing or corrupted data

---
## What's New in Version 3.3

- Inspect values in read-only mode, filter by type and sort numeric values.
- Review import counts before applying changes and retrieve the backup path after import.
- Read current macOS preferences without a fixed 1 MiB buffer and keep saved data out of native Apple logs.

## What's New in Version 3.2

- **Unity Package Manager distribution:** install from the package-only `v3.2.0` Git tag or the checksummed release tarball.
- **Unified release line:** the UPM package now includes the latest Viewer, Editor, Windows Registry, and PlayMode-test fixes from `main`.
- **Reproducible documentation:** package-local Markdown and the bundled PDF manual are generated and versioned together with the release.

---
## What's New in Version 3.1

- **Add Entry:** "+ Add" button creates new Int/Float/String entries with validation and a two-step overwrite guard for existing keys.
- **Delete All:** One button wipes all PlayerPrefs — with a confirmation dialog and a verified complete JSON backup in `Application.persistentDataPath`. Enumeration errors, dropped keys and unsupported values cancel deletion; a verified empty store is treated as a successful no-op. Single-entry Remove now also asks for confirmation.
- **Export / Import:** Export everything to a versioned, typed JSON document (clipboard + file); paste it back on any platform via the Import dialog with per-key error reporting.
- **Public mutation API:** `PlayerPrefsRuntime.SetInt/SetFloat/SetString/DeleteKey/DeleteAll/TryDeleteAll/ExportToJson/ImportFromJson`, the `Version` constant and the `OnEntryChanged` event for reacting to edits in game code.
- **Editor Window:** `Tools > PlayerPrefs Runtime Viewer > Open Viewer` works without Play Mode: search, sort, edit, add, delete, export/import.
- **WebGL support:** the viewer now enumerates PlayerPrefs on WebGL builds.
- **Device gesture:** opt-in 3-finger hold (2s) opens the viewer — `PlayerPrefsRuntime.EnableGestureTrigger()`.
- **JSON pretty-print:** JSON string values are displayed formatted in the entry dialog; "Copy Value" copies the raw value.
- **Type filters & size indicator:** filter the list by Int/Float/String and see the total data size (WebGL has a 1 MB cap).
- **Collapsible toolbar:** the "Tools" button next to the close button shows/hides the action bar and the type filters. They start hidden, so the header stays compact and the entry list keeps the screen space.
- **Virtualized list:** the viewer recycles a small pool of rows, so thousands of entries scroll smoothly.
- **Automated tests:** EditMode coverage for parsers, serialization and mutations, plus
  PlayMode smoke tests for the runtime viewer lifecycle.

---
## What's New in Version 3.0

### Edit Mode
The biggest addition in v3.0 is the ability to **edit PlayerPrefs at runtime**:

- **Toggle Edit Mode:** Click any entry to open the detail dialog, then click "Edit" to enable editing
- **Type-Safe Editing:** Validates input based on the entry type (Int, Float, String)
- **Real-Time Validation:** Shows error messages for invalid input before saving
- **Save Changes:** Click "Save" to apply changes directly to PlayerPrefs
- **Delete Entries:** Remove unwanted entries with the "Delete" button
- **Auto Refresh:** UI automatically updates after saving or deleting

This makes it easy to test different values, fix corrupted data, or manage player preferences during development and debugging.

### Use Cases
- **Testing:** Quickly modify values to test different game states
- **Debugging:** Fix corrupted or incorrect PlayerPrefs data on the fly
- **QA:** Adjust test parameters without rebuilding the app
- **Development:** Iterate faster by changing values in real-time

---
## Installation

### 1. **Download the Plugin**

**Option A (recommended):** Get from Unity Asset Store:
- [PlayerPrefs Runtime Tool with Viewer](https://assetstore.unity.com/packages/tools/utilities/playerprefs-runtime-tool-with-viewer-304550)

**Option B (UPM Git):** In `Window > Package Manager`, choose `+ > Add package from git URL...` and enter:

```text
https://github.com/Udovychenko-Dmytro/PlayerPrefs-Runtime-Tool.git#v3.3.0
```

Once published, the `v3.3.0` tag will contain only the UPM package at its repository root.

**Option C (UPM tarball):** Download [`com.dmytroudovychenko.playerprefs-runtime-tool-3.3.0.tgz`](https://github.com/Udovychenko-Dmytro/PlayerPrefs-Runtime-Tool/releases/download/v3.3.0/com.dmytroudovychenko.playerprefs-runtime-tool-3.3.0.tgz) and [`SHA256SUMS`](https://github.com/Udovychenko-Dmytro/PlayerPrefs-Runtime-Tool/releases/download/v3.3.0/SHA256SUMS), verify the checksum, then choose `+ > Add package from tarball...`.

**Option D (`.unitypackage`):** Download [`PlayerPrefsRuntimeTool-3.3.0.unitypackage`](https://github.com/Udovychenko-Dmytro/PlayerPrefs-Runtime-Tool/releases/download/3.3.0/PlayerPrefsRuntimeTool-3.3.0.unitypackage) and import it via `Assets > Import Package > Custom Package`.

**Option E:** Clone the repository and copy `Assets/DmytroUdovychenko/PlayerPrefsRuntimeTool` into your Unity project:

```bash
git clone https://github.com/Udovychenko-Dmytro/PlayerPrefs-Runtime-Tool.git
```

### 2. **Enable the Tool**

To enable the PlayerPrefsRuntime Tool, define the `PLAYER_PREFS_RUNTIME_TOOL` scripting symbol:

Go to `Edit > Project Settings > Player`.
Under the Other Settings tab, find Scripting Define Symbols.
Add PLAYER_PREFS_RUNTIME_TOOL to the list, separated by a semicolon if other symbols are present.

### 3. **UI Viewer Setup (Optional)**

The UI Viewer is automatically configured and requires no additional setup. However, you can customize the appearance by modifying `Scripts/PlayerPrefsView/PlayerPrefsRuntimeViewConstants.cs`:

**Color Customization:**
- Panel colors: `PanelColor`, `HeaderColor`, `AccentColor`
- Row colors: `RowColorEven`, `RowColorOdd`
- Text colors: `ValueTextColor`, `BadgeLabelColor`
- Control colors: `ControlNormalColor`, `CloseButtonNormalColor`

**Layout Customization:**
- Row dimensions: `RowFixedHeight`, `RowSpacing`, `RowPaddingHorizontal`
- Font sizes: `NameFontSize`, `ValueFontSize`, `BadgeFontSize`
- Text limits: `MaxNameTextLength`, `MaxValueTextLength`

**Performance Settings:**
- Scroll sensitivity: `ScrollSensitivity`
- Scroll deceleration: `ScrollDecelerationRate`
- Canvas scaling: `CanvasMatchWidthOrHeight`

The UI Viewer automatically creates required components (Event System, Canvas) if they don't exist.

## Usage

### Basic API Usage

```csharp
using System.Collections.Generic;
using UnityEngine;
#if PLAYER_PREFS_RUNTIME_TOOL
using DmytroUdovychenko.PlayerPrefsRuntimeTool;
#endif

public class PlayerPrefsRuntimeExample : MonoBehaviour
{
    private void Start()
    {
#if PLAYER_PREFS_RUNTIME_TOOL
        // (Optional) create some data
        PlayerPrefs.SetInt("TEST_INT", 42);
        PlayerPrefs.SetFloat("TEST_FLOAT", 3.14159f);
        PlayerPrefs.SetString("TEST_STRING", "Hello");
        PlayerPrefs.Save();

        // Retrieve all PlayerPrefs as Dictionary<key, value>
        Dictionary<string, object> allPrefs = PlayerPrefsRuntime.GetAllPlayerPrefs();

        // Inspect the count without dumping the data
        Debug.Log($"Found {allPrefs.Count} PlayerPrefs entries");

        // Show the interactive UI viewer
        PlayerPrefsRuntime.ShowAllPlayerPrefs();

        // The UI viewer now supports editing (v3.0):
        // 1. Click on any entry in the list
        // 2. Click "Edit" button to enter edit mode
        // 3. Modify the value in the input field
        // 4. Click "Save" to apply changes
        // 5. Click "Remove" to remove the entry
#endif
    }
}
```

### Demo Scene

The included demo scene (`Assets/DmytroUdovychenko/PlayerPrefsRuntimeTool/Demo/DemoScene.unity`) showcases:

**Test Data Generation**
- String types: Short, medium, long, very long (100+ lines), Unicode (Russian, Ukrainian, Japanese)
- Numeric types: Integers (positive, negative, zero), Floats (small, large, decimal)
- Special cases: JSON data, keys with special characters and Unicode

**Interactive Demo**
- Press **"P" key** to open the viewer (close via the **X** button)
- On-screen demo buttons: **Show Viewer / Log All / Reset Demo Data** (works on devices)
- **3-finger hold (2s)** opens the viewer on touch devices (gesture is enabled by the demo)
- Automatically shows viewer after 1s delay on start
- Demonstrates complete workflow: add data → retrieve → display → edit
- **Try editing:** Click any entry, press "Edit", modify the value, and save

**Key Demo Features**
- Full Unicode support (Cyrillic, Japanese, special characters)
- Large string values (100 lines)
- Cross-platform data consistency
- Search and sorting with diverse data types
- Live editing and validation

To use the demo:
1. Open the demo scene
2. Press Play in the Unity Editor
3. Press **"P"** to show the UI viewer (close via **X**)
4. Use search and sort features to explore the data

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## API Reference

| Method | Description |
|--------|-------------|
| `PlayerPrefsRuntime.GetAllPlayerPrefs()` | Returns `Dictionary<string, object>` with all PlayerPrefs |
| `PlayerPrefsRuntime.LogAllPlayerPrefs()` | Logs all entries to Unity Console |
| `PlayerPrefsRuntime.SetReadOnly(bool)` | Block or allow tool writes for this session |
| `PlayerPrefsRuntime.IsReadOnly` | Read the global restriction |
| `PlayerPrefsRuntime.ShowAllPlayerPrefs(filter)` | Open the viewer with an initial search |
| `PlayerPrefsRuntime.ShowAllPlayerPrefs()` | Shows the interactive UI viewer |
| `PlayerPrefsRuntime.IsVisible` | Returns `true` if the UI viewer is currently visible |
| `PlayerPrefsRuntime.Version` | Package version constant (e.g. `"3.3.0"`) |
| `PlayerPrefsRuntime.SetInt/SetFloat/SetString(key, value)` | Sets a value and saves immediately |
| `PlayerPrefsRuntime.DeleteKey(key)` | Deletes a single entry and saves |
| `PlayerPrefsRuntime.DeleteAll()` | Deletes ALL entries only after a complete JSON backup succeeds |
| `PlayerPrefsRuntime.TryDeleteAll()` | Same safe delete operation; returns whether deletion succeeded or the store was verified empty |
| `PlayerPrefsRuntime.ExportToJson()` | Exports all entries to a versioned, typed JSON string |
| `PlayerPrefsRuntime.ImportFromJson(json)` | Imports entries from JSON; returns `PlayerPrefsRuntimeImportResult` with per-key errors |
| `PlayerPrefsRuntime.OnEntryChanged` | Event raised after any entry is changed through the tool (`null` key = DeleteAll) |
| `PlayerPrefsRuntime.EnableGestureTrigger()` | Enables the 3-finger-hold gesture that opens the viewer |
| `PlayerPrefsRuntime.DisableGestureTrigger()` | Disables the gesture trigger |
| `PlayerPrefsRuntime.IsGestureTriggerEnabled` | Returns `true` while the gesture trigger is active |

## Contact

For any questions, suggestions, or feedback, please contact:

- **LinkedIn:** [https://www.linkedin.com/in/dmytro-udovychenko/](https://www.linkedin.com/in/dmytro-udovychenko/)
