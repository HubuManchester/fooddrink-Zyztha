using FoodDrinkApp.Models;
using FoodDrinkApp.Services;

namespace FoodDrinkApp;

[QueryProperty(nameof(ItemId), "id")]
public partial class FoodDetailPage : ContentPage
{
    private FoodItem? currentItem;

    public FoodDetailPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        AccessibilityService.ApplyFontScale(this);
        MessagingCenter.Subscribe<Page>(this, AccessibilityService.FontScaleChangedMessage, _ =>
        {
            AccessibilityService.ApplyFontScale(this);
        });
    }

    protected override void OnDisappearing()
    {
        SpeechService.Stop();
        MessagingCenter.Unsubscribe<Page>(this, AccessibilityService.FontScaleChangedMessage);
        base.OnDisappearing();
    }

    public string ItemId
    {
        set => _ = LoadItemAsync(value);
    }

    private async Task LoadItemAsync(string id)
    {
        currentItem = await FoodCatalogService.GetByIdAsync(id);
        BindingContext = currentItem;
        RenderItem();
    }

    private void RenderItem()
    {
        if (currentItem is null)
        {
            NameLabel.Text = "Record not found";
            DescriptionLabel.Text = "The selected food or drink could not be loaded.";
            return;
        }

        NameLabel.Text = currentItem.Name;
        CategoryLabel.Text = currentItem.Category;
        CaloriesLabel.Text = currentItem.CaloriesLabel;
        MacroLabel.Text = $"{currentItem.Protein}g";
        CarbsLabel.Text = $"{currentItem.Carbs}g";
        FatLabel.Text = $"{currentItem.Fat}g";
        DescriptionLabel.Text = currentItem.Description;
        AllergyLabel.Text = currentItem.AllergyNote;
        SemanticProperties.SetDescription(NameLabel, currentItem.AccessibleSummary);
        DetailStatusLabel.Text = "Ready";
    }

    private async void OnSpeakClicked(object? sender, EventArgs e)
    {
        if (currentItem is null)
        {
            DetailStatusLabel.Text = "No record to read.";
            return;
        }

        try
        {
            DetailStatusLabel.Text = "Reading summary aloud...";
            var success = await SpeechService.SpeakAsync(currentItem.AccessibleSummary);
            DetailStatusLabel.Text = success ? "Reading complete." : "Speech could not be played.";
        }
        catch (Exception ex)
        {
            DetailStatusLabel.Text = "Speech error.";
        }
    }

    private void OnStopSpeechClicked(object? sender, EventArgs e)
    {
        SpeechService.Stop();
        DetailStatusLabel.Text = "Reading stopped.";
        SemanticScreenReader.Announce("Reading stopped.");
    }

    private async void OnVibrateClicked(object? sender, EventArgs e)
    {
        try
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(500));
            HapticFeedback.Default.Perform(HapticFeedbackType.LongPress);
            DetailStatusLabel.Text = "Vibration feedback triggered.";
        }
        catch (Exception ex)
        {
            DetailStatusLabel.Text = "Vibration not available.";
        }
    }
}
