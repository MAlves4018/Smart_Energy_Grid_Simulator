using System;
using Energy_Meter_Simulation.Domain.Weather;
using Xunit;

namespace TestEnergyMeterSimulation.Weather
{
    /// <summary>
    /// Unit tests for the StaticWeatherProvider.
    /// These tests verify deterministic behavior per timestamp and physical bounds.
    /// </summary>
    public class StaticWeatherProviderTests
    {
        /// <summary>
        /// This test verifies that calls with the same timestamp return identical
        /// cloud cover and wind speed values.
        /// </summary>
        [Fact]
        public void Same_Timestamp_Returns_Deterministic_Weather()
        {
            // Arrange
            var provider = new StaticWeatherProvider(seed: 123);
            var ts = new DateTime(2025, 7, 15, 12, 0, 0);

            // Act
            var c1 = provider.GetCloudCover(ts);
            var c2 = provider.GetCloudCover(ts);
            var w1 = provider.GetWindSpeed(ts);
            var w2 = provider.GetWindSpeed(ts);

            // Assert
            Assert.Equal(c1, c2);
            Assert.Equal(w1, w2);
        }

        /// <summary>
        /// This test samples all hours of a day and ensures that
        /// cloud cover stays in [0,1] and wind speed stays in [0,25].
        /// </summary>
        [Fact]
        public void Weather_Values_Stay_Within_Reasonable_Bounds()
        {
            // Arrange
            var provider = new StaticWeatherProvider(seed: 42);

            // Act & Assert
            for (var hour = 0; hour < 24; hour++)
            {
                var ts = new DateTime(2025, 7, 15, hour, 0, 0);
                var cloud = provider.GetCloudCover(ts);
                var wind = provider.GetWindSpeed(ts);

                Assert.InRange(cloud, 0.0, 1.0);
                Assert.InRange(wind, 0.0, 25.0);
            }
        }
    }
}
