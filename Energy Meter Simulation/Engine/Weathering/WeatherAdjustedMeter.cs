using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Weather;
using Shared;

namespace Energy_Meter_Simulation.Engine.Weathering;

/**
 * WeatherAdjustedMeter (decorator)
 * --------------------------------
 * Wraps any IEnergyMeter and scales its reading using weather factors.
 * Modes:
 * - SolarLike → scale by (1 - 0.8 * cloudCover)
 * - WindLike  → map wind speed to the turbine-like bands
 */
public sealed class WeatherAdjustedMeter(IEnergyMeter inner, IWeatherProvider weather, WeatherAdjustedMeter.Mode mode) : IEnergyMeter
{
    public enum Mode { SolarLike, WindLike }

    private readonly IEnergyMeter _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    private readonly IWeatherProvider _weather = weather ?? throw new ArgumentNullException(nameof(weather));

    public string Id => _inner.Id;
    public string Name => _inner.Name + " (Wx)";
    public MeterType Type => _inner.Type;

    public async Task<double> GetEnergyReadingAsync(DateTime timestamp)
    {
        var baseVal = await _inner.GetEnergyReadingAsync(timestamp);
        var factor = mode switch
        {
            Mode.SolarLike => 1.0 - 0.8 * Math.Clamp(_weather.GetCloudCover(timestamp), 0, 1),
            Mode.WindLike  => WindFactor(_weather.GetWindSpeed(timestamp)),
            _ => 1.0
        };
        return Math.Max(0.0, baseVal * factor);
    }

    private static double WindFactor(double v)
    {
        return v switch
        {
            // Rough bands like WindTurbines
            < 3.0 => 0.0,
            < 6.0 => 0.30,
            < 12.0 => 0.70,
            <= 20.0 => 0.90,
            _ => 0.0
        };
    }
}