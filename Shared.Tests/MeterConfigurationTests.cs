using Shared;
using Xunit;

namespace Shared.Tests;

public class MeterConfigurationTests
{
    [Fact]
    public void Defaults_Are_Zero()
    {
        var cfg = new MeterConfiguration();

        Assert.Equal(0, cfg.Capacity);
        Assert.Equal(0.0, cfg.Efficiency);
        Assert.Equal(0, cfg.Count);
    }

    [Fact]
    public void Properties_Can_Be_Set_And_Read()
    {
        var cfg = new MeterConfiguration
        {
            Capacity = 123,
            Efficiency = 0.85,
            Count = 7
        };

        Assert.Equal(123, cfg.Capacity);
        Assert.Equal(0.85, cfg.Efficiency);
        Assert.Equal(7, cfg.Count);
    }
}
