using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared;

namespace Energy_Meter_Simulation.Domain.Meters.Consumer;

/// <summary>
/// DI-friendly adapter for the core <see cref="ProductionLine"/>.
/// Injects ILogger and IOptions&lt;MeterConfiguration&gt; and delegates
/// the core energy computation to an internal ProductionLine instance (_insideInst).
/// </summary>
public sealed class ProductionLineMeter(
    ILogger<ProductionLineMeter> logger,
    IOptions<MeterConfiguration> cfg,
    string name,
    string? location = null)
    : IEnergyMeter
{
    private readonly ILogger<ProductionLineMeter> _log = logger;
    private readonly MeterConfiguration _config = cfg.Value;

    // Core domain instance containing the actual production line load logic
    private readonly ProductionLine _insideInst = new(name, location);

    public string Id => _insideInst.Id;
    public string Name => _insideInst.Name;
    public MeterType Type => MeterType.Consumer;

    /// <summary>
    /// Returns the scaled energy reading for the given timestamp.
    /// Delegates to the core ProductionLine instance and then applies
    /// a global efficiency (or scaling) factor from configuration.
    /// </summary>
    public async Task<double> GetEnergyReadingAsync(DateTime timestamp)
    {
        _log.LogDebug("ProductionLine reading for {Name} at {Timestamp}", Name, timestamp);

        var baseVal = await _insideInst.GetEnergyReadingAsync(timestamp);

        // Use configured efficiency if valid; otherwise fall back to 1.0
        var eff = _config.Efficiency <= 0 ? 1.0 : _config.Efficiency;
        var scaled = baseVal * eff;

        // Ensure no negative values are returned
        return Math.Max(0.0, scaled);
    }
}