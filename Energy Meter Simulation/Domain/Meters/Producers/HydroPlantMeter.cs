using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared;

namespace Energy_Meter_Simulation.Domain.Meters.Producers;

/// <summary>
/// Adapter DI-friendly para a tua classe core <see cref="HydroPlant"/>.
/// Injeta ILogger e IOptions<MeterConfiguration>, mas reutiliza a lógica original
/// através de um campo interno (_insideInst).
/// </summary>
public sealed class HydroPlantMeter(
    ILogger<HydroPlantMeter> logger,
    IOptions<MeterConfiguration> cfg,
    string name,
    string? location = null,
    int? seed = null)
    : IEnergyMeter
{
    private readonly ILogger<HydroPlantMeter> _log = logger;
    private readonly MeterConfiguration _config = cfg.Value;
    
    private readonly HydroPlant _insideInst = new(name, location, seed);

    public string Id => _insideInst.Id; 
    public string Name => _insideInst.Name;
    public MeterType Type => MeterType.Producer;

    public async Task<double> GetEnergyReadingAsync(DateTime timestamp)
    {
        _log.LogDebug("HydroPlant reading for {Name} at {Timestamp}", Name, timestamp);
        var baseVal = await _insideInst.GetEnergyReadingAsync(timestamp);
        //Fallback ternario
        var eff = (_config.Efficiency <= 0) ? 1.0 : _config.Efficiency;
        var scaled = baseVal * eff;

        return Math.Max(0.0, scaled);
    }
}