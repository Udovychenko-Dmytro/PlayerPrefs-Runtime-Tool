// ====================================================
// PlayerPrefsRuntime Tool - Unity Plugin
// Author: Dmytro Udovychenko
// Contact: https://www.linkedin.com/in/dmytro-udovychenko/
// License: MIT
// © 2025 Dmytro Udovychenko. All rights reserved.
// ====================================================

#if PLAYER_PREFS_RUNTIME_TOOL
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace DmytroUdovychenko.PlayerPrefsRuntimeTool.Editor
{
    /// <summary>
    /// Editor window for viewing and editing PlayerPrefs without entering Play Mode.
    /// Note: on macOS the plist-based fetcher can lag slightly behind fresh writes
    /// (cfprefsd flushes lazily) — press Refresh again if a value looks stale.
    /// </summary>
    public sealed class PlayerPrefsRuntimeEditorWindow : EditorWindow
    {
        private enum SortColumn
        {
            Key,
            Type,
            Value
        }

        private const float RowHeight = 23f;
        private const float TypeWidth = 76f;
        private const float ButtonWidth = 54f;
        private const float Gap = 4f;
        private const float Inset = 8f;
        private GUIStyle m_typeLabel;
        private GUIStyle m_searchHint;
        private static readonly string[] s_filters = { "All types", "Int", "Float", "String", "Other" };

        private static readonly string[] s_newTypeOptions = { "Int", "Float", "String" };

        private readonly List<PlayerPrefsRuntimeEntry> m_entries = new List<PlayerPrefsRuntimeEntry>();

        private readonly List<PlayerPrefsRuntimeEntry> m_visible = new List<PlayerPrefsRuntimeEntry>();
        private int m_filter;
        [SerializeField] private bool m_viewOnly;
        private bool IsReadOnly => m_viewOnly || PlayerPrefsRuntime.IsReadOnly;
        private bool IsFiltered => m_filter != 0 || m_searchQuery.Length != 0;
        private string m_searchQuery = string.Empty;
        private Vector2 m_scrollPosition;
        private SortColumn m_sortColumn = SortColumn.Key;
        private bool m_sortAscending = true;
        private string m_editKey;
        private string m_editValueText = string.Empty;
        private string m_newKey = string.Empty;
        private int m_newTypeIndex = 2;
        private string m_newValueText = string.Empty;

        [InitializeOnLoadMethod]
        private static void ObservePlayMode()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode || state == PlayModeStateChange.EnteredEditMode)
            {
                PlayerPrefsRuntime.BeginSession();
            }
        }

        [MenuItem("Tools/PlayerPrefs Runtime Viewer/Open Viewer")]
        private static void ShowWindow()
        {
            PlayerPrefsRuntimeEditorWindow window = GetWindow<PlayerPrefsRuntimeEditorWindow>("PlayerPrefs Runtime");
            window.Show();
        }

        private void OnEnable()
        {
            minSize = new Vector2(490f, 185f);
            RefreshEntries();
        }

        private void OnGUI()
        {
            DrawToolbar();
            DrawSearchBar();
            DrawColumnHeaders();
            DrawEntryList();
            if (!IsReadOnly)
            {
                DrawAddRow();
            }
        }

        private void ResetEdit()
        {
            m_editKey = null;
            m_editValueText = string.Empty;
            GUI.FocusControl(null);
        }

        private void RefreshEntries()
        {
            m_editKey = null;
            m_editValueText = string.Empty;
            m_entries.Clear();

            Dictionary<string, object> prefs = PlayerPrefsRuntime.GetAllPlayerPrefs();
            foreach (KeyValuePair<string, object> pair in prefs)
            {
                m_entries.Add(new PlayerPrefsRuntimeEntry(pair.Key, pair.Value));
            }

            SortEntries();
        }

        private void SortEntries()
        {
            Comparison<PlayerPrefsRuntimeEntry> comparison;
            switch (m_sortColumn)
            {
                case SortColumn.Type:
                    comparison = (x, y) => StringComparer.Ordinal.Compare(x.DisplayType, y.DisplayType);
                    break;
                case SortColumn.Value:
                    comparison = PlayerPrefsRuntimeEntry.CompareValues;
                    break;
                default:
                    comparison = (x, y) => StringComparer.Ordinal.Compare(x.Name, y.Name);
                    break;
            }

            m_entries.Sort((x, y) =>
            {
                int order = m_sortAscending ? comparison(x, y) : comparison(y, x);
                return order == 0 ? StringComparer.Ordinal.Compare(x.Name, y.Name) : order;
            });
            FilterEntries();
        }

        private void FilterEntries()
        {
            m_visible.Clear();
            foreach (PlayerPrefsRuntimeEntry entry in m_entries)
            {
                int type = entry.Type == "Int32" ? 1 : entry.Type == "Single" ? 2 : entry.Type == "String" ? 3 : 4;
                if (m_filter != 0 && m_filter != type)
                {
                    continue;
                }
                if (m_searchQuery.Length == 0 || Contains(entry.Name, m_searchQuery)
                    || Contains(entry.DisplayType, m_searchQuery) || Contains(entry.Type, m_searchQuery) || Contains(entry.Value, m_searchQuery))
                {
                    m_visible.Add(entry);
                }
            }
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("Refresh", EditorStyles.toolbarButton))
            {
                ResetEdit();
                RefreshEntries();
                GUIUtility.ExitGUI();
            }

            using (new EditorGUI.DisabledScope(PlayerPrefsRuntime.IsReadOnly))
            {
                bool viewOnly = GUILayout.Toggle(IsReadOnly, new GUIContent("Read-only",
                    "Block changes in this window. The API can also enforce read-only mode globally."), EditorStyles.toolbarButton);
                if (!PlayerPrefsRuntime.IsReadOnly && viewOnly != m_viewOnly)
                {
                    m_viewOnly = viewOnly;
                    ResetEdit();
                    GUIUtility.ExitGUI();
                }
            }

            GUILayout.FlexibleSpace();
            if (GUILayout.Button(new GUIContent("Export...", "Export all supported keys, including hidden rows."), EditorStyles.toolbarButton))
            {
                ExportToFile();
                GUIUtility.ExitGUI();
            }
            using (new EditorGUI.DisabledScope(IsReadOnly))
            {
                if (GUILayout.Button("Import...", EditorStyles.toolbarButton))
                {
                    ImportFromFile();
                    GUIUtility.ExitGUI();
                }
                using (new EditorGUI.DisabledScope(IsFiltered || m_entries.Count == 0))
                {
                    if (GUILayout.Button(new GUIContent("Delete All...", "Clear search and type filters before deleting all keys."),
                        EditorStyles.toolbarButton))
                    {
                        DeleteAllEntries();
                        GUIUtility.ExitGUI();
                    }
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawSearchBar()
        {
            EditorGUILayout.Space(Gap);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(Inset - 2f);
            EditorGUI.BeginChangeCheck();
            Rect search = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight, EditorStyles.toolbarSearchField);
            Rect clear = new Rect(search.xMax - 22f, search.y, 22f, search.height);
            bool showClear = m_searchQuery.Length > 0;
            if (showClear)
            {
                search.xMax = clear.x - Gap;
            }
            GUI.SetNextControlName("PlayerPrefsSearch");
            m_searchQuery = EditorGUI.TextField(search, m_searchQuery, EditorStyles.toolbarSearchField);
            if (showClear && GUI.Button(clear, new GUIContent("×", "Clear search"), EditorStyles.miniButton))
            {
                m_searchQuery = string.Empty;
                GUI.FocusControl(null);
                GUI.changed = true;
            }
            if (m_searchQuery.Length == 0 && GUI.GetNameOfFocusedControl() != "PlayerPrefsSearch")
            {
                m_searchHint ??= new GUIStyle(EditorStyles.centeredGreyMiniLabel) { alignment = TextAnchor.MiddleLeft };
                search.xMin += 18f;
                GUI.Label(search, PlayerPrefsRuntimeViewConstants.SearchHint, m_searchHint);
            }
            m_filter = EditorGUILayout.Popup(m_filter, s_filters, GUILayout.Width(92f));
            if (EditorGUI.EndChangeCheck())
            {
                FilterEntries();
                m_scrollPosition = Vector2.zero;
            }
            string count = m_entries.Count == 1 ? "1 key" : $"{m_entries.Count} keys";
            GUILayout.Label(IsFiltered ? $"{m_visible.Count} of {count}" : count, EditorStyles.miniLabel,
                GUILayout.ExpandWidth(false), GUILayout.Height(EditorGUIUtility.singleLineHeight));
            GUILayout.Space(Inset);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(Gap);
        }

        private void Columns(Rect row, out Rect key, out Rect type, out Rect value, out Rect first, out Rect last)
        {
            row.xMin += Inset - Gap;
            row.y += (RowHeight - EditorGUIUtility.singleLineHeight) * 0.5f;
            row.height = EditorGUIUtility.singleLineHeight;
            last = new Rect(row.xMax - ButtonWidth - Gap, row.y, ButtonWidth, row.height);
            first = new Rect(last.x - ButtonWidth - Gap, row.y, ButtonWidth, row.height);
            if (IsReadOnly)
            {
                first.x = row.xMax;
            }
            float textWidth = first.x - row.x - TypeWidth - 4f * Gap;
            key = new Rect(row.x + Gap, row.y, textWidth * 0.43f, row.height);
            type = new Rect(key.xMax + Gap, row.y, TypeWidth, row.height);
            value = new Rect(type.xMax + Gap, row.y, first.x - type.xMax - 2f * Gap, row.height);
        }

        private void DrawColumnHeaders()
        {
            Rect header = GUILayoutUtility.GetRect(0f, RowHeight, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(header, new Color(0f, 0f, 0f, 0.12f));
            header.width -= GUI.skin.verticalScrollbar.fixedWidth + 2f;
            Columns(header, out Rect key, out Rect type, out Rect value, out _, out _);
            DrawColumnHeader(key, "Key", SortColumn.Key);
            DrawColumnHeader(type, "Type", SortColumn.Type);
            DrawColumnHeader(value, "Value", SortColumn.Value);
        }

        private void DrawColumnHeader(Rect rect, string title, SortColumn column)
        {
            string arrow = m_sortColumn == column ? (m_sortAscending ? " ▲" : " ▼") : string.Empty;
            if (GUI.Button(rect, title + arrow, EditorStyles.boldLabel))
            {
                m_sortAscending = m_sortColumn != column || !m_sortAscending;
                m_sortColumn = column;
                m_scrollPosition = Vector2.zero;
                SortEntries();
                GUI.FocusControl(null);
            }
        }

        private void DrawEntryList()
        {
            Rect area = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandHeight(true), GUILayout.ExpandWidth(true));
            if (m_visible.Count == 0)
            {
                GUI.Label(area, IsFiltered ? "No matches. Clear search or type filters." : "No PlayerPrefs entries found.",
                    EditorStyles.centeredGreyMiniLabel);
                return;
            }

            Rect content = new Rect(0f, 0f, area.width - GUI.skin.verticalScrollbar.fixedWidth - 2f, RowHeight * m_visible.Count);
            m_scrollPosition = GUI.BeginScrollView(area, m_scrollPosition, content);
            int first = Mathf.Max(0, Mathf.FloorToInt(m_scrollPosition.y / RowHeight));
            int end = Mathf.Min(m_visible.Count, first + Mathf.CeilToInt(area.height / RowHeight) + 1);
            for (int i = first; i < end; i++)
            {
                Rect row = new Rect(0f, i * RowHeight, content.width, RowHeight);
                if (!IsReadOnly && m_editKey == m_visible[i].Name)
                {
                    EditorGUI.DrawRect(row, new Color(0.22f, 0.53f, 0.88f, 0.19f));
                    EditorGUI.DrawRect(new Rect(row.x, row.y, 3f, row.height), EditorGUIUtility.isProSkin
                        ? PlayerPrefsRuntimeViewConstants.AccentColor : PlayerPrefsRuntimeViewConstants.PrimaryColor);
                }
                else if (i % 2 == 0)
                {
                    EditorGUI.DrawRect(row, new Color(0f, 0f, 0f, 0.07f));
                }
                DrawEntryRow(row, m_visible[i]);
            }
            GUI.EndScrollView();
        }

        private static void DrawCell(Rect rect, string text, string tooltip)
        {
            string preview = PlayerPrefsRuntimeValueDisplay.Preview(text, 180, "…");
            GUIContent label = new GUIContent(preview.Replace('\n', ' ').Replace('\r', ' '), tooltip);
            if (EditorStyles.label.CalcSize(label).x > rect.width)
            {
                int length = EditorStyles.label.GetCursorStringIndex(rect, label, new Vector2(rect.xMax - 18f, rect.center.y));
                length = Mathf.Clamp(length, 0, label.text.Length);
                if (length > 0 && char.IsHighSurrogate(label.text[length - 1]))
                {
                    length--;
                }
                label.text = label.text.Substring(0, length) + "…";
            }
            if (GUI.Button(rect, label, EditorStyles.label))
            {
                EditorGUIUtility.systemCopyBuffer = text;
            }
        }

        private void DrawEntryRow(Rect row, PlayerPrefsRuntimeEntry entry)
        {
            Columns(row, out Rect key, out Rect type, out Rect value, out Rect first, out Rect last);
            DrawCell(key, entry.Name, "Click to copy the full key.");
            m_typeLabel ??= new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleLeft };
            m_typeLabel.normal.textColor = PlayerPrefsRuntimeViewConstants.TypeColor(entry.Type, !EditorGUIUtility.isProSkin);
            GUI.Label(type, entry.DisplayType, m_typeLabel);
            if (!IsReadOnly && m_editKey == entry.Name)
            {
                m_editValueText = EditorGUI.TextField(value, m_editValueText);
                if (GUI.Button(first, "Save", EditorStyles.miniButton))
                {
                    ApplyEdit(entry, m_editValueText);
                    GUIUtility.ExitGUI();
                }
                if (GUI.Button(last, "Cancel", EditorStyles.miniButton))
                {
                    ResetEdit();
                }
                return;
            }

            string size = PlayerPrefsRuntimeEntry.FormatByteSize(entry.EstimateValueSizeBytes());
            DrawCell(value, entry.Value, size + ". Click to copy the full value.");
            if (IsReadOnly)
            {
                return;
            }

            bool editable = entry.CanEdit && PlayerPrefsRuntimeValueDisplay.IsEditableInline(entry.Value, out _)
                && entry.Value.IndexOf('\n') < 0 && entry.Value.IndexOf('\r') < 0;
            using (new EditorGUI.DisabledScope(!editable))
            {
                if (GUI.Button(first, new GUIContent("Edit", editable ? "Edit value" : "Use JSON import for long or multiline values. Only Int, Float and String can be edited."), EditorStyles.miniButton))
                {
                    ResetEdit();
                    m_editKey = entry.Name;
                    m_editValueText = entry.Value;
                }
            }
            if (GUI.Button(last, "Delete", EditorStyles.miniButton))
            {
                DeleteEntry(entry.Name);
                GUIUtility.ExitGUI();
            }
        }

        private void DrawAddRow()
        {
            EditorGUILayout.Space(Gap);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(Inset - 2f);
            GUILayout.Label("Key", GUILayout.Width(28f));
            m_newKey = EditorGUILayout.TextField(m_newKey, GUILayout.MinWidth(70f));
            m_newTypeIndex = EditorGUILayout.Popup(m_newTypeIndex, s_newTypeOptions, GUILayout.Width(TypeWidth));
            GUILayout.Label("Value", GUILayout.Width(38f));
            m_newValueText = EditorGUILayout.TextField(m_newValueText, GUILayout.MinWidth(70f));
            using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(m_newKey)))
            {
                if (GUILayout.Button("Add", GUILayout.Width(ButtonWidth)))
                {
                    AddNewEntry();
                    GUIUtility.ExitGUI();
                }
            }
            GUILayout.Space(Inset - 2f);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(Gap);
        }

        private static bool Contains(string source, string filter)
        {
            return !string.IsNullOrEmpty(source) && source.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void ApplyEdit(PlayerPrefsRuntimeEntry entry, string newValueText)
        {
            switch (entry.Type)
            {
                case "Int32":
                    if (int.TryParse(newValueText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue))
                    {
                        PlayerPrefsRuntime.SetInt(entry.Name, intValue);
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Invalid value", $"'{newValueText}' is not a valid Int32.", "OK");
                        return;
                    }
                    break;

                case "Single":
                    if (float.TryParse(newValueText, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue))
                    {
                        PlayerPrefsRuntime.SetFloat(entry.Name, floatValue);
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Invalid value", $"'{newValueText}' is not a valid Float.", "OK");
                        return;
                    }
                    break;

                case "String":
                    PlayerPrefsRuntime.SetString(entry.Name, newValueText);
                    break;

                default:
                    EditorUtility.DisplayDialog("Unsupported type", $"Editing values of type '{entry.Type}' is not supported.", "OK");
                    return;
            }

            m_editKey = null;
            RefreshEntries();
        }

        private void DeleteEntry(string key)
        {
            if (!EditorUtility.DisplayDialog("Remove entry", $"Remove PlayerPrefs entry '{key}'?", "Delete", "Cancel"))
            {
                return;
            }

            PlayerPrefsRuntime.DeleteKey(key);
            RefreshEntries();
        }

        private void DeleteAllEntries()
        {
            bool confirmed = EditorUtility.DisplayDialog(
                "Delete ALL PlayerPrefs?",
                "This removes every PlayerPrefs entry, including engine-managed keys. If entries exist, the operation is cancelled unless a verified complete JSON backup is saved to persistentDataPath first. This cannot be undone.",
                "Delete All",
                "Cancel");

            if (!confirmed)
            {
                return;
            }

            if (!PlayerPrefsRuntime.TryDeleteAll())
            {
                EditorUtility.DisplayDialog(
                    "Delete All cancelled",
                    "A complete PlayerPrefs snapshot and backup could not be verified. No entries were deleted; see the Console for details.",
                    "OK");
                return;
            }

            m_editKey = null;
            m_editValueText = string.Empty;
            RefreshEntries();
        }

        private void ExportToFile()
        {
            string path = EditorUtility.SaveFilePanel("Export PlayerPrefs", string.Empty, "playerprefs_export.json", "json");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            try
            {
                string json = PlayerPrefsRuntimeWriter.ExportToJson(out int count, out bool complete);
                if (!complete && !EditorUtility.DisplayDialog("Incomplete snapshot",
                    PlayerPrefsRuntime.IsReadOnly
                        ? $"Read-only mode exports saved preferences only. Unsaved changes may be missing ({count} entries)."
                        : $"Only {count} entries can be exported. This file may be incomplete.", "Export anyway", "Cancel"))
                {
                    return;
                }
                File.WriteAllText(path, json);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[PlayerPrefsRuntime] Export file write failed: {exception.GetType().Name}");
                EditorUtility.DisplayDialog("Export failed", $"Could not write to:\n{path}\n\n{exception.Message}", "OK");
                return;
            }

            EditorUtility.DisplayDialog("Export complete", $"PlayerPrefs exported to:\n{path}", "OK");
        }

        private void ImportFromFile()
        {
            string path = EditorUtility.OpenFilePanel("Import PlayerPrefs", string.Empty, "json");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            string json;
            try
            {
                json = File.ReadAllText(path);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[PlayerPrefsRuntime] Import file read failed: {exception.GetType().Name}");
                EditorUtility.DisplayDialog("Import failed", $"Could not read:\n{path}\n\n{exception.Message}", "OK");
                return;
            }

            PlayerPrefsRuntimeParseResult preview = PlayerPrefsRuntimeJsonSerializer.Parse(json);
            if (preview.Entries.Count != 0 && !EditorUtility.DisplayDialog("Import PlayerPrefs?",
                preview.DescribeImport(PlayerPrefs.HasKey), "Import", "Cancel"))
            {
                return;
            }
            PlayerPrefsRuntimeImportResult result = PlayerPrefsRuntime.ImportFromJson(json);

            StringBuilder message = new StringBuilder();
            message.AppendFormat("Imported {0} entries, {1} errors.", result.ImportedCount, result.Errors.Count);

            int displayedErrors = Mathf.Min(result.Errors.Count, 10);
            for (int i = 0; i < displayedErrors; i++)
            {
                message.AppendLine();
                message.Append(string.IsNullOrEmpty(result.Errors[i].Key) ? "-" : result.Errors[i].Key);
                message.Append(": ");
                message.Append(result.Errors[i].Message);
            }

            if (result.Errors.Count > displayedErrors)
            {
                message.AppendLine();
                message.AppendFormat("...and {0} more.", result.Errors.Count - displayedErrors);
            }

            if (result.BackupPath != null)
            {
                message.AppendLine().Append("Backup: ").Append(result.BackupPath);
            }

            EditorUtility.DisplayDialog("Import finished", message.ToString(), "OK");
            RefreshEntries();
        }

        private void AddNewEntry()
        {
            string key = m_newKey != null ? m_newKey.Trim() : string.Empty;
            if (!PlayerPrefsRuntimeWriter.IsValidKey(key))
            {
                EditorUtility.DisplayDialog("Invalid key", "Key cannot be empty or contain a null character.", "OK");
                return;
            }

            bool keyAlreadyExists = PlayerPrefs.HasKey(key) || m_entries.Exists(entry => string.Equals(entry.Name, key, StringComparison.Ordinal));
            if (keyAlreadyExists)
            {
                bool overwrite = EditorUtility.DisplayDialog(
                    "Key already exists",
                    $"Key '{key}' already exists. Overwrite it (its type may change)?",
                    "Overwrite",
                    "Cancel");

                if (!overwrite)
                {
                    return;
                }
            }

            switch (m_newTypeIndex)
            {
                case 0:
                    if (int.TryParse(m_newValueText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue))
                    {
                        PlayerPrefsRuntime.SetInt(key, intValue);
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Invalid value", $"'{m_newValueText}' is not a valid Int32.", "OK");
                        return;
                    }
                    break;

                case 1:
                    if (float.TryParse(m_newValueText, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue))
                    {
                        PlayerPrefsRuntime.SetFloat(key, floatValue);
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Invalid value", $"'{m_newValueText}' is not a valid Float.", "OK");
                        return;
                    }
                    break;

                default:
                    PlayerPrefsRuntime.SetString(key, m_newValueText ?? string.Empty);
                    break;
            }

            m_newKey = string.Empty;
            m_newValueText = string.Empty;
            GUI.FocusControl(null);
            RefreshEntries();
        }
    }
}
#endif
