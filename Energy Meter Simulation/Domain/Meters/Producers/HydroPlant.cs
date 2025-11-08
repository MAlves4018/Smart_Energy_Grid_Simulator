using Shared;

namespace Energy_Meter_Simulation.Domain.Meters.Producers;

/// <summary>
///     Small Hydroelectric Plant
///     Capacity: 2 MW (2,000 kW)
///     Base production: 400 kWh per 15 min (2,000 kW * 0.25 h)
///     Seasonal variation: Spring 120%, Summer 100%, Autumn 80%, Winter 60%
///     Very stable (±2% variation)
/// </summary>
public class HydroPlant(string name, string? location = null, int? seed = null) : EnergyMeter(name, location)
{
    private const double BaseKwhPerInterval = 400.0; // constant base per 15 min
    private const double NoisePct = 0.02; // ±2%

    private readonly Random _rng = seed.HasValue ? new Random(seed.Value) : new Random();

    public override MeterType Type => MeterType.Producer;

    // theoretical max (base * spring * +2% noise)
    public static double TheoreticalMaxPerInterval => BaseKwhPerInterval * 1.20 * (1.0 + NoisePct);

    protected override double ComputeKwh(DateTime timestamp)
    {
        // 1) Seasonal multiplier
        var season = SeasonalMultiplier(timestamp);

        // 2) Target output
        var target = BaseKwhPerInterval * season;

        // 3) Very small noise ±2% to avoid perfectly flat series
        var jitter = (2 * _rng.NextDouble() - 1) * NoisePct;
        var varied = target * (1.0 + jitter);

        return varied < 0 ? 0.0 : varied;
    }

    /// <summary>
    ///     Seasonal multiplier by month:
    ///     Spring: 120% (Mar–May)
    ///     Summer: 100% (Jun–Aug)
    ///     Autumn: 80%  (Sep–Nov)
    ///     Winter: 60%  (Dec–Feb)
    /// </summary>
    private double SeasonalMultiplier(DateTime ts)
    {
        return ts.Month switch
        {
            3 or 4 or 5 => 1.20, // Spring
            6 or 7 or 8 => 1.00, // Summer
            9 or 10 or 11 => 0.80, // Autumn
            _ => 0.60 // Winter (Dec/Jan/Feb)
        };
    }
}