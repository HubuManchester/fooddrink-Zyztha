namespace FoodDrinkApp.Services;

public static class SpeechService
{
    private static CancellationTokenSource? currentSpeech;

    /// <summary>
    /// Attempts to speak text aloud. Returns true if speech started successfully, false otherwise.
    /// </summary>
    public static async Task<bool> SpeakAsync(string text)
    {
        Stop();

        currentSpeech = new CancellationTokenSource();

        try
        {
            var locale = await FindEnglishLocaleAsync();
            SpeechOptions? options = null;

            if (locale is not null)
            {
                options = new SpeechOptions
                {
                    Volume = 0.9f,
                    Pitch = 1.05f,
                    Locale = locale
                };
            }

            await TextToSpeech.Default.SpeakAsync(text, options, currentSpeech.Token);
            return true;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch (ArgumentException ex)
        {
            System.Diagnostics.Debug.WriteLine($"TTS error: {ex.Message}");
            return false;
        }
    }

    public static Task<bool> SpeakChineseAsync(string text) => SpeakAsync(text);

    public static void Stop()
    {
        if (currentSpeech is null)
        {
            return;
        }

        currentSpeech.Cancel();
        currentSpeech.Dispose();
        currentSpeech = null;
    }

    /// <summary>
    /// Checks whether the device has TTS support and at least one voice installed.
    /// </summary>
    public static async Task<bool> IsAvailableAsync()
    {
        try
        {
            var locales = await TextToSpeech.Default.GetLocalesAsync();
            return locales is not null && locales.Any();
        }
        catch
        {
            return false;
        }
    }

    private static async Task<Locale?> FindEnglishLocaleAsync()
    {
        try
        {
            var locales = await TextToSpeech.Default.GetLocalesAsync();
            var english = locales.FirstOrDefault(locale =>
                locale.Language.StartsWith("en", StringComparison.OrdinalIgnoreCase));
            if (english is not null)
                return english;

            return locales.FirstOrDefault();
        }
        catch
        {
            return null;
        }
    }
}
