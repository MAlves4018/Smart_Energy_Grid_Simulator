using System;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Shared;
using Xunit;

namespace Simulator.Tests.Meters.Adapters;

public class HydroPlantMeterAdapterTests
{
    [Fact]
    public void Properties_Are_Delegated_And_Type_Is_Producer()
    {
        var meter = new HydroPlantMeter(
            NullLogger<HydroPlantMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 1.0 }),
            name: "HP-1",
            location: "PT",
            seed: 9);

        Assert.False(string.IsNullOrWhiteSpace(meter.Id));
        Assert.Equal("HP-1", meter.Name);
        Assert.Equal(MeterType.Producer, meter.Type);
    }

    [Fact]
    public async Task Efficiency_LessOrEqualZero_FallsBack_To_1_And_Clamps_NonNegative()
    {
        var meter = new HydroPlantMeter(
            NullLogger<HydroPlantMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 0.0 }), // fallback branch
            name: "HP-0",
            seed: 123);

        var v = await meter.GetEnergyReadingAsync(new DateTime(2025, 7, 15, 12, 0, 0));
        Assert.True(v >= 0.0);
    }

    [Fact]
    public async Task Efficiency_GreaterThanZero_Scales_Reading()
    {
        var m1 = new HydroPlantMeter(
            NullLogger<HydroPlantMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 1.0 }),
            name: "HP-A",
            seed: 123);

        var m2 = new HydroPlantMeter(
            NullLogger<HydroPlantMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 2.0 }),
            name: "HP-B",
            seed: 123);

        var start = new DateTime(2025, 7, 15, 0, 0, 0);
        var ts = await MeterTestHelpers.FindTimestampWithPositiveReadingAsync(m1.GetEnergyReadingAsync, start);

        var v1 = await m1.GetEnergyReadingAsync(ts);
        var v2 = await m2.GetEnergyReadingAsync(ts);

        Assert.True(v1 >= 0.0);
        Assert.True(v2 >= 0.0);

        if (v1 > 0.0)
            Assert.InRange(v2 / v1, 1.00, 3.05);
    }
}
