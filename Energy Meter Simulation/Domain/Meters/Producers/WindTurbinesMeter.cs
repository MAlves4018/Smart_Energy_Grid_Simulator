using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared;

namespace Energy_Meter_Simulation.Domain.Meters.Producers;

/// <summary>
/// DI-friendly adapter for the core <see cref="WindTurbines"/>.
/// Injects ILogger and IOptions&lt;MeterConfiguration&gt; and delegates
/// the core energy computation to an internal WindTurbines instance (_insideInst).
/// </summary>
public sealed class WindTurbinesMeter(
    ILogger<WindTurbinesMeter> logger,
    IOptions<MeterConfiguration> cfg,
    string name,
    string? location = null,
    double initialWindMs = 5.0,
    int? seed = null)
    : IEnergyMeter
{
    private readonly ILogger<WindTurbinesMeter> _log = logger;
    private readonly MeterConfiguration _config = cfg.Value;

    // Core domain instance that contains the actual wind farm logic
    private readonly WindTurbines _insideInst = new(name, location, initialWindMs, seed);

    public string Id => _insideInst.Id;
    public string Name => _insideInst.Name;
    public MeterType Type => MeterType.Producer;

    /// <summary>
    /// Returns the scaled energy reading for the given timestamp.
    /// Delegates to the core WindTurbines instance and then applies
    /// a global efficiency factor from configuration.
    /// </summary>
    public async Task<double> GetEnergyReadingAsync(DateTime timestamp)
    {
        _log.LogDebug("WindTurbines reading for {Name} at {Timestamp}", Name, timestamp);

        var baseVal = await _insideInst.GetEnergyReadingAsync(timestamp);

        // Use configured efficiency if valid; otherwise fall back to 1.0
        var eff = _config.Efficiency <= 0 ? 1.0 : _config.Efficiency;
        var scaled = baseVal * eff;

        // Ensure no negative values are returned
        return Math.Max(0.0, scaled);
    }

    /// <summary>
    /// Forces a catastrophic shutdown of the wind farm (no production).
    /// Thin wrapper over the core domain method.
    /// </summary>
    public void ForceCatastropheOn()
    {
        _insideInst.ForceCatastofreOn();
    }

    /// <summary>
    /// Clears the catastrophic shutdown state and allows production again.
    /// Thin wrapper over the core domain method.
    /// </summary>
    public void ForceCatastropheOff()
    {
        _insideInst.ForceCatastofreOff();
    }
}
