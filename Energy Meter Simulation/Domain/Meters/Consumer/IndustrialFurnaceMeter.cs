using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared;

namespace Energy_Meter_Simulation.Domain.Meters.Consumer;

/// <summary>
/// DI-friendly adapter for the core <see cref="IndustrialFurnace"/>.
/// Injects ILogger and IOptions&lt;MeterConfiguration&gt; and delegates
/// the core energy computation to an internal IndustrialFurnace instance (_insideInst).
/// </summary>
public sealed class IndustrialFurnaceMeter(
    ILogger<IndustrialFurnaceMeter> logger,
    IOptions<MeterConfiguration> cfg,
    string name,
    string? location = null)
    : IEnergyMeter
{
    private readonly ILogger<IndustrialFurnaceMeter> _log = logger;
    private readonly MeterConfiguration _config = cfg.Value;

    // Core domain instance containing the actual furnace load logic
    private readonly IndustrialFurnace _insideInst = new(name, location);

    public string Id => _insideInst.Id;
    public string Name => _insideInst.Name;
    public MeterType Type => MeterType.Consumer;

    /// <summary>
    /// Returns the scaled energy reading for the given timestamp.
    /// Delegates to the core IndustrialFurnace instance and then applies
    /// a global efficiency (or scaling) factor from configuration.
    /// </summary>
    public async Task<double> GetEnergyReadingAsync(DateTime timestamp)
    {
        _log.LogDebug("IndustrialFurnace reading for {Name} at {Timestamp}", Name, timestamp);

        var baseVal = await _insideInst.GetEnergyReadingAsync(timestamp);

        // Use configured efficiency if valid; otherwise fall back to 1.0
        var eff = _config.Efficiency <= 0 ? 1.0 : _config.Efficiency;
        var scaled = baseVal * eff;

        // Ensure no negative values are returned
        return Math.Max(0.0, scaled);
    }

    /// <summary>
    /// Forces the furnace into the high-load Processing phase.
    /// Thin wrapper over the core domain method.
    /// </summary>
    public void ForceProcessingOn()
    {
        _insideInst.ForceProcessingOn();
    }

    /// <summary>
    /// Disables forced Processing and returns to the normal phase cycle.
    /// Thin wrapper over the core domain method.
    /// </summary>
    public void ForceProcessingOff()
    {
        _insideInst.ForceProcessingOff();
    }
}
