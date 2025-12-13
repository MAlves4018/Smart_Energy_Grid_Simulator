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
    [InlineData("SolarFarm", typeof(SolarFarm))]
    [InlineData(" WindTurbine ", typeof(WindTurbines))] // cobre Trim()
    [InlineData("HydroPlant", typeof(HydroPlant))]
    [InlineData("IndustrialFurnace", typeof(IndustrialFurnace))]
    [InlineData("ProductionLine", typeof(ProductionLine))]
    [InlineData("OfficeBuilding", typeof(OfficeBuilding))]
    public void CreateMeter_KnownTypes_Returns_ExpectedConcreteType(string meterType, Type expected)
    {
        // Arrange
        var sp = BuildServiceProviderWithNamedConfigs();
        var factory = new MeterFactory(sp, NullLogger<MeterFactory>.Instance);

        // Nota: o parâmetro `config` não é usado pelo MeterFactory (ele usa named options).
        // Mas passamos na mesma para cobrir assinatura.
        var unusedConfig = new MeterConfiguration { Capacity = 999, Efficiency = 9.99, Count = 99 };

        // Act
        var meter = factory.CreateMeter(meterType, meterId: "m-1", config: unusedConfig, name: "Meter One");

        // Assert
        Assert.NotNull(meter);
        Assert.IsType(expected, meter);
        Assert.Equal("m-1", meter.Id);
        Assert.Equal("Meter One", meter.Name);
    }

    [Fact]
    public void CreateMeter_UnknownType_Throws_ArgumentOutOfRangeException_With_TypeName()
    {
        // Arrange
        var sp = BuildServiceProviderWithNamedConfigs();
        var factory = new MeterFactory(sp, NullLogger<MeterFactory>.Instance);

        // Act
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            factory.CreateMeter("NopeMeter", "x", new MeterConfiguration(), "X"));

        // Assert
        Assert.Contains("Unknown meter type", ex.Message);
        Assert.Contains("NopeMeter", ex.Message);
        Assert.Equal("meterType", ex.ParamName);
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
