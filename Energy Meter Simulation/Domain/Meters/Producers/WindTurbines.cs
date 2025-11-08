using Shared;

namespace Energy_Meter_Simulation.Domain.Meters.Producers;

/// <summary>
///     Wind Turbines (3 x 1 MW = 3 MW total)
///     Per 15-min energy bands by wind speed:
///     -
///     < 3 m/ s:                    0 kWh
///     - 3–6 m/ s:                    ~150 kWh ( farm total)
///     - 6–12 m/ s:                   400–600 kWh
///     - 12–20 m/ s:                  700–750 kWh
///     ->
///     20 m/s (storm shutdown):  0 kWh
///     Gradual wind changes (random walk) + per-turbine availability (~95%).
/// </summary>
public class WindTurbines : EnergyMeter
{
    private const int TurbineCount = 3;

    // Availability Markov parameters (per tick)
    private const double PUpToDown = 0.01; // failure prob
    private const double PDownToUp = 0.19; // repair prob  => steady up = 0.19/(0.19+0.01) = 0.95

    private readonly bool[] _available = new bool[TurbineCount];
    private readonly Random _random;
    private bool _catastofre;

    // Wind model (m/s)

    public WindTurbines(string name, string? location = null, double initialWindMs = 5.0, int? seed = null)
        : base(name, location)
    {
        CurrentWindMs = Math.Clamp(initialWindMs, 0, 25);
        _random = seed.HasValue ? new Random(seed.Value) : new Random();

        // Start with all turbines available (or randomize if you prefer)
        for (var i = 0; i < TurbineCount; i++) _available[i] = true;
    }

    public override MeterType Type => MeterType.Producer;

    // Farm theoretical max per 15-min (3 MW * 0.25 h)
    public static double TheoreticalMaxPerInterval => 3_000.0 * 0.25; // 750 kWh

    // ------ Optional debug helpers ------
    private int AvailableCount => _available.Count(a => a);
    public double CurrentWindMs { get; private set; }

    protected override double ComputeKwh(DateTime timestamp)
    {
        // 1) Update wind gradually (random walk with small steps)
        StepWind();

        // 2) Update availability per turbine (Markov up/down)
        StepAvailability();

        // 3) Map wind to energy band (farm-level ranges)
        var farmKwh = WindToFarmEnergy(CurrentWindMs);

        if (farmKwh <= 0) return 0.0;

        // 4) Apply availability: scale by fraction of turbines up.
        var up = AvailableCount;
        if (up == 0) return 0.0;

        var scale = (double)up / TurbineCount;
        var kwh = farmKwh * scale;

        // Guard
        if (kwh < 0 || double.IsNaN(kwh) || double.IsInfinity(kwh)) kwh = 0.0;

        return kwh;
    }

    /// <summary>
    ///     Random-walk wind: small delta each 15-min tick, clamped to [0..25] m/s.
    /// </summary>
    private void StepWind()
    {
        // Small step in [-1.0 .. +1.0] m/s
        var delta = (2 * _random.NextDouble() - 1) * 1.0;

        // Mild mean reversion: nudge back towards a mid-level (e.g., 8 m/s)
        var mean = 8.0;
        var reversion = 0.05 * (mean - CurrentWindMs);

        CurrentWindMs = Math.Clamp(CurrentWindMs + delta + reversion, 0.0, 25.0);
    }

    /// <summary>
    ///     Update availability per turbine using a simple 2-state Markov chain.
    /// </summary>
    private void StepAvailability()
    {
        for (var i = 0; i < TurbineCount; i++)
            if (_available[i])
            {
                if (_random.NextDouble() < PUpToDown)
                    _available[i] = false;
            }
            else
            {
                if (_random.NextDouble() < PDownToUp)
                    _available[i] = true;
            }
    }

    /// <summary>
    ///     Maps wind speed (m/s) to farm-level energy per 15-min.
    ///     Uses uniform sampling within specified bands for variety.
    /// </summary>
    private double WindToFarmEnergy(double windMs)
    {
        if (_catastofre) return 0.0;
        if (windMs < 3.0) return 0.0;
        if (windMs >= 20.0) return 0.0; // storm shutdown

        if (windMs < 6.0)
            // Light wind: ~150 kWh total (fixed)
            return 150.0;

        if (windMs < 12.0)
            // Moderate: 400–600 kWh
            return 400.0 + _random.NextDouble() * 200.0;

        // Strong: 700–750 kWh
        return 700.0 + _random.NextDouble() * 50.0;
    }

    public void ForceCatastofreOn()
    {
        _catastofre = true;
    }

    public void ForceCatastofreOff()
    {
        _catastofre = false;
    }
}