# NutriBite

A food and drink tracking app built with .NET MAUI.

NutriBite lets you record meals, view nutrition at a glance, and take photos of what you eat. It also demonstrates how mobile hardware like the camera, GPS, text-to-speech, vibration, and the accelerometer can be used in a real application.

## What it does

- Browse and search food records in a two-column grid
- Tap a record to see full nutrition info — protein, carbs, fat, and calories
- Swipe left on a record to delete it
- Add a new record with name, category, description, and nutrition values; snapping a photo is optional
- Take photos of meals on both the add screen and the detail screen
- Hardware features page with camera capture, GPS location and reverse geocoding, text-to-speech, vibration and haptic feedback, and live accelerometer data with shake-to-suggest a random recipe
- Switch between light and dark themes, or toggle large text mode which scales instantly across all pages
- When an external API endpoint is configured, data is fetched from the network; if the network is unavailable, it falls back to local data silently

## Pages

| Page | What it does |
|------|-------------|
| **Recipes** | Grid of food cards with search bar, swipe-to-delete, and pull-to-refresh |
| **Add** | Form with validation for name, category, description, and nutrition numbers; optional photo capture |
| **Detail** | Nutrition breakdown with coloured bars, text-to-speech, vibration demo, and photo capture |
| **Hardware** | Camera, GPS + geocoding, text-to-speech, vibration/haptic button, accelerometer visualisation and shake simulation |
| **Settings** | Theme picker (light / dark / system) and large text toggle |

## Screenshots

*(Add screenshots here)*

## Tech stack

- .NET MAUI (targets Android, iOS, Mac Catalyst, Windows)
- MVVM-lite pattern with services and models separated from pages
- ConditionalWeakTable-based font scaling that broadcasts changes to all open pages
- Local fallback data when no API endpoint is configured

## How to run

Open `FoodDrinkApp.csproj` in Visual Studio 2022 with the .NET MAUI workload.

```powershell
# Android
dotnet build -t:Run -f net9.0-android

# Windows
dotnet build -t:Run -f net9.0-windows10.0.19041.0
```