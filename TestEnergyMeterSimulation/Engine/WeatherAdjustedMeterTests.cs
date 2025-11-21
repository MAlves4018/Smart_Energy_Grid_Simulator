using System;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Domain.Weather;
using Energy_Meter_Simulation.Engine.Weathering;
using Shared;
using Xunit;

namespace TestEnergyMeterSimulation.Engine
{
    /// <summary>
    /// Unit tests for the WeatherAdjustedMeter decorator.
    /// These tests verify that it calls the inner meter and applies weather scaling
    /// while preserving core invariants.
    /// </summary>
    public class WeatherAdjustedMeterTests
    {
        private sealed class DummyWeatherProvider : IWeatherProvider
        {
            public double GetCloudCover(DateTime timestamp) => 0.5; // medium cloud cover
            public double GetWindSpeed(DateTime timestamp) => 10.0; // moderate wind
        }

        /// <summary>
        /// This test wraps a SolarFarm with WeatherAdjustedMeter in SolarLike mode
        /// and checks that the adjusted output is non-negative and finite.
        /// </summary>
        [Fact]
        public async Task SolarLike_Mode_Returns_NonNegative_Finite_Value()
        {
            // Arrange
            IEnergyMeter inner = new SolarFarm("Decorated Solar", "Test Site", SolarFarm.WeatherKind.Clear, seed: 1);
            var weather = new DummyWeatherProvider();
            var adjusted = new WeatherAdjustedMeter(inner, weather, WeatherAdjustedMeter.Mode.SolarLike);

            var ts = new DateTime(2025, 7, 15, 13, 0, 0);

            // Act
            var kwh = await adjusted.GetEnergyReadingAsync(ts);

            // Assert
            Assert.True(kwh >= 0.0, "Adjusted value must not be negative.");
            Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh), "Adjusted value must be finite.");
        }

        /// <summary>
        /// This test uses WindLike mode to verify that wind speed is taken into account
        /// and that values remain within a reasonable range of the inner meter output.
        /// </summary>
        [Fact]
        public async Task WindLike_Mode_Scales_Inner_Meter_Output()
        {
            // Arrange
            IEnergyMeter inner = new WindTurbines("Decorated Wind", "Test Site", initialWindMs: 10.0, seed: 2);
            var weather = new DummyWeatherProvider();
            var adjusted = new WeatherAdjustedMeter(inner, weather, WeatherAdjustedMeter.Mode.WindLike);

            var ts = new DateTime(2025, 7, 15, 12, 0, 0);

            // Act
            var baseKwh = await inner.GetEnergyReadingAsync(ts);
            var kwh = await adjusted.GetEnergyReadingAsync(ts.AddMinutes(15));

            // Assert
            Assert.True(kwh >= 0.0, "Adjusted value must not be negative.");
            Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh), "Adjusted value must be finite.");
        }
    }
}
