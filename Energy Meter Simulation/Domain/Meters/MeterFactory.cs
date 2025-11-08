using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared;

namespace Energy_Meter_Simulation.Domain.Meters;

public sealed class MeterFactory(IServiceProvider sp, ILogger<MeterFactory> log) : IMeterFactory
{
    public IEnergyMeter CreateMeter(string meterType, string meterId, MeterConfiguration config, string name)
    {
        var key = meterType.Trim();

        switch (key)
        {
            case "SolarFarm":
            {
                var cfg = sp.GetRequiredService<IOptionsSnapshot<MeterConfiguration>>().Get("SolarFarm");
                return ActivatorUtilities.CreateInstance<Producers.SolarFarm>(sp, meterId, name, cfg);
            }
            case "WindTurbine":
            {
                var cfg = sp.GetRequiredService<IOptionsSnapshot<MeterConfiguration>>().Get("WindTurbine");
                return ActivatorUtilities.CreateInstance<Producers.WindTurbines>(sp, meterId, name, cfg);
            }
            case "HydroPlant":
            {
                var cfg = sp.GetRequiredService<IOptionsSnapshot<MeterConfiguration>>().Get("HydroPlant");
                return ActivatorUtilities.CreateInstance<Producers.HydroPlant>(sp, meterId, name, cfg);
            }
            case "IndustrialFurnace":
            {
                var cfg = sp.GetRequiredService<IOptionsSnapshot<MeterConfiguration>>().Get("IndustrialFurnace");
                return ActivatorUtilities.CreateInstance<Consumer.IndustrialFurnace>(sp, meterId, name, cfg);
            }
            case "ProductionLine":
            {
                var cfg = sp.GetRequiredService<IOptionsSnapshot<MeterConfiguration>>().Get("ProductionLine");
                return ActivatorUtilities.CreateInstance<Consumer.ProductionLine>(sp, meterId, name, cfg);
            }
            case "OfficeBuilding":
            {
                var cfg = sp.GetRequiredService<IOptionsSnapshot<MeterConfiguration>>().Get("OfficeBuilding");
                return ActivatorUtilities.CreateInstance<Consumer.OfficeBuilding>(sp, meterId, name, cfg);
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(meterType), $"Unknown meter type: {meterType}");
        }
    }
}
