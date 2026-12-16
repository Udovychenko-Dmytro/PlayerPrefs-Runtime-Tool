// ====================================================
// PlayerPrefsRuntime Tool - Unity Plugin
// Author: Dmytro Udovychenko
// Contact: https://www.linkedin.com/in/dmytro-udovychenko/
// License: MIT
// © 2025 Dmytro Udovychenko. All rights reserved.
// ====================================================

#if PLAYER_PREFS_RUNTIME_TOOL
using UnityEngine;

namespace DmytroUdovychenko.PlayerPrefsRuntimeTool
{
    /// <summary>
    /// Centralized constants for the PlayerPrefsRuntime UI.
    /// Provides consistent values for colors,
    /// sizes, and other UI parameters across all UI components.
    /// </summary>
    internal static class PlayerPrefsRuntimeViewConstants
    {
        // Dark surfaces, with a stronger accent reserved for the active selection.
        public static readonly Color PanelColor = new Color32(24, 29, 38, 255);
        public static readonly Color HeaderColor = new Color32(31, 38, 50, 255);
        public static readonly Color AccentColor = new Color32(134, 202, 252, 255);
        public static readonly Color RowColorEven = new Color32(36, 43, 55, 255);
        public static readonly Color RowColorOdd = new Color32(30, 36, 47, 255);
        public static readonly Color ValueTextColor = new Color32(218, 226, 238, 255);
        public static readonly Color SecondaryTextColor = new Color32(177, 191, 210, 255);
        public static readonly Color SelectedTextColor = new Color32(14, 33, 50, 255);

        // Keep type labels consistent in the viewer, details and both Editor skins.
        public static Color TypeColor(string type, bool lightBackground = false)
        {
            switch (type)
            {
                case "Int32": return lightBackground ? new Color32(23, 68, 127, 255) : new Color32(145, 198, 255, 255);
                case "Single": return lightBackground ? new Color32(15, 88, 69, 255) : new Color32(125, 224, 192, 255);
                case "String": return lightBackground ? new Color32(94, 55, 136, 255) : new Color32(205, 175, 255, 255);
                default: return lightBackground ? Color.black : ValueTextColor;
            }
        }

        public static readonly Color ControlNormalColor = new Color32(52, 63, 80, 255);
        public static readonly Color ControlHighlightedColor = new Color32(68, 85, 106, 255);
        public static readonly Color ControlPressedColor = new Color32(38, 49, 64, 255);
        public static readonly Color ControlDisabledColor = new Color32(48, 54, 65, 255);
        public static readonly Color PrimaryColor = new Color32(34, 101, 165, 255);
        public static readonly Color PrimaryHighlightedColor = new Color32(40, 114, 182, 255);
        public static readonly Color PrimaryPressedColor = new Color32(23, 79, 136, 255);
        public static readonly Color DangerColor = new Color32(130, 52, 64, 255);
        public static readonly Color DangerHighlightedColor = new Color32(164, 60, 73, 255);
        public static readonly Color DangerPressedColor = new Color32(104, 40, 49, 255);
        public static readonly Color ErrorColor = new Color32(255, 152, 152, 255);
        public static readonly Color SearchFieldColor = new Color32(16, 21, 29, 255);

        // Effect colors
        public static readonly Color OutlineEffectColor = new Color(0f, 0f, 0f, 0.24f);
        public static readonly Color SeparatorColor = new Color32(65, 78, 97, 255);
        public static readonly Color BackdropColor = new Color(0f, 0f, 0f, 0.6f);
        public static readonly Color ViewportBackgroundColor = new Color(0, 0, 0, 0.2f);
        public static readonly Color TextShadowColor = new Color(0, 0, 0, 0.28f);

        // Common UI element names
        public const string ViewerCanvasName = "PlayerPrefsRuntimeCanvas";
        public const string PanelName = "ViewerPanel";
        public const string BackdropName = "Backdrop";
        public const string SortModeButtonName = "SortModeButton";
        public const string ToolName = "PlayerPrefs Runtime Tool";
        public const float  SortModeButtonWidth = 190f;
        public const int    SortModeButtonLabelFontSize = 26;

