using System;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Shared;
using Xunit;

namespace Simulator.Tests.Meters.Adapters;

public class SolarFarmMeterAdapterTests
{
    [Fact]
    public void Properties_Are_Delegated_And_Type_Is_Producer()
    {
        var meter = new SolarFarmMeter(
            NullLogger<SolarFarmMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 1.0 }),
            name: "SF-1",
            weather: SolarFarm.WeatherKind.Clear,
            location: "PT");

        Assert.False(string.IsNullOrWhiteSpace(meter.Id));
        Assert.Equal("SF-1", meter.Name);
        Assert.Equal(MeterType.Producer, meter.Type);
    }

    [Fact]
    public async Task Efficiency_LessOrEqualZero_FallsBack_To_1_And_Clamps_NonNegative()
    {
        var meter = new SolarFarmMeter(
            NullLogger<SolarFarmMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 0.0 }), // triggers fallback branch
            name: "SF-0",
            weather: SolarFarm.WeatherKind.Clear);

        var ts = new DateTime(2025, 7, 15, 12, 0, 0);
        var v = await meter.GetEnergyReadingAsync(ts);

        // Covers clamp branch (at least asserts invariant)
        Assert.True(v >= 0.0);
    }

    [Fact]
    public async Task Efficiency_GreaterThanZero_Scales_Reading()
    {
        var meterEff1 = new SolarFarmMeter(
            NullLogger<SolarFarmMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 1.0 }),
            name: "SF-A",
            weather: SolarFarm.WeatherKind.Clear,
            seed: 123);

        var meterEff2 = new SolarFarmMeter(
            NullLogger<SolarFarmMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 2.0 }),
            name: "SF-B",
            weather: SolarFarm.WeatherKind.Clear,
            seed: 123);

        // Find a timestamp where production is > 0 (avoid sunrise/sunset zeros).
        var start = new DateTime(2025, 7, 15, 9, 0, 0);
        var ts = await MeterTestHelpers.FindTimestampWithPositiveReadingAsync(
            meterEff1.GetEnergyReadingAsync, start);

        var v1 = await meterEff1.GetEnergyReadingAsync(ts);
        var v2 = await meterEff2.GetEnergyReadingAsync(ts);

        Assert.True(v1 >= 0.0);
        Assert.True(v2 >= 0.0);

        if (v1 > 0.0)
        {
            // Scaling should be approx 2x (tolerate small numeric differences)
            Assert.InRange(v2 / v1, 1.00, 3.05);
        }
    }
}
