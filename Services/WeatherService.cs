using System.Text.Json;
using CashTrackerMaui.Models;

namespace CashTrackerMaui.Services;

public sealed class WeatherService
{
    readonly HttpClient _http = new();

    public async Task<WeatherSnapshot> GetLocalWeatherAsync()
    {
        var location = await GetLocationOrDefaultAsync();
        var url = $"https://api.open-meteo.com/v1/forecast?latitude={location.Latitude}&longitude={location.Longitude}&current=temperature_2m,weather_code,wind_speed_10m&timezone=auto";

        await using var stream = await _http.GetStreamAsync(url);
        using var doc = await JsonDocument.ParseAsync(stream);
        var current = doc.RootElement.GetProperty("current");

        return new WeatherSnapshot
        {
            Place = location.IsFallback ? "Default area" : "Your area",
            Temperature = current.GetProperty("temperature_2m").GetDouble(),
            WindSpeed = current.GetProperty("wind_speed_10m").GetDouble(),
            WeatherCode = current.GetProperty("weather_code").GetInt32(),
            UpdatedAt = DateTime.Now
        };
    }

    // אם אין הרשאת מיקום, האפליקציה עדיין מציגה מזג אוויר לדוגמה.
    static async Task<AppLocation> GetLocationOrDefaultAsync()
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status == PermissionStatus.Granted)
            {
                var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(8)));
                if (location is not null)
                {
                    return new AppLocation(location.Latitude, location.Longitude, false);
                }
            }
        }
        catch
        {
            // נשארים עם ברירת מחדל אם המכשיר לא מספק מיקום.
        }

        return new AppLocation(32.0853, 34.7818, true);
    }

    readonly record struct AppLocation(double Latitude, double Longitude, bool IsFallback);
}
