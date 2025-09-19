using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

public sealed class WeatherDto
{
    public string IconURL;
    public DateTimeOffset Date;
    public int Temperature;
    public string Unit;
}

public static class WeatherParser
{
    private sealed class Root { public Properties properties { get; set; } }
    private sealed class Properties { public List<Period> periods { get; set; } }
    private sealed class Period
    {
        public string icon { get; set; }
        public string startTime { get; set; }
        public int temperature { get; set; }
        public string temperatureUnit { get; set; }
    }

    public static List<WeatherDto> Parse(string json, bool makeCelsius = false)
    {
        var root = JsonConvert.DeserializeObject<Root>(json);
        var periods = root?.properties?.periods;
        if (periods == null || periods.Count == 0) return new List<WeatherDto>();

        var list = new List<WeatherDto>(periods.Count);
        foreach (var p in periods)
        {
            var unit = p.temperatureUnit;
            var temp = p.temperature;

            if (makeCelsius && string.Equals(unit, "F", StringComparison.OrdinalIgnoreCase))
            {
                temp = (int)Math.Round((temp - 32) * 5.0 / 9.0);
                unit = "C";
            }

            list.Add(new WeatherDto
            {
                IconURL = p.icon,
                Date = DateTimeOffset.Parse(p.startTime),
                Temperature = temp,
                Unit = unit
            });
        }
        return list;
    }
}
