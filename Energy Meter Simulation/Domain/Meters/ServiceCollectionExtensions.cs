using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Microsoft.Extensions.DependencyInjection;
using Shared;
using Microsoft.Extensions.Logging;
namespace Energy_Meter_Simulation.Domain.Meters;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEnergySimulation(this IServiceCollection services)
    {
        // Configuration
        services.AddSingleton<ISimulationConfiguration, Shared.SimulationConfiguration>();
        // Factories
        services.AddSingleton<IMeterFactory, MeterFactory>();
        // Meters (register as transient for multi-instance scenarios)
        services.AddTransient<SolarFarmMeter>();
        services.AddTransient<WindTurbinesMeter>();
        services.AddTransient<HydroPlantMeter>();
        services.AddTransient<IndustrialFurnaceMeter>();
        services.AddTransient<ProductionLineMeter>();
        services.AddTransient<OfficeBuildingMeter>();
        
        services.AddLogging(builder => builder.AddConsole());
        
        return services;
    }
}