        // UI element names
        public const string HeaderName = "Header";
        public const string SubtitleName = "Subtitle";
        public const string TitleName = "Title";
        public const string LabelName = "Label";
        public const string SearchHint = "Search keys, types or values";
        public const string SearchFieldName = "SearchField";
        public const string ScrollViewName = "ScrollView";
        public const string ViewportName = "Viewport";
        public const string ContentName = "Content";
        public const string TopBarName = "TopBar";
        public const string SeparatorName = "Separator";
        public const string TextAreaName = "TextArea";
        public const string PlaceholderName = "Placeholder";
        public const string TextComponentName = "Text";
        public const string ClearSearchLabel = "Clear";
        public const string ClearButtonName = "ClearButton";
        public const string CloseButtonName = "CloseButton";
        public const string EventSystemName = "EventSystem";
        public const string LegacyFontName = "LegacyRuntime.ttf";
        public const string ArialFontName = "Arial.ttf";
        public const string DefaultFontName = "Arial";
        public const string CloseButtonText = "×";
        public const string RowName = "Row";
        public const string TypeBadgeName = "TypeBadge";
        public const string EmptyValueLabel = "(empty)";
        public const string UnknownTypeLabel = "Unknown";
        public const string NameName = "Name";
        public const string ValueName = "Value";
        public const string ValueComponentName = "ValueInputField";
        public const string OverlayName = "EntryDetailsOverlay";
        public const string DialogName = "EntryDetailsDialog";
        public const string KeyName = "Key";
        public const string ValueLabelName = "ValueLabel";
        public const string ValueScrollName = "ValueScroll";
        public const string ValueTextName = "ValueText";
        public const string ErrorTextName = "ErrorText";
        public const string ActionsName = "Actions";
        public const string EditButtonName = "EditButton";
        public const string SaveButtonName = "SaveButton";
        public const string CopyButtonName = "CopyButton";
        public const string RemoveButtonName = "RemoveButton";
        public const string UnnamedLabel = "(Unnamed)";
        public const string DialogTitleText = "Entry details";
        public const string ValueLabelText = "Value:";
        public const string EditLabel = "Edit";
        public const string SaveLabel = "Save";
        public const string CopyLabel = "Copy";
        public const string RemoveLabel = "Remove";

        // UI Constants for PlayerPrefsRuntimeViewer
        public const float ScrollSensitivity = 45f;
        public const float ScrollDecelerationRate = 0.13f;
        public const float CanvasMatchWidthOrHeight = 0.5f;
        public const float SearchDebounceTime = 0.18f;

        public const float PanelAnchorMinX = 0f;
        public const float PanelAnchorMinY = 0f;
        public const float PanelAnchorMaxX = 1f;
        public const float PanelAnchorMaxY = 1f;

        // Row constants for PlayerPrefsRuntimeRow
        public const float RowSpacing = 20f;
        public const int   RowPaddingHorizontal = 22;
        public const int   RowPaddingVertical = 12;

        public const int   NameFontSize = 28;
        public const float NameFlexibleWidth = 3f;
        public const float NameMinWidth = 150f;

        public const int   ValueFontSize = 28;
        public const float ValueFlexibleWidth = 3f;
        public const float ValueMinWidth = 150f;

        public const float BadgeTint = 0.14f;
        public const float BadgeMinWidth = 108f;
        public const float BadgePreferredHeight = 42f;
        public const float BadgeMinHeight = 42f;
        public const int   BadgeFontSize = 23;

        // Font sizes for PlayerPrefsRuntimeViewer
        public const int ViewerTitleFontSize = 32;
        public const int ViewerSubtitleFontSize = 26;
        public const int ViewerCloseButtonFontSize = 40;
        public const int SearchInputFontSize = 28;
        public const int SearchPlaceholderFontSize = 26;
        public const int ClearButtonFontSize = 24;

        // Font sizes for PlayerPrefsRuntimeEntryDialog
        public const int DialogTitleFontSize = 32;
        public const int DialogTitleResizeMinSize = 12;
        public const int DialogTitleResizeMaxSize = 40;
        public const int DialogKeyFontSize = 32;
        public const int DialogTypeFontSize = 28;
        public const int DialogValueLabelFontSize = 26;
        public const int DialogValueFontSize = 30;
        public const int DialogButtonFontSize = 28;
        public const int DialogCloseButtonFontSize = 38;

