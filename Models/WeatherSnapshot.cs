namespace CashTrackerMaui.Models;

public sealed class WeatherSnapshot
{
    public string Place { get; set; } = "Your area";
    public double Temperature { get; set; }
    public double WindSpeed { get; set; }
    public int WeatherCode { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public string Summary => WeatherCode switch
    {
        0 => "Clear",
        1 or 2 or 3 => "Cloudy",
        45 or 48 => "Fog",
        51 or 53 or 55 or 61 or 63 or 65 => "Rain",
        71 or 73 or 75 => "Snow",
        80 or 81 or 82 => "Showers",
        95 or 96 or 99 => "Storm",
        _ => "Weather"
    };
}
