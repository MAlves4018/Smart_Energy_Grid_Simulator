using System;
using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Shared;
using Xunit;

namespace Simulator.Tests.Meters.Factory;

public class MeterFactoryTests
{
    private static IServiceProvider BuildServiceProviderWithNamedConfigs()
    {
        var services = new ServiceCollection();

        services.AddLogging();

        services.AddOptions();
        services.Configure<MeterConfiguration>("SolarFarm", cfg => { cfg.Capacity = 10; cfg.Efficiency = 1.1; cfg.Count = 1; });
        services.Configure<MeterConfiguration>("WindTurbine", cfg => { cfg.Capacity = 20; cfg.Efficiency = 1.2; cfg.Count = 2; });
        services.Configure<MeterConfiguration>("HydroPlant", cfg => { cfg.Capacity = 30; cfg.Efficiency = 1.3; cfg.Count = 3; });
        services.Configure<MeterConfiguration>("IndustrialFurnace", cfg => { cfg.Capacity = 40; cfg.Efficiency = 0.9; cfg.Count = 4; });
        services.Configure<MeterConfiguration>("ProductionLine", cfg => { cfg.Capacity = 50; cfg.Efficiency = 0.8; cfg.Count = 5; });
        services.Configure<MeterConfiguration>("OfficeBuilding", cfg => { cfg.Capacity = 60; cfg.Efficiency = 0.7; cfg.Count = 6; });

        // (Opcional) Se algum meter precisar de serviços extra via DI,
        // adiciona aqui. Para já, os produtores/consumidores tipicamente usam logger + options.
        // Ex: services.AddSingleton<IWeatherProvider, StaticWeatherProvider>();

        return services.BuildServiceProvider();
    }

    [Theory]
    [InlineData("SolarFarm", typeof(Energy_Meter_Simulation.Domain.Meters.Producers.SolarFarmMeter))]
    [InlineData(" WindTurbine ", typeof(Energy_Meter_Simulation.Domain.Meters.Producers.WindTurbinesMeter))]
    [InlineData("HydroPlant", typeof(Energy_Meter_Simulation.Domain.Meters.Producers.HydroPlantMeter))]
    [InlineData("IndustrialFurnace", typeof(Energy_Meter_Simulation.Domain.Meters.Consumer.IndustrialFurnaceMeter))]
    [InlineData("ProductionLine", typeof(Energy_Meter_Simulation.Domain.Meters.Consumer.ProductionLineMeter))]
    [InlineData("OfficeBuilding", typeof(Energy_Meter_Simulation.Domain.Meters.Consumer.OfficeBuildingMeter))]
    public void CreateMeter_KnownTypes_Returns_ExpectedConcreteType(string meterType, Type expected)
    {
        // Arrange
        var sp = BuildServiceProviderWithNamedConfigs();
        var factory = new MeterFactory(sp, Microsoft.Extensions.Logging.Abstractions.NullLogger<MeterFactory>.Instance);

        var unusedConfig = new MeterConfiguration { Capacity = 999, Efficiency = 9.99, Count = 99 };

        // Act
        var meter = factory.CreateMeter(meterType, meterId: "m-1", config: unusedConfig, name: "Meter One");

        // Assert
        Assert.NotNull(meter);
        Assert.IsType(expected, meter);

        // Nota: como são adapters, o Id pode ser gerado internamente.
        Assert.Equal("Meter One", meter.Name);
    }


    [Fact]
    public async Task Efficiency_GreaterThanZero_Scales_Reading()
    {
        var m1 = new OfficeBuildingMeter(
            Microsoft.Extensions.Logging.Abstractions.NullLogger<OfficeBuildingMeter>.Instance,
            Microsoft.Extensions.Options.Options.Create(new Shared.MeterConfiguration { Efficiency = 1.0 }),
            name: "OB-A");

        var m3 = new OfficeBuildingMeter(
            Microsoft.Extensions.Logging.Abstractions.NullLogger<OfficeBuildingMeter>.Instance,
            Microsoft.Extensions.Options.Options.Create(new Shared.MeterConfiguration { Efficiency = 3.0 }),
            name: "OB-B");

        var start = new DateTime(2025, 7, 15, 0, 0, 0);
        var ts = await Simulator.Tests.Meters.Adapters.MeterTestHelpers.FindTimestampWithPositiveReadingAsync(
            m1.GetEnergyReadingAsync, start);

        var v1 = await m1.GetEnergyReadingAsync(ts);
        var v3 = await m3.GetEnergyReadingAsync(ts);

        Assert.True(v1 >= 0.0);
        Assert.True(v3 >= 0.0);

        // Não forçamos um rácio ultra apertado para evitar flakiness.
        // Queremos garantir que o scaling está a ser aplicado "na direção certa".
        if (v1 > 0.0)
        {
            Assert.True(v3 > v1);

            var ratio = v3 / v1;

            // tolerância mais larga para acomodar variações internas
            Assert.InRange(ratio, 2.5, 3.5);
        }
    }


    [Fact]
    public void CreateMeter_MeterType_WithOnlySpaces_Throws()
    {
        // Arrange
        var sp = BuildServiceProviderWithNamedConfigs();
        var factory = new MeterFactory(sp, NullLogger<MeterFactory>.Instance);

        // Act
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            factory.CreateMeter("   ", "x", new MeterConfiguration(), "X"));

        // Assert
        Assert.Contains("Unknown meter type", ex.Message);
    }
}
