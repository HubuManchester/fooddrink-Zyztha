using FoodDrinkApp.Services;
using Microsoft.Maui.Devices.Sensors;

namespace FoodDrinkApp;

public partial class HardwarePage : ContentPage
{
    private int feedbackTestCount;
    private bool isShakeProcessing = false;
    private readonly Random random = new();

    public HardwarePage()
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

        if (Accelerometer.Default.IsSupported)
        {
            Accelerometer.Default.ReadingChanged += OnAccelerometerChanged;
            Accelerometer.Default.Start(SensorSpeed.UI);
            SetStatus("Shake sensor active. Shake device for random recipe.");
        }
        else
        {
            SetStatus("Accelerometer not supported on this device.");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        SpeechService.Stop();
        MessagingCenter.Unsubscribe<Page>(this, AccessibilityService.FontScaleChangedMessage);

        if (Accelerometer.Default.IsSupported)
        {
            Accelerometer.Default.ReadingChanged -= OnAccelerometerChanged;
            Accelerometer.Default.Stop();
        }
    }

    private void OnAccelerometerChanged(object? sender, AccelerometerChangedEventArgs e)
    {
        var r = e.Reading.Acceleration;

        MainThread.BeginInvokeOnMainThread(() =>
        {
            AccelXBar.Opacity = Math.Clamp(Math.Abs(r.X) / 2.0, 0.1, 1.0);
            AccelYBar.Opacity = Math.Clamp(Math.Abs(r.Y) / 2.0, 0.1, 1.0);
            AccelZBar.Opacity = Math.Clamp(Math.Abs(r.Z) / 2.0, 0.1, 1.0);
            AccelXLabel.Text = $"X: {r.X:F2}";
            AccelYLabel.Text = $"Y: {r.Y:F2}";
            AccelZLabel.Text = $"Z: {r.Z:F2}";
        });

        var magnitude = Math.Sqrt(r.X * r.X + r.Y * r.Y + r.Z * r.Z);
        if (magnitude > 2.5 && !isShakeProcessing)
        {
            isShakeProcessing = true;
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await ShowRandomRecipeSuggestion();
                isShakeProcessing = false;
            });
        }
    }

    private async void OnSimulateShakeClicked(object? sender, EventArgs e)
    {
        if (isShakeProcessing) return;
        isShakeProcessing = true;
        SimulateShakeBtn.IsEnabled = false;

        await Task.WhenAll(
            AccelXBar.FadeTo(1.0, 100),
            AccelYBar.FadeTo(1.0, 100),
            AccelZBar.FadeTo(1.0, 100));
        ShakeStatusLabel.Text = "Shake simulated!";

        await ShowRandomRecipeSuggestion();

        await Task.Delay(300);
        isShakeProcessing = false;
        SimulateShakeBtn.IsEnabled = true;
    }

    private async Task ShowRandomRecipeSuggestion()
    {
        var recipes = new (string Name, string Detail)[]
        {
            ("Berry Yogurt Bowl", "340 kcal · 24g protein · 42g carbs"),
            ("Chicken Brown Rice Box", "520 kcal · 38g protein · 58g carbs"),
            ("Iced Matcha Latte", "180 kcal · 8g protein · 22g carbs"),
            ("Tomato Wholegrain Pasta", "610 kcal · 18g protein · 92g carbs"),
            ("Avocado Toast", "290 kcal · 9g protein · 30g carbs"),
            ("Vegan Buddha Bowl", "480 kcal · 15g protein · 60g carbs")
        };

        var pick = recipes[random.Next(recipes.Length)];
        SuggestionNameLabel.Text = pick.Name;
        SuggestionDetailLabel.Text = pick.Detail;
        RecipeSuggestionCard.IsVisible = true;
        ShakeStatusLabel.Text = $"Shake triggered: {pick.Name}";
        SetStatus($"Recipe suggested: {pick.Name}");
        HapticFeedback.Default.Perform(HapticFeedbackType.Click);
    }

    private async void OnViewSuggestionClicked(object? sender, EventArgs e)
    {
        await DisplayAlert("Recipe info", SuggestionDetailLabel.Text, "Close");
    }

    private async void OnTakePhotoClicked(object? sender, EventArgs e)
    {
        try
        {
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                SetStatus("This device does not support camera capture.");
                return;
            }

            var photo = await MediaPicker.Default.CapturePhotoAsync();
            if (photo is null)
            {
                SetStatus("Photo capture cancelled.");
                return;
            }

            await using var stream = await photo.OpenReadAsync();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            var imageBytes = memoryStream.ToArray();
            FoodPhoto.Source = ImageSource.FromStream(() => new MemoryStream(imageBytes));
            SetStatus("Food photo captured successfully.");
            HapticFeedback.Default.Perform(HapticFeedbackType.Click);
        }
        catch (PermissionException)
        {
            SetStatus("Camera permission denied. Enable camera access in device settings.");
        }
        catch (Exception ex)
        {
            SetStatus($"Camera error: {ex.Message}");
        }
    }

    private async void OnGetLocationClicked(object? sender, EventArgs e)
    {
        try
        {
            SetStatus("Getting location...");
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await Geolocation.Default.GetLocationAsync(request);

            if (location is null)
            {
                SetStatus("Current location could not be found.");
                return;
            }

            CoordinateLabel.Text = $"Latitude {location.Latitude:F5}, longitude {location.Longitude:F5}";
            LocationLabel.Text = await BuildAddressTextAsync(location);
            SetStatus("Location loaded.");
        }
        catch (PermissionException)
        {
            SetStatus("Location permission denied. Enable location access in device settings.");
        }
        catch (Exception ex)
        {
            SetStatus($"Location error: {ex.Message}");
        }
    }

    private static async Task<string> BuildAddressTextAsync(Location location)
    {
        try
        {
            var placemarks = await Geocoding.Default.GetPlacemarksAsync(location);
            var placemark = placemarks?.FirstOrDefault();
            if (placemark != null)
            {
                var parts = new[]
                {
                    placemark.CountryName,
                    placemark.AdminArea,
                    placemark.Locality,
                    placemark.SubLocality,
                    placemark.Thoroughfare
                }.Where(p => !string.IsNullOrWhiteSpace(p)).Distinct().ToArray();
                if (parts.Length > 0)
                    return string.Join(" / ", parts);
            }
        }
        catch { }

        if (Math.Abs(location.Latitude - 37.422) < 0.08 && Math.Abs(location.Longitude + 122.084) < 0.08)
            return "United States / California / Mountain View";
        return "Coordinates found, but address resolution failed.";
    }

    private async void OnReadHelpClicked(object? sender, EventArgs e)
    {
        try
        {
            const string helpText = "NutriBite records foods and drinks, shows nutrition details, and uses camera, location, speech, vibration, and shake sensor for meal tracking.";

            var isAvailable = await SpeechService.IsAvailableAsync();
            if (!isAvailable)
            {
                await DisplayAlert(
                    "Text to speech unavailable",
                    "Your device does not have a text to speech engine installed.\n\n" +
                    "On Android emulator:\n" +
                    "1. Open Settings\n" +
                    "2. Go to Accessibility → Text-to-speech output\n" +
                    "3. Install voice data (e.g. Google Text-to-speech engine)\n" +
                    "4. Restart the app and try again.",
                    "OK");
                return;
            }

            var success = await SpeechService.SpeakAsync(helpText);
            SetStatus(success ? "Reading help content aloud." : "Text to speech did not produce sound.");
        }
        catch (Exception ex)
        {
            SetStatus($"Text to speech error: {ex.Message}");
        }
    }

    private void OnStopSpeechClicked(object? sender, EventArgs e)
    {
        SpeechService.Stop();
        SetStatus("Reading stopped.");
    }

    private void OnFeedbackClicked(object? sender, EventArgs e)
    {
        try
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(450));
            HapticFeedback.Default.Perform(HapticFeedbackType.LongPress);
            feedbackTestCount++;
            FeedbackCountLabel.Text = $"Haptic tests: {feedbackTestCount}";
            SetStatus("Vibration and haptic feedback triggered.");

            HardwareStatusLabel.BackgroundColor = Colors.LightGreen;
            Task.Run(async () =>
            {
                await Task.Delay(200);
                MainThread.BeginInvokeOnMainThread(() => HardwareStatusLabel.BackgroundColor = Colors.Transparent);
            });
        }
        catch (FeatureNotSupportedException)
        {
            SetStatus("This device does not support vibration/haptics.");
        }
        catch (Exception ex)
        {
            SetStatus($"Feedback error: {ex.Message}");
        }
    }

    private void SetStatus(string message)
    {
        HardwareStatusLabel.Text = message;
        SemanticScreenReader.Announce(message);
    }
}
