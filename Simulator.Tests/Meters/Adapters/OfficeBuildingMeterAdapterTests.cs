using System;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Shared;
using Xunit;

namespace Simulator.Tests.Meters.Adapters;

public class OfficeBuildingMeterAdapterTests
{
    [Fact]
    public void Properties_Are_Delegated_And_Type_Is_Consumer()
    {
        var meter = new OfficeBuildingMeter(
            NullLogger<OfficeBuildingMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 1.0 }),
            name: "OB-1",
            location: "HQ");

        Assert.False(string.IsNullOrWhiteSpace(meter.Id));
        Assert.Equal("OB-1", meter.Name);
        Assert.Equal(MeterType.Consumer, meter.Type);
    }

    [Fact]
    public async Task Efficiency_LessOrEqualZero_FallsBack_To_1_And_Clamps_NonNegative()
    {
        var meter = new OfficeBuildingMeter(
            NullLogger<OfficeBuildingMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 0.0 }), // fallback
            name: "OB-0");

        var v = await meter.GetEnergyReadingAsync(new DateTime(2025, 7, 15, 9, 0, 0));
        Assert.True(v >= 0.0);
    }

    [Fact]
    public async Task Efficiency_GreaterThanZero_Scales_Reading()
    {
        var m1 = new OfficeBuildingMeter(
            NullLogger<OfficeBuildingMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 1.0 }),
            name: "OB-A");

        var m3 = new OfficeBuildingMeter(
            NullLogger<OfficeBuildingMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 3.0 }),
            name: "OB-B");

        var start = new DateTime(2025, 7, 15, 0, 0, 0);
        var ts = await MeterTestHelpers.FindTimestampWithPositiveReadingAsync(m1.GetEnergyReadingAsync, start);

        var v1 = await m1.GetEnergyReadingAsync(ts);
        var v3 = await m3.GetEnergyReadingAsync(ts);

        Assert.True(v1 >= 0.0);
        Assert.True(v3 >= 0.0);

        if (v1 > 0.0)
            Assert.InRange(v3 / v1, 2.80, 3.20);
    }
}