        // Text length limits for PlayerPrefs entries
        public const int MaxNameTextLength = 100;
        public const int MaxValueTextLength = 42;
        public const string TextOverflowSuffix = "...";

        // Title and search stay put when the optional tools row opens.
        public const float HeaderTopPadding = 12f;
        public const float HeaderTextHeight = 42f;
        public const float HeaderRowSpacing = 12f;
        public const float HeaderTopOffset = HeaderTopPadding + HeaderTextHeight + HeaderRowSpacing;
        public const float ToolbarRowHeight = 68f;
        public const float ActionBarHeight = 62f;
        public const float ActionBarSpacing = 12f;
        public const float ActionBarTopOffset = HeaderTopOffset + ToolbarRowHeight + HeaderRowSpacing;
        public const float DeleteExtraWidth = 44f;
        public const float ActionBarSplit = 0.56f;
        public const float ActionGroupInset = 16f;
        public const float HeaderHeightCollapsed = HeaderTopOffset + ToolbarRowHeight + 16f;
        public const float HeaderHeightExpanded = HeaderHeightCollapsed + HeaderRowSpacing + ActionBarHeight;
        public const float ScrollAreaTopGap = 12f;

        // Insets shared by the header bars (top bar, action bar, filter bar)
        public const float HeaderBarLeftInset = 24f;
        public const float HeaderBarRightInset = 24f;

        // Title/subtitle split the header text row; "outer" is the panel edge, "inner" the center.
        // The two bands must not overlap, otherwise long text from one draws over the other.
        public const float HeaderSubtitleAnchorMinX = 0.5f;
        public const float HeaderTitleAnchorMaxX = 0.5f;
        public const float HeaderTextOuterInset = HeaderBarLeftInset;
        public const float HeaderTextInnerInset = 20f;

        // Header title/subtitle shrink instead of wrapping out of their band on narrow screens
        public const int HeaderTextResizeMinSize = 14;

        public const float SeparatorHeight = 2f;
        public const float FilterBarLabelWidth = 60f;

        // Scroll area insets inside the panel
        public const float ScrollAreaSideInset = HeaderBarLeftInset;
        public const float ScrollAreaBottomInset = 20f;

        // Canvas scaler reference resolution
        public const float CanvasReferenceWidth = 1920f;
        public const float CanvasReferenceHeight = 1080f;

        // Shared control styling
        public const float PanelOutlineDistance = 4f;
        public const float ControlOutlineDistance = 1f;
        public const float ControlFadeDuration = 0.1f;
        public const float TextShadowDistance = 1.8f;

        // Search field layout
        public const float SearchTextAreaPaddingX = 18f;
        public const float SearchTextAreaPaddingY = 4f;
        public const float SearchSideGap = 12f;
        public const float ClearButtonWidth = 90f;

        public const string FilterBarName = "FilterBar";
        public const string FilterBarLabelText = "Type";
        public const int   FilterChipFontSize = 24;
        public const string ActionBarName = "ActionBar";
        public const string AddButtonName = "AddButton";
        public const string DeleteAllButtonName = "DeleteAllButton";
        public const string ExportButtonName = "ExportButton";
        public const string ImportButtonName = "ImportButton";
        public const string AddButtonLabel = "+ Add";
        public const string DeleteAllButtonLabel = "Delete All";
        public const string ExportButtonLabel = "Export";
        public const string ImportButtonLabel = "Import";
        public const int   ActionBarButtonFontSize = 26;

        // Tools toggle (shows/hides the action and filter bars); collapsed by default.
        public const string ToolsToggleButtonName = "ToolsToggleButton";
        public const string ToolsToggleButtonLabel = "Tools";
        public const float  ToolsToggleButtonWidth = 128f;
        public const float  ToolsToggleButtonSpacing = SearchSideGap;
        public const int    ToolsToggleButtonFontSize = 26;
        public const float  CloseButtonWidth = ToolbarRowHeight;

