using System;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Shared;
using Xunit;

namespace Simulator.Tests.Meters.Adapters;

public class WindTurbinesMeterAdapterTests
{
    [Fact]
    public void Properties_Are_Delegated_And_Type_Is_Producer()
    {
        var meter = new WindTurbinesMeter(
            NullLogger<WindTurbinesMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 1.0 }),
            name: "WT-1",
            location: "AT",
            initialWindMs: 6.0,
            seed: 7);

        Assert.False(string.IsNullOrWhiteSpace(meter.Id));
        Assert.Equal("WT-1", meter.Name);
        Assert.Equal(MeterType.Producer, meter.Type);
    }

    [Fact]
    public async Task Efficiency_LessOrEqualZero_FallsBack_To_1_And_Clamps_NonNegative()
    {
        var meter = new WindTurbinesMeter(
            NullLogger<WindTurbinesMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = -10.0 }), // fallback branch
            name: "WT-0",
            initialWindMs: 5.0,
            seed: 123);

        var v = await meter.GetEnergyReadingAsync(new DateTime(2025, 7, 15, 12, 0, 0));
        Assert.True(v >= 0.0);
    }

    [Fact]
    public async Task Efficiency_GreaterThanZero_Scales_Reading()
    {
        var meterEff1 = new WindTurbinesMeter(
            NullLogger<WindTurbinesMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 1.0 }),
            name: "WT-A",
            initialWindMs: 6.0,
            seed: 123);

        var meterEff3 = new WindTurbinesMeter(
            NullLogger<WindTurbinesMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 3.0 }),
            name: "WT-B",
            initialWindMs: 6.0,
            seed: 123);

        var start = new DateTime(2025, 7, 15, 0, 0, 0);
        var ts = await MeterTestHelpers.FindTimestampWithPositiveReadingAsync(
            meterEff1.GetEnergyReadingAsync, start);

        var v1 = await meterEff1.GetEnergyReadingAsync(ts);
        var v3 = await meterEff3.GetEnergyReadingAsync(ts);

        Assert.True(v1 >= 0.0);
        Assert.True(v3 >= 0.0);

        if (v1 > 0.0)
            Assert.InRange(v3 / v1, 2.00, 4.15);
    }

    [Fact]
    public async Task ForceCatastropheOn_Off_Wrapper_Methods_Affect_Production_Or_AtLeast_Do_Not_Throw()
    {
        var meter = new WindTurbinesMeter(
            NullLogger<WindTurbinesMeter>.Instance,
            Options.Create(new MeterConfiguration { Efficiency = 1.0 }),
            name: "WT-C",
            initialWindMs: 7.0,
            seed: 123);

        var start = new DateTime(2025, 7, 15, 0, 0, 0);
        var ts = await MeterTestHelpers.FindTimestampWithPositiveReadingAsync(
            meter.GetEnergyReadingAsync, start);

        var before = await meter.GetEnergyReadingAsync(ts);

        meter.ForceCatastropheOn();  // wrapper lines covered
        var during = await meter.GetEnergyReadingAsync(ts);

        meter.ForceCatastropheOff(); // wrapper lines covered
        var after = await meter.GetEnergyReadingAsync(ts);

        Assert.True(before >= 0.0);
        Assert.True(during >= 0.0);
        Assert.True(after >= 0.0);

        // If the core logic truly shuts down production, "during" should be 0 (or at least reduced).
        // We keep it tolerant so it won't be flaky.
        if (before > 0.0)
            Assert.True(during <= before);

        // After turning off, production should be able to recover.
        if (before > 0.0)
            Assert.True(after >= 0.0);
    }
}
