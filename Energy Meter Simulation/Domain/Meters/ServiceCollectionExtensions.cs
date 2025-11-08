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
        services.AddSingleton<ISimulationConfiguration, SimulationConfiguration>();
        // Factories
        services.AddSingleton<IMeterFactory, MeterFactory>();
        // Meters (register as transient for multi-instance scenarios)
        services.AddTransient<SolarFarmMeter>();
        // services.AddTransient<WindTurbinesMeter>();
        // services.AddTransient<HydroPlantMeter>();
        // services.AddTransient<IndustrialFurnaceMeter>();
        // services.AddTransient<ProductionLineMeter>();
        // services.AddTransient<OfficeBuildingMeter>();
        
        services.AddLogging(builder => builder.AddConsole());
        
        return services;
    }
}

//
// // Stubs para compilar já (troca pela tua lógica real depois)
// public class SolarFarmMeter(ILogger<SolarFarmMeter> logger, string id, string name, MeterConfiguration cfg)
//     : IEnergyMeter
// {
//     public string Id { get; } = id;
//     public string Name { get; } = name;
//     public MeterType Type => MeterType.Producer;
//     private readonly MeterConfiguration _cfg = cfg;
//
//     public Task<double> GetEnergyReadingAsync(DateTime timestamp)
//     {
//         logger.LogDebug("Solar reading for {Name} at {Ts}", Name, timestamp);
//         return Task.FromResult(0.0);
//     }
// }
//
// public class WindTurbineMeter(ILogger<WindTurbineMeter> logger, string id, string name, MeterConfiguration cfg)
//     : IEnergyMeter
// {
//     public string Id { get; } = id;
//     public string Name { get; } = name;
//     public MeterType Type => MeterType.Producer;
//     private readonly MeterConfiguration _cfg = cfg;
//
//     public Task<double> GetEnergyReadingAsync(DateTime timestamp)
//     {
//         logger.LogDebug("Wind reading for {Name} at {Ts}", Name, timestamp);
//         return Task.FromResult(0.0);
//     }
// }

public abstract class SimulationConfiguration : ISimulationConfiguration
{
    public TimeSpan TickInterval { get; set; }
    public DateTime StartTime { get; set; }
    public double SpeedFactor { get; set; }
}