        // Confirm dialog
        public const string ConfirmOverlayName = "ConfirmOverlay";
        public const string ConfirmDialogName = "ConfirmDialog";
        public const string ConfirmButtonName = "ConfirmButton";
        public const string CancelButtonName = "CancelButton";
        public const string CancelLabel = "Cancel";
        public const string DeleteLabel = "Delete";
        public const float ConfirmPanelHeight = 342f;
        public const int   ConfirmTitleFontSize = 32;
        public const int   ConfirmMessageFontSize = 26;
        public const string DeleteAllConfirmTitle = "Delete ALL PlayerPrefs?";
        public const string DeleteAllConfirmMessage = "This removes every PlayerPrefs entry, including engine-managed keys. If entries exist, the operation is cancelled unless a verified complete JSON backup is saved to persistentDataPath first. This cannot be undone.";
        public const string RemoveConfirmTitleFormat = "Remove '{0}'?";
        public const string RemoveConfirmMessage = "This entry will be deleted permanently.";

        // Add entry dialog
        public const string AddEntryOverlayName = "AddEntryOverlay";
        public const string AddEntryDialogName = "AddEntryDialog";
        public const string AddEntryTitleText = "Add PlayerPrefs Entry";
        public const string KeyInputFieldName = "KeyInputField";
        public const string KeyLabelText = "Key:";
        public const string TypeLabelText = "Type:";
        public const string TypeSelectorName = "TypeSelector";
        public const string TypeIntLabel = "Int";
        public const string TypeFloatLabel = "Float";
        public const string TypeStringLabel = "String";
        public const string OverwriteLabel = "Overwrite";
        public const string KeyExistsWarningFormat = "Key '{0}' already exists. Press Overwrite to replace it (its type may change).";
        public const string KeyPlaceholderText = "Enter key...";
        public const string ValuePlaceholderText = "Enter value...";
        public const float AddDialogInputHeight = 70f;

        // Entry dialog additions
        public const string CopyValueButtonName = "CopyValueButton";
        public const string CopyValueLabel = "Copy Value";
        public const string CopyAllLabel = "Copy All";
        public const int   JsonPrettyPrintMaxLength = 16000;

        // Legacy UnityEngine.UI.Text has a ~65k vertex limit (~16k glyphs at 4 verts each):
        // a very long string fails to build its mesh and renders as nothing. Cap what the
        // entry dialog displays and lets you edit inline; the full value stays available
        // through Copy Value, Export and the public API.
        public const int    DialogValueDisplayMaxLength = 8000;
        public const string DialogValueTruncatedNoteFormat = "\n\n[ Preview limited to {0} characters. Original length {1}. Use Copy Value for the full text. ]";
        public const string EditValueTooLargeFormat = "Value is too large to edit inline ({0} characters). Edit it via Import or the PlayerPrefsRuntime API; the full value is available through Copy Value.";

        // Size indicator
        public const string SubtitleSizeSeparator = " · ~";
        public const string EntrySizeFormat = "{0} · ~{1}";

        // Export / import
        public const string ImportOverlayName = "ImportOverlay";
        public const string ImportDialogName = "ImportDialog";
        public const string ImportDialogTitleText = "Import PlayerPrefs JSON";
        public const string ImportHintText = "Paste exported JSON. Import replaces matching keys.";
        public const string PasteLabel = "Paste";
        public const string ImportLabel = "Import";
        public const string ImportResultFormat = "Imported {0}. Issues: {1}.";
        public const string ImportMoreErrorsFormat = "...and {0} more.";
        public const float ImportTextAreaMinHeight = 300f;
        public const int   ImportMaxDisplayedErrors = 3;
        public const string ExportFileNameFormat = "playerprefs_export_{0}.json";
        public const string ExportTimestampFormat = "yyyyMMdd_HHmmss_fff";
        public const string ExportStatusFormat = "Exported {0} entries to clipboard and {1}";
        public const string ExportClipboardOnlyStatusFormat = "Exported {0} entries to clipboard (file write failed)";
        public const float StatusMessageDuration = 3f;

        // List virtualization
        public const float RowFixedHeight = 68f;
        public const float RowVirtualSpacing = 2f;
        public const float ListPadding = 0f;
        public const int   VirtualizationBufferRows = 4;

        // Gesture trigger
        public const string GestureTriggerObjectName = "PlayerPrefsRuntimeGestureTrigger";
        public const int   GestureTouchCount = 3;
        public const float GestureHoldDuration = 2f;
    }
}
#endif
