namespace Energy_Meter_Simulation.Domain.Meters.Producers;

/// <summary>
///     Solar Farm (PV)
///     Capacity: 5 MW
///     Peak: up to 1,250 kWh per 15 min (5000 kW * 0.25 h)
///     Pattern: 0 at night, smooth sunrise/sunset, mid-day peak
///     Weather: Clear=100%, Partly=60-80% (random), Overcast=20-30% (random)
///     Season: Winter ~60% of summer
/// </summary>
public class SolarFarm(
    string name,
    string? location = null,
    SolarFarm.WeatherKind weather = SolarFarm.WeatherKind.Clear,
    int? seed = null)
    : EnergyMeter(name, location)
{
    // Weather model
    public enum WeatherKind
    {
        Clear,
        PartlyCloudy,
        Overcast
    }

    // Installed capacity
    private const double CapacityKw = 5_000.0; // 5 MW
    private readonly Random _random = seed.HasValue ? new Random(seed.Value) : new Random();

    // Sunrise/sunset used for the simple curve (can be tuned per scenario)
    // We aim to peak around ~13:00 so 06:00..20:00 (11:00-14:00 high)
    private readonly TimeOnly _sunrise = new(6, 0);
    private readonly TimeOnly _sunset = new(20, 0);

    public override MeterType Type => MeterType.Producer;
    public static double TheoreticalMaxPerInterval => CapacityKw * 0.25; // 1250 kWh

    protected override double ComputeKwh(DateTime timestamp)
    {
        // 1) Base irradiance shape (0..1), 0 at night, smooth bell in daytime
        var shape = DaylightShape(timestamp);

        if (shape <= 0.0)
            return 0.0;

        // 2) Weather efficiency
        var weather = WeatherEfficiency();

        // 3) Seasonal multiplier (winter ~60% of summer)
        var season = SeasonalMultiplier(timestamp);

        // 4) Raw output (kWh per 15 min)
        // capacity factor = shape * weather * season
        var kwh = TheoreticalMaxPerInterval * shape * weather * season;

        // Guard against negatives or NaN (shouldn't happen)
        if (kwh < 0 || double.IsNaN(kwh) || double.IsInfinity(kwh)) kwh = 0.0;

        return kwh;
    }

    /// <summary>
    ///     Smooth daylight shape in [0,1]:
    ///     - 0 at/below sunrise and sunset
    ///     - Sinusoidal crest around midday (near 1.0)
    ///     This is a simple approximation; it's fast and stable for the assignment.
    /// </summary>
    private double DaylightShape(DateTime ts)
    {
        var t = TimeOnly.FromDateTime(ts);
        if (t <= _sunrise || t >= _sunset) return 0.0;

        // Normalized phase from sunrise (0) to sunset (1)
        var daylightMinutes = (_sunset.ToTimeSpan() - _sunrise.ToTimeSpan()).TotalMinutes; // e.g. 14h => 840 min
        var fromSunrise = (t.ToTimeSpan() - _sunrise.ToTimeSpan()).TotalMinutes;
        var phase = fromSunrise / daylightMinutes; // 0..1

        // Smooth crest with sine: sin(pi * phase), 0 at edges, 1 at center
        var shape = Math.Sin(Math.PI * phase); // [0..1]
        if (shape < 0) shape = 0;

        // Optional mild smoothing / boosting around 11:00–14:00
        // (You can leave the pure sine; it's already high around midday.)
        return shape;
    }

    /// <summary>
    ///     Weather efficiency:
    ///     - Clear: 1.0 (tiny jitter)
    ///     - Partly: random between 0.60 and 0.80 (cloud passages per tick)
    ///     - Overcast: random between 0.20 and 0.30
    /// </summary>
    private double WeatherEfficiency()
    {
        switch (weather)
        {
            case WeatherKind.Clear:
                // tiny jitter ±2% to avoid too-flat plateaus
                var jitter = 1.0 + (2 * _random.NextDouble() - 1) * 0.02;
                return Math.Clamp(jitter, 0.96, 1.04);

            case WeatherKind.PartlyCloudy:
                return 0.60 + _random.NextDouble() * 0.20; // [0.60..0.80]

            case WeatherKind.Overcast:
                return 0.20 + _random.NextDouble() * 0.10; // [0.20..0.30]

            default:
                return 1.0;
        }
    }

    /// <summary>
    ///     Seasonal multiplier:
    ///     - Winter (Dec/Jan/Feb): 0.60
    ///     - Else: 1.00
    ///     You can refine (e.g., shoulder seasons), but the assignment only requires winter ~60%.
    /// </summary>
    private static double SeasonalMultiplier(DateTime ts)
    {
        return ts.Month switch
        {
            12 or 1 or 2 => 0.60,
            _ => 1.00
        };
    }
}