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
        var snap = sp.GetRequiredService<IOptionsSnapshot<MeterConfiguration>>();

        switch (key)
        {
            case "SolarFarm":
            {
                var cfg = Options.Create(snap.Get("SolarFarm"));
                return ActivatorUtilities.CreateInstance<Domain.Meters.Producers.SolarFarmMeter>(
                    sp,
                    cfg,
                    name,
                    Domain.Meters.Producers.SolarFarm.WeatherKind.Clear,
                    "Factory"
                );
            }

            case "WindTurbine":
            {
                var cfg = Options.Create(snap.Get("WindTurbine"));
                return ActivatorUtilities.CreateInstance<Domain.Meters.Producers.WindTurbinesMeter>(sp, cfg, name);
            }
            case "HydroPlant":
            {
                var cfg = Options.Create(snap.Get("HydroPlant"));
                return ActivatorUtilities.CreateInstance<Domain.Meters.Producers.HydroPlantMeter>(sp, cfg, name);
            }
            case "IndustrialFurnace":
            {
                var cfg = Options.Create(snap.Get("IndustrialFurnace"));
                return ActivatorUtilities.CreateInstance<Domain.Meters.Consumer.IndustrialFurnaceMeter>(sp, cfg, name);
            }
            case "ProductionLine":
            {
                var cfg = Options.Create(snap.Get("ProductionLine"));
                return ActivatorUtilities.CreateInstance<Domain.Meters.Consumer.ProductionLineMeter>(sp, cfg, name);
            }
            case "OfficeBuilding":
            {
                var cfg = Options.Create(snap.Get("OfficeBuilding"));
                return ActivatorUtilities.CreateInstance<Domain.Meters.Consumer.OfficeBuildingMeter>(sp, cfg, name);
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(meterType), $"Unknown meter type: {meterType}");
        }
    }
}
