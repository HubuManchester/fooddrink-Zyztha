using System.Runtime.CompilerServices;

namespace FoodDrinkApp.Services;

public static class AccessibilityService
{
    public const string FontScaleChangedMessage = "FontScaleChanged";

    private const double LargeTextScale = 1.22;
    private static readonly ConditionalWeakTable<BindableObject, FontSizeStore> OriginalFontSizes = new();

    public static bool LargeTextEnabled { get; set; }

    /// <summary>
    /// Apply the current font scale to an element tree and all its visual children.
    /// Call this in OnAppearing of every page, and subscribe to FontScaleChangedMessage
    /// to apply changes immediately when the user toggles the setting.
    /// </summary>
    public static void ApplyFontScale(Element root)
    {
        ApplyToElement(root);

        if (root is not IVisualTreeElement visualTreeElement)
        {
            return;
        }

        foreach (var child in visualTreeElement.GetVisualChildren().OfType<Element>())
        {
            ApplyFontScale(child);
        }
    }

    /// <summary>
    /// Broadcast the font scale change to all subscribed pages and apply immediately.
    /// Call this from SettingsPage when the toggle changes.
    /// </summary>
    public static void NotifyAndApply(Page currentPage)
    {
        // Apply to the current page first
        ApplyFontScale(currentPage);
        // Broadcast so other open pages can refresh
        MessagingCenter.Send<Page>(currentPage, FontScaleChangedMessage);
    }

    private static void ApplyToElement(Element element)
    {
        var scale = LargeTextEnabled ? LargeTextScale : 1.0;

        switch (element)
        {
            case Label label:
                label.FontSize = GetOriginalFontSize(label, label.FontSize) * scale;
                break;
            case Button button:
                button.FontSize = GetOriginalFontSize(button, button.FontSize) * scale;
                break;
            case Entry entry:
                entry.FontSize = GetOriginalFontSize(entry, entry.FontSize) * scale;
                break;
            case Editor editor:
                editor.FontSize = GetOriginalFontSize(editor, editor.FontSize) * scale;
                break;
            case Picker picker:
                picker.FontSize = GetOriginalFontSize(picker, picker.FontSize) * scale;
                break;
            case SearchBar searchBar:
                searchBar.FontSize = GetOriginalFontSize(searchBar, searchBar.FontSize) * scale;
                break;
        }
    }

    private static double GetOriginalFontSize(BindableObject control, double currentSize)
    {
        var store = OriginalFontSizes.GetOrCreateValue(control);

        if (!store.HasValue)
        {
            // Store the original (design-time) size the first time
            store.Value = currentSize > 0 ? currentSize : 14;
            store.HasValue = true;
        }

        return store.Value;
    }

    private sealed class FontSizeStore
    {
        public bool HasValue { get; set; }
        public double Value { get; set; }
    }
}
