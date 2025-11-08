namespace Energy_Meter_Simulation.Domain.Weather;

/**
 * StaticWeatherProvider
 * ---------------------
 * Deterministic and simple:
 * - CloudCover: clean morning → partly cloudy afternoon → lower at dusk.
 * - Wind: soft random walk with mild mean reversion to 8 m/s.
 */
public sealed class StaticWeatherProvider(int seed = 123) : IWeatherProvider
{
    private readonly Dictionary<DateTime, double> _windCache = new();

    public double GetCloudCover(DateTime ts)
    {
        var h = ts.Hour;
        return h switch
        {
            // 0 at 06:00 → 0.6 at 15:00 → 0.2 at 20:00, clamp otherwise
            <= 6 => 0.0,
            >= 20 => 0.2,
            <= 15 => Lerp(0.0, 0.6, (h - 6) / 9.0),
            _ => Lerp(0.6, 0.2, (h - 15) / 5.0)
        };

        static double Lerp(double a, double b, double t) => a + (b - a) * Math.Clamp(t, 0, 1);
    }

    public double GetWindSpeed(DateTime ts)
    {
        var key = new DateTime(ts.Year, ts.Month, ts.Day, ts.Hour, ts.Minute, 0);
        if (_windCache.TryGetValue(key, out var v)) return v;

        var rnd = new Random(seed + key.Hour * 31 + key.Minute);
        var prev = _windCache.Count == 0 ? 8.0 : _windCache.Values.Last();
        var delta = (2 * rnd.NextDouble() - 1) * 1.2; // [-1.2..1.2]
        var reversion = 0.06 * (8.0 - prev);
        v = Math.Clamp(prev + delta + reversion, 0.0, 25.0);
        _windCache[key] = v;
        return v;
    }
}