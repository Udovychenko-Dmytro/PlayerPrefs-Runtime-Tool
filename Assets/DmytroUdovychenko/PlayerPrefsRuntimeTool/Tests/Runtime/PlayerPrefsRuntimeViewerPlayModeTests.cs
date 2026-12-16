// ====================================================
// PlayerPrefsRuntime Tool - Unity Plugin
// Author: Dmytro Udovychenko
// Contact: https://www.linkedin.com/in/dmytro-udovychenko/
// License: MIT
// © 2025 Dmytro Udovychenko. All rights reserved.
// ====================================================

#if PLAYER_PREFS_RUNTIME_TOOL
using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace DmytroUdovychenko.PlayerPrefsRuntimeTool.Tests
{
    /// <summary>
    /// PlayMode smoke tests for <see cref="PlayerPrefsRuntimeViewer"/>: they build the real canvas
    /// in a running player loop and assert the lifecycle (show → visible + canvas exists → hide →
    /// gone). This catches NullReferenceExceptions and broken layout/build chains in the viewer and
    /// its builder that the EditMode logic tests cannot reach.
    /// </summary>
    public class PlayerPrefsRuntimeViewerPlayModeTests
    {
        private const string CanvasName = "PlayerPrefsRuntimeCanvas";

        private PlayerPrefsRuntimeViewer m_viewer;

        private static List<PlayerPrefsRuntimeEntry> SampleEntries()
        {
            return new List<PlayerPrefsRuntimeEntry>
            {
                new PlayerPrefsRuntimeEntry("score", 42),
                new PlayerPrefsRuntimeEntry("volume", 0.5f),
                new PlayerPrefsRuntimeEntry("player_name", "Alice")
            };
        }

        private static GameObject FindDescendant(GameObject root, string name)
        {
            Transform[] descendants = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < descendants.Length; i++)
            {
                if (descendants[i].name == name)
                {
                    return descendants[i].gameObject;
                }
            }

            return null;
        }

        [TearDown]
        public void TearDown()
        {
            if (m_viewer != null)
            {
                m_viewer.Hide();
                m_viewer = null;
            }

            // Force-remove any canvas the viewer may have left pending destruction so the next
            // test starts from a clean scene (Hide() uses deferred Destroy).
#if UNITY_2023_1_OR_NEWER
            Canvas[] canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
#else
            Canvas[] canvases = UnityEngine.Object.FindObjectsOfType<Canvas>();
#endif
            foreach (Canvas canvas in canvases)
            {
                if (canvas != null && canvas.gameObject.name == CanvasName)
                {
                    UnityEngine.Object.DestroyImmediate(canvas.gameObject);
                }
            }
        }

        [UnityTest]
        public IEnumerator GestureTrigger_DestroyedWhileDisabled_ReleasesManagedReference()
        {
            PlayerPrefsRuntime.EnableGestureTrigger();
            System.Reflection.FieldInfo instance = typeof(PlayerPrefsRuntimeGestureTrigger).GetField(
                "s_instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            Assert.That(instance, Is.Not.Null);
            PlayerPrefsRuntimeGestureTrigger trigger = (PlayerPrefsRuntimeGestureTrigger)instance.GetValue(null);
            Assert.That(trigger != null, Is.True);
            PlayerPrefsRuntime.DisableGestureTrigger();
            UnityEngine.Object.Destroy(trigger.gameObject);
            yield return null;

            // Unity's overloaded null check also succeeds for a destroyed native object.
            Assert.That(ReferenceEquals(instance.GetValue(null), null), Is.True,
                "A static reference kept the destroyed gesture trigger alive.");
        }

        [UnityTest]
        public IEnumerator ShowEntries_MakesViewerVisibleAndBuildsCanvas()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();

            m_viewer.ShowEntries(SampleEntries());
            yield return null; // let the canvas build for a frame

            Assert.That(m_viewer.IsVisible, Is.True);
            Assert.That(GameObject.Find(CanvasName), Is.Not.Null, "Viewer canvas should exist in the scene.");
        }

        [UnityTest]
        public IEnumerator Hide_DestroysCanvasAndClearsVisibility()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;
            Assume.That(m_viewer.IsVisible, Is.True);

            m_viewer.Hide();
            yield return null; // deferred Destroy resolves at end of frame

            Assert.That(m_viewer.IsVisible, Is.False);
            Assert.That(GameObject.Find(CanvasName), Is.Null, "Viewer canvas should be gone after Hide.");
            m_viewer = null; // already hidden; skip the TearDown Hide
        }

        [UnityTest]
        public IEnumerator ShowEntries_EmptyList_StaysVisibleWithoutErrors()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();

            m_viewer.ShowEntries(new List<PlayerPrefsRuntimeEntry>());
            yield return null;

            Assert.That(m_viewer.IsVisible, Is.True);
        }

        [UnityTest]
        public IEnumerator ShowEntries_CalledTwice_RefreshesWithoutErrors()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();

            m_viewer.ShowEntries(SampleEntries());
            yield return null;
            m_viewer.ShowEntries(SampleEntries()); // refresh the already-open viewer
            yield return null;

            Assert.That(m_viewer.IsVisible, Is.True);
            Assert.That(GameObject.Find(CanvasName), Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator ShowEntries_AfterExternalCanvasDestroy_RebuildsVisibleRows()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;

            GameObject originalCanvas = GameObject.Find(CanvasName);
            Assume.That(originalCanvas, Is.Not.Null);
            UnityEngine.Object.Destroy(originalCanvas);
            yield return null;

            m_viewer.ShowEntries(SampleEntries());
            yield return null;

            GameObject rebuiltCanvas = GameObject.Find(CanvasName);
            Assert.That(rebuiltCanvas, Is.Not.Null);

            Transform[] descendants = rebuiltCanvas.GetComponentsInChildren<Transform>(true);
            int activeRows = 0;
            for (int i = 0; i < descendants.Length; i++)
            {
                if (descendants[i].name == PlayerPrefsRuntimeViewConstants.RowName
                    && descendants[i].gameObject.activeSelf)
                {
                    activeRows++;
                }
            }

            Assert.That(activeRows, Is.GreaterThan(0), "The rebuilt Canvas should contain active entry rows.");
        }

        [UnityTest]
        public IEnumerator Header_TitleAndSubtitleBandsDoNotOverlap()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;

            GameObject canvas = GameObject.Find(CanvasName);
            Assume.That(canvas, Is.Not.Null);

            GameObject title = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.TitleName);
            GameObject subtitle = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.SubtitleName);
            Assert.That(title, Is.Not.Null);
            Assert.That(subtitle, Is.Not.Null);

            Canvas.ForceUpdateCanvases();

            Vector3[] titleCorners = new Vector3[4];
            Vector3[] subtitleCorners = new Vector3[4];
            ((RectTransform)title.transform).GetWorldCorners(titleCorners);
            ((RectTransform)subtitle.transform).GetWorldCorners(subtitleCorners);

            // corner 0 = bottom-left, corner 2 = top-right
            float titleRight = titleCorners[2].x;
            float subtitleLeft = subtitleCorners[0].x;

            Assert.That(
                titleRight,
                Is.LessThanOrEqualTo(subtitleLeft),
                "The title must end before the entry count begins, even with a long status message.");

            Text titleText = title.GetComponent<Text>();
            Text subtitleText = subtitle.GetComponent<Text>();
            Assert.That(titleText.resizeTextForBestFit, Is.True, "The title must shrink instead of wrapping out of its band.");
            Assert.That(subtitleText.resizeTextForBestFit, Is.True, "The subtitle must shrink instead of wrapping out of its band.");
        }

        [UnityTest]
        public IEnumerator ToolsToggle_StartsCollapsedAndTogglesActionAndFilterBars()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;

            GameObject canvas = GameObject.Find(CanvasName);
            Assume.That(canvas, Is.Not.Null);

            GameObject toggleButton = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ToolsToggleButtonName);
            GameObject actionBar = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ActionBarName);
            GameObject filterBar = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.FilterBarName);
            GameObject header = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.HeaderName);

            Assert.That(toggleButton, Is.Not.Null);
            Assert.That(actionBar, Is.Not.Null);
            Assert.That(filterBar, Is.Not.Null);
            Assert.That(header, Is.Not.Null);

            RectTransform headerRect = (RectTransform)header.transform;

            Assert.That(actionBar.activeSelf, Is.False, "The action bar should be hidden by default.");
            Assert.That(filterBar.activeSelf, Is.False, "The filter bar should be hidden by default.");
            Assert.That(
                headerRect.sizeDelta.y,
                Is.EqualTo(PlayerPrefsRuntimeViewConstants.HeaderHeightCollapsed).Within(0.01f));

            toggleButton.GetComponent<Button>().onClick.Invoke();
            yield return null;

            Assert.That(actionBar.activeSelf, Is.True);
            Assert.That(filterBar.activeSelf, Is.True);
            Assert.That(
                headerRect.sizeDelta.y,
                Is.EqualTo(PlayerPrefsRuntimeViewConstants.HeaderHeightExpanded).Within(0.01f));

            toggleButton.GetComponent<Button>().onClick.Invoke();
            yield return null;

            Assert.That(actionBar.activeSelf, Is.False);
            Assert.That(filterBar.activeSelf, Is.False);
            Assert.That(
                headerRect.sizeDelta.y,
                Is.EqualTo(PlayerPrefsRuntimeViewConstants.HeaderHeightCollapsed).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator EntryDialog_ReopenAfterEditing_StartsInViewMode()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;

            GameObject canvas = GameObject.Find(CanvasName);
            Assume.That(canvas, Is.Not.Null);

            PlayerPrefsRuntimeEntryDialog dialog = new PlayerPrefsRuntimeEntryDialog();
            dialog.Show(canvas.transform, new PlayerPrefsRuntimeEntry("score", 42), null);
            yield return null;

            GameObject editButton = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.EditButtonName);
            Assume.That(editButton, Is.Not.Null);
            editButton.GetComponent<Button>().onClick.Invoke();

            dialog.Close();
            yield return null;
            dialog.Show(canvas.transform, new PlayerPrefsRuntimeEntry("name", "Alice"), null);
            yield return null;

            GameObject reopenedEditButton = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.EditButtonName);
            GameObject saveButton = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.SaveButtonName);
            GameObject valueInput = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ValueComponentName);
            GameObject valueText = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ValueTextName);

            Assert.That(reopenedEditButton, Is.Not.Null);
            Assert.That(reopenedEditButton.activeSelf, Is.True);
            Assert.That(saveButton, Is.Not.Null);
            Assert.That(saveButton.activeSelf, Is.False);
            Assert.That(valueInput, Is.Not.Null);
            Assert.That(valueInput.activeSelf, Is.False);
            Assert.That(valueText, Is.Not.Null);
            Assert.That(valueText.activeSelf, Is.True);

            reopenedEditButton.GetComponent<Button>().onClick.Invoke();
            Assert.That(reopenedEditButton.activeSelf, Is.False);
            Assert.That(saveButton.activeSelf, Is.True);
            Assert.That(valueInput.activeSelf, Is.True);
            Assert.That(valueText.activeSelf, Is.False);

            dialog.Close();
            yield return null;
        }

        [UnityTest]
        public IEnumerator EntryDialog_CopyAllAfterSave_UsesCurrentNormalizedValue()
        {
            string key = "__pprt_dialog_copy_test_" + Guid.NewGuid().ToString("N");
            string originalClipboard = GUIUtility.systemCopyBuffer;

            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;

            GameObject canvas = GameObject.Find(CanvasName);
            Assume.That(canvas, Is.Not.Null);

            PlayerPrefsRuntimeEntryDialog dialog = new PlayerPrefsRuntimeEntryDialog();
            try
            {
                dialog.Show(canvas.transform, new PlayerPrefsRuntimeEntry(key, 1.5f), null);
                yield return null;

                GameObject editButton = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.EditButtonName);
                GameObject saveButton = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.SaveButtonName);
                GameObject copyButton = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.CopyButtonName);
                GameObject valueInput = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ValueComponentName);

                Assert.That(editButton, Is.Not.Null);
                Assert.That(saveButton, Is.Not.Null);
                Assert.That(copyButton, Is.Not.Null);
                Assert.That(valueInput, Is.Not.Null);

                editButton.GetComponent<Button>().onClick.Invoke();
                valueInput.GetComponent<InputField>().text = "2.5000";
                saveButton.GetComponent<Button>().onClick.Invoke();
                copyButton.GetComponent<Button>().onClick.Invoke();

                Assert.That(PlayerPrefs.GetFloat(key), Is.EqualTo(2.5f).Within(0.0001f));
                Assert.That(
                    GUIUtility.systemCopyBuffer,
                    Is.EqualTo($"Key: {key}\nType: Single\nValue: 2.5"));
            }
            finally
            {
                dialog.Close();
                PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
                GUIUtility.systemCopyBuffer = originalClipboard;
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator EntryDialog_Save_WhenChangeHandlerClosesDialog_DoesNotThrow()
        {
            string key = "__pprt_dialog_reentrant_test_" + Guid.NewGuid().ToString("N");
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;

            GameObject canvas = GameObject.Find(CanvasName);
            Assume.That(canvas, Is.Not.Null);

            PlayerPrefsRuntimeEntryDialog dialog = new PlayerPrefsRuntimeEntryDialog();
            Action<string> closeHandler = _ => dialog.Close();
            try
            {
                dialog.Show(canvas.transform, new PlayerPrefsRuntimeEntry(key, 1), null);
                yield return null;

                GameObject editButton = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.EditButtonName);
                GameObject saveButton = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.SaveButtonName);
                GameObject valueInput = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ValueComponentName);
                Assert.That(editButton, Is.Not.Null);
                Assert.That(saveButton, Is.Not.Null);
                Assert.That(valueInput, Is.Not.Null);

                editButton.GetComponent<Button>().onClick.Invoke();
                valueInput.GetComponent<InputField>().text = "11";

                PlayerPrefsRuntime.OnEntryChanged += closeHandler;
                Assert.DoesNotThrow(() => saveButton.GetComponent<Button>().onClick.Invoke());
                Assert.That(PlayerPrefs.GetInt(key), Is.EqualTo(11));
            }
            finally
            {
                PlayerPrefsRuntime.OnEntryChanged -= closeHandler;
                dialog.Close();
                PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator EntryDialog_LargeValueNeverAssignedToHiddenInput()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            GameObject canvas = GameObject.Find(CanvasName);
            PlayerPrefsRuntimeEntryDialog dialog = new PlayerPrefsRuntimeEntryDialog();
            dialog.Show(canvas.transform, new PlayerPrefsRuntimeEntry("data", new string('x', 100000)), null);
            yield return null;
            GameObject field = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ValueComponentName);
            Assert.That(field.GetComponent<InputField>().text, Is.Empty);
            dialog.Close();
        }

        [UnityTest]
        public IEnumerator Row_PreservesMarkupAsLiteralText()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(new[] { new PlayerPrefsRuntimeEntry("<b>score</b>", "<i>value</i>") });
            yield return null;
            PlayerPrefsRuntimeRowView row = GameObject.Find(CanvasName).GetComponentInChildren<PlayerPrefsRuntimeRowView>();
            Assert.That(row.NameText.supportRichText, Is.False);
            Assert.That(row.ValueText.supportRichText, Is.False);
            Assert.That(row.ValueText.text, Is.EqualTo("<i>value</i>"));
        }

        [UnityTest]
        public IEnumerator Viewer_ReusedRowReflectsNewValueType()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(new[] { new PlayerPrefsRuntimeEntry("key", 1) });
            yield return null;

            GameObject canvas = GameObject.Find(CanvasName);
            PlayerPrefsRuntimeRowView row = canvas.GetComponentInChildren<PlayerPrefsRuntimeRowView>();
            Color firstColor = row.BadgeLabel.color;
            Assert.That(row.BadgeLabel.text, Is.EqualTo("Int"));
            m_viewer.ShowEntries(new[] { new PlayerPrefsRuntimeEntry("key", "one") });
            Assert.That(canvas.GetComponentInChildren<PlayerPrefsRuntimeRowView>(), Is.SameAs(row));
            Assert.That(row.BadgeLabel.text, Is.EqualTo("String"));
            Assert.That(row.BadgeLabel.color, Is.Not.EqualTo(firstColor));
            Assert.That(row.ValueText.text, Is.EqualTo("one"));
        }

        [UnityTest]
        public IEnumerator Viewer_NarrowToolbarKeepsActionsSeparateAndReclaimsSearchSpace()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;

            GameObject canvas = GameObject.Find(CanvasName);
            RectTransform panel = (RectTransform)FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.PanelName).transform;
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 900f);
            FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ToolsToggleButtonName).GetComponent<Button>().onClick.Invoke();
            Canvas.ForceUpdateCanvases();

            RectTransform actions = (RectTransform)FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ActionBarName).transform;
            RectTransform filters = (RectTransform)FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.FilterBarName).transform;
            Assert.That(actions.anchoredPosition.y, Is.EqualTo(filters.anchoredPosition.y));
            Text deleteLabel = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.DeleteAllButtonName).GetComponentInChildren<Text>();
            Assert.That(deleteLabel.preferredWidth, Is.LessThanOrEqualTo(deleteLabel.rectTransform.rect.width),
                "Delete All should fit on one line.");
            Assert.That(actions.TransformPoint(actions.rect.max).x, Is.LessThan(filters.TransformPoint(filters.rect.min).x));
            foreach (Button button in panel.GetComponentsInChildren<Button>())
            {
                Assert.That(((RectTransform)button.transform).rect.width, Is.GreaterThan(0f), button.name);
            }

            InputField search = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.SearchFieldName).GetComponent<InputField>();
            RectTransform field = (RectTransform)search.transform;
            Button clear = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ClearButtonName).GetComponent<Button>();
            float fullWidth = field.rect.width;
            Assert.That(clear.gameObject.activeSelf, Is.False);
            search.text = "score";
            Assert.That(clear.gameObject.activeSelf, Is.True);
            Assert.That(field.rect.width, Is.InRange(1f, fullWidth - 1f));
            clear.onClick.Invoke();
            Assert.That(search.text, Is.Empty);
            Assert.That(clear.gameObject.activeSelf, Is.False);
            Assert.That(field.rect.width, Is.EqualTo(fullWidth).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator Filter_ClearRestoresRowsAndGlobalDelete()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries(), "alice");
            yield return null;
            GameObject canvas = GameObject.Find(CanvasName);
            Button delete = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.DeleteAllButtonName).GetComponent<Button>();
            Assert.That(delete.interactable, Is.False);
            Assert.That(canvas.GetComponentsInChildren<PlayerPrefsRuntimeRowView>().Length, Is.EqualTo(1));
            FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ClearButtonName).GetComponent<Button>().onClick.Invoke();
            Assert.That(canvas.GetComponentsInChildren<PlayerPrefsRuntimeRowView>().Length, Is.EqualTo(3));
            Assert.That(delete.interactable, Is.True);
            FindDescendant(canvas, "Int32").GetComponent<Button>().onClick.Invoke();
            Assert.That(delete.interactable, Is.False);
        }

        [UnityTest]
        public IEnumerator ReadOnly_HidesMutationsButRetainsCopyAndExport()
        {
            bool previous = PlayerPrefsRuntime.IsReadOnly;
            try
            {
                PlayerPrefsRuntime.SetReadOnly(true);
                m_viewer = new PlayerPrefsRuntimeViewer();
                m_viewer.ShowEntries(SampleEntries());
                yield return null;
                GameObject canvas = GameObject.Find(CanvasName);
                FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ToolsToggleButtonName).GetComponent<Button>().onClick.Invoke();
                Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.AddButtonName).activeSelf, Is.False);
                Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ImportButtonName).activeSelf, Is.False);
                Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.DeleteAllButtonName).activeSelf, Is.False);
                Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ExportButtonName).activeSelf, Is.True);
                canvas.GetComponentInChildren<PlayerPrefsRuntimeRowView>().Button.onClick.Invoke();
                Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.EditButtonName).activeSelf, Is.False);
                Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.RemoveButtonName).activeSelf, Is.False);
                Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.CopyValueButtonName).activeSelf, Is.True);
            }
            finally
            {
                PlayerPrefsRuntime.SetReadOnly(previous);
            }
        }

        [UnityTest]
        public IEnumerator Import_CancellingPreviewLeavesKeyUntouched()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;
            string key = "__pprt_preview_" + Guid.NewGuid().ToString("N");
            GameObject canvas = GameObject.Find(CanvasName);
            PlayerPrefsRuntimeImportDialog dialog = new PlayerPrefsRuntimeImportDialog();
            dialog.Show(canvas.transform, null, null);
            GameObject overlay = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ImportOverlayName);
            overlay.GetComponentInChildren<InputField>().text = "{\"" + key + "\":42}";
            FindDescendant(overlay, PlayerPrefsRuntimeViewConstants.ImportButtonName).GetComponent<Button>().onClick.Invoke();
            FindDescendant(overlay, PlayerPrefsRuntimeViewConstants.CancelButtonName).GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.That(PlayerPrefs.HasKey(key), Is.False);
            dialog.Close();
        }

        [UnityTest]
        public IEnumerator PublicViewer_DoesNotDumpValuesAndRespondsToModeChanges()
        {
            bool previous = PlayerPrefsRuntime.IsReadOnly;
            bool loggedValue = false;
            Application.LogCallback observer = (line, trace, kind) =>
            {
                if (line.StartsWith("[PlayerPrefsRuntime] Key:", StringComparison.Ordinal))
                {
                    loggedValue = true;
                }
            };
            Application.logMessageReceived += observer;
            try
            {
                PlayerPrefsRuntime.SetReadOnly(false);
                PlayerPrefsRuntime.ShowAllPlayerPrefs("player.");
                yield return null;
                GameObject canvas = GameObject.Find(CanvasName);
                Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.SearchFieldName)
                    .GetComponent<InputField>().text, Is.EqualTo("player."));
                FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ToolsToggleButtonName).GetComponent<Button>().onClick.Invoke();
                FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.AddButtonName).GetComponent<Button>().onClick.Invoke();
                PlayerPrefsRuntime.SetReadOnly(true);
                yield return null;
                Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.AddEntryOverlayName), Is.Null);
                Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.AddButtonName).activeSelf, Is.False);
                Assert.That(loggedValue, Is.False);
                FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.CloseButtonName).GetComponent<Button>().onClick.Invoke();
            }
            finally
            {
                Application.logMessageReceived -= observer;
                PlayerPrefsRuntime.SetReadOnly(previous);
            }
        }

        [UnityTest]
        public IEnumerator BeginSession_ResetsFiltersAfterExternalCanvasDestruction()
        {
            PlayerPrefsRuntime.ShowAllPlayerPrefs();
            yield return null;
            GameObject canvas = GameObject.Find(CanvasName);
            FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ToolsToggleButtonName).GetComponent<Button>().onClick.Invoke();
            FindDescendant(canvas, "Int32").GetComponent<Button>().onClick.Invoke();
            UnityEngine.Object.Destroy(canvas);
            yield return null;
            PlayerPrefsRuntime.BeginSession();
            PlayerPrefsRuntime.ShowAllPlayerPrefs();
            yield return null;
            canvas = GameObject.Find(CanvasName);
            Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.AddButtonName).activeInHierarchy, Is.False);
            FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.CloseButtonName).GetComponent<Button>().onClick.Invoke();
        }

        [UnityTest]
        public IEnumerator EntryDialog_LongKeyPreviewPreservesSurrogatePairs()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;
            GameObject canvas = GameObject.Find(CanvasName);
            PlayerPrefsRuntimeEntryDialog dialog = new PlayerPrefsRuntimeEntryDialog();
            string key = new string('a', 179) + "\U0001F600";
            dialog.Show(canvas.transform, new PlayerPrefsRuntimeEntry(key, 1), null);
            GameObject overlay = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.OverlayName);
            string shown = FindDescendant(overlay, PlayerPrefsRuntimeViewConstants.KeyName).GetComponent<Text>().text;
            Assert.That(shown, Does.StartWith(new string('a', 179)));
            Assert.That(char.IsSurrogate(shown[179]), Is.False);
            dialog.Close();
        }

        [UnityTest]
        public IEnumerator AddEntry_ClosedByChangeHandlerDoesNotUpdateStaleView()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;
            string key = "__pprt_add_" + Guid.NewGuid().ToString("N");
            GameObject canvas = GameObject.Find(CanvasName);
            PlayerPrefsRuntimeAddEntryDialog dialog = new PlayerPrefsRuntimeAddEntryDialog();
            bool stale = false;
            Action<string> close = changed => { if (changed == key) dialog.Close(); };
            PlayerPrefsRuntime.OnEntryChanged += close;
            try
            {
                dialog.Show(canvas.transform, null, null, entry => stale = true);
                GameObject root = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.AddEntryOverlayName);
                FindDescendant(root, PlayerPrefsRuntimeViewConstants.KeyInputFieldName).GetComponent<InputField>().text = key;
                FindDescendant(root, PlayerPrefsRuntimeViewConstants.ValueComponentName).GetComponent<InputField>().text = "ok";
                FindDescendant(root, PlayerPrefsRuntimeViewConstants.SaveButtonName).GetComponent<Button>().onClick.Invoke();
                Assert.That(PlayerPrefs.GetString(key), Is.EqualTo("ok"));
                Assert.That(stale, Is.False);
            }
            finally
            {
                PlayerPrefsRuntime.OnEntryChanged -= close;
                PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
                dialog.Close();
            }
        }

        [UnityTest]
        public IEnumerator Import_ConfirmationAppliesOnceAndIgnoresReplacementDialog()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;
            GameObject canvas = GameObject.Find(CanvasName);
            string key = "__pprt_reopen_" + Guid.NewGuid().ToString("N");
            string backup = null;
            int completions = 0;
            PlayerPrefsRuntimeImportDialog dialog = new PlayerPrefsRuntimeImportDialog(json =>
            {
                PlayerPrefsRuntimeImportResult result = PlayerPrefsRuntimeWriter.ImportFromJson(json);
                backup = result.BackupPath;
                return result;
            });
            Action<string> reopen = changed =>
            {
                if (changed != key) return;
                PlayerPrefs.SetInt(key, 99);
                dialog.Show(canvas.transform, null, result => completions++);
            };
            PlayerPrefsRuntime.OnEntryChanged += reopen;
            try
            {
                dialog.Show(canvas.transform, null, result => completions++);
                GameObject root = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.ImportOverlayName);
                root.GetComponentInChildren<InputField>().text = "{\"" + key + "\":42}";
                FindDescendant(root, PlayerPrefsRuntimeViewConstants.ImportButtonName).GetComponent<Button>().onClick.Invoke();
                Assert.That(PlayerPrefs.HasKey(key), Is.False);
                Button confirm = FindDescendant(root, PlayerPrefsRuntimeViewConstants.ConfirmButtonName).GetComponent<Button>();
                confirm.onClick.Invoke();
                confirm.onClick.Invoke();
                Assert.That(PlayerPrefs.GetInt(key), Is.EqualTo(99));
                Assert.That(completions, Is.Zero);
            }
            finally
            {
                PlayerPrefsRuntime.OnEntryChanged -= reopen;
                dialog.Close();
                PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
                if (!string.IsNullOrEmpty(backup)) System.IO.File.Delete(backup);
            }
        }

        [UnityTest]
        public IEnumerator RemoveEntry_ReentrantChangeLeavesReplacementDialogOpen()
        {
            m_viewer = new PlayerPrefsRuntimeViewer();
            m_viewer.ShowEntries(SampleEntries());
            yield return null;
            GameObject canvas = GameObject.Find(CanvasName);
            string key = "__pprt_remove_" + Guid.NewGuid().ToString("N");
            PlayerPrefsRuntimeEntryDialog dialog = new PlayerPrefsRuntimeEntryDialog();
            bool stale = false;
            Action<string> reopen = changed =>
            {
                if (changed == key) dialog.Show(canvas.transform, new PlayerPrefsRuntimeEntry("replacement", 1), null);
            };
            PlayerPrefsRuntime.OnEntryChanged += reopen;
            try
            {
                PlayerPrefs.SetInt(key, 42);
                dialog.Show(canvas.transform, new PlayerPrefsRuntimeEntry(key, 42), null, entry => stale = true);
                GameObject root = FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.OverlayName);
                FindDescendant(root, PlayerPrefsRuntimeViewConstants.RemoveButtonName).GetComponent<Button>().onClick.Invoke();
                FindDescendant(root, PlayerPrefsRuntimeViewConstants.ConfirmButtonName).GetComponent<Button>().onClick.Invoke();
                yield return null;
                Assert.That(PlayerPrefs.HasKey(key), Is.False);
                Assert.That(stale, Is.False);
                Assert.That(FindDescendant(canvas, PlayerPrefsRuntimeViewConstants.OverlayName), Is.Not.Null);
            }
            finally
            {
                PlayerPrefsRuntime.OnEntryChanged -= reopen;
                dialog.Close();
                PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }
    }
}
#endif
