using System;
using Energy_Meter_Simulation.Domain.Weather;
using Xunit;

namespace Simulator.Tests.Weather;

public class WeatherSampleTests
{
    [Fact]
    public void WeatherSample_Stores_All_Values()
    {
        var ts = new DateTime(2025, 7, 15, 12, 0, 0);
        var s = new WeatherSample(ts, CloudCover: 0.25, WindMs: 5.5);

        Assert.Equal(ts, s.Timestamp);
        Assert.Equal(0.25, s.CloudCover);
        Assert.Equal(5.5, s.WindMs);
    }

    [Fact]
    public void WeatherSample_ValueEquality_Works()
    {
        var ts = new DateTime(2025, 7, 15, 12, 0, 0);

        var a = new WeatherSample(ts, 0.1, 2.0);
        var b = new WeatherSample(ts, 0.1, 2.0);
        var c = new WeatherSample(ts, 0.2, 2.0);

        Assert.Equal(a, b);
        Assert.NotEqual(a, c);
    }

    [Fact]
    public void WeatherSample_Deconstruction_Works()
    {
        var ts = new DateTime(2025, 7, 15, 12, 0, 0);
        var s = new WeatherSample(ts, 0.33, 7.7);

        var (t, cloud, wind) = s;

        Assert.Equal(ts, t);
        Assert.Equal(0.33, cloud);
        Assert.Equal(7.7, wind);
    }

    [Fact]
    public void WeatherSample_WithExpression_Creates_Modified_Copy()
    {
        var ts = new DateTime(2025, 7, 15, 12, 0, 0);
        var s1 = new WeatherSample(ts, 0.4, 3.0);

        var s2 = s1 with { WindMs = 9.0 };

        Assert.Equal(s1.Timestamp, s2.Timestamp);
        Assert.Equal(s1.CloudCover, s2.CloudCover);
        Assert.Equal(9.0, s2.WindMs);
    }
}
