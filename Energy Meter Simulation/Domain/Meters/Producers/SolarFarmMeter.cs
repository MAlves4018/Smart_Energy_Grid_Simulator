using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared;

namespace Energy_Meter_Simulation.Domain.Meters.Producers;

/// <summary>
/// DI-friendly adapter for the core <see cref="SolarFarm"/>.
/// Injects ILogger and IOptions&lt;MeterConfiguration&gt; and delegates
/// the core energy computation to an internal SolarFarm instance (_insideInst).
/// </summary>
public sealed class SolarFarmMeter(
    ILogger<SolarFarmMeter> logger,
    IOptions<MeterConfiguration> cfg,
    string name,
    SolarFarm.WeatherKind weather,
    string? location = null,
    int? seed = null)
    : IEnergyMeter
{
    private readonly ILogger<SolarFarmMeter> _log = logger;
    private readonly MeterConfiguration _config = cfg.Value;

    // Core domain instance that contains the actual production logic
    private readonly SolarFarm _insideInst = new(name, location, weather, seed);

    public string Id => _insideInst.Id;
    public string Name => _insideInst.Name;
    public MeterType Type => MeterType.Producer;

    /// <summary>
    /// Returns the scaled energy reading for the given timestamp.
    /// Delegates to the core SolarFarm instance and then applies
    /// a global efficiency factor from configuration.
    /// </summary>
    public async Task<double> GetEnergyReadingAsync(DateTime timestamp)
    {
        _log.LogDebug("SolarFarm reading for {Name} at {Timestamp}", Name, timestamp);

        var baseVal = await _insideInst.GetEnergyReadingAsync(timestamp);

        // Use configured efficiency if valid; otherwise fall back to 1.0
        var eff = _config.Efficiency <= 0 ? 1.0 : _config.Efficiency;
        var scaled = baseVal * eff;

        // Ensure no negative values are returned
        return Math.Max(0.0, scaled);
    }
}