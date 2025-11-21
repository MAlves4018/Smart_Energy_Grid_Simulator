using System;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Shared;
using Xunit;

namespace TestEnergyMeterSimulation.Meters
{
    /// <summary>
    /// Unit tests for the SolarFarm production model.
    /// These tests cover identity, theoretical constants, weather effects,
    /// seasonal scaling and core invariants (including edge cases).
    /// </summary>
    public class SolarFarmTests
    {
        /// <summary>
        /// This test verifies that a newly created SolarFarm is not null, has Producer type
        /// and preserves the name and location passed to the constructor.
        /// </summary>
        [Fact]
        public void Create_SolarFarm_HasProducerType_And_PreservesIdentity()
        {
            // Arrange & Act
            var solar = new SolarFarm("Solar (Clear)", "PV Valley", SolarFarm.WeatherKind.Clear, seed: 123);

            // Assert
            Assert.NotNull(solar);
            Assert.Equal(MeterType.Producer, solar.Type);
            Assert.Equal("Solar (Clear)", solar.Name);
            Assert.Equal("PV Valley", solar.Location);
        }

        /// <summary>
        /// This test validates that TheoreticalMaxPerInterval matches the documented capacity:
        /// 5 MW * 0.25 h = 1250 kWh per 15-minute interval.
        /// </summary>
        [Fact]
        public void TheoreticalMaxPerInterval_Matches_Design_Formula()
        {
            // Arrange
            const double expected = 5_000.0 * 0.25;

            // Act
            var max = SolarFarm.TheoreticalMaxPerInterval;

            // Assert
            Assert.Equal(expected, max, 6);
        }

        /// <summary>
        /// This parameterized test checks that, at midday in summer, the SolarFarm output
        /// stays inside the documented efficiency ranges for each weather condition.
        /// It also verifies that the output never exceeds the theoretical maximum (with jitter margin).
        /// </summary>
        [Theory]
        [InlineData(SolarFarm.WeatherKind.Clear,        0.96, 1.04)]
        [InlineData(SolarFarm.WeatherKind.PartlyCloudy, 0.60, 0.80)]
        [InlineData(SolarFarm.WeatherKind.Overcast,     0.20, 0.30)]
        public async Task Midday_Summer_Output_Respects_Weather_Range(
            SolarFarm.WeatherKind weather, double minEff, double maxEff)
        {
            // Arrange
            var solar = new SolarFarm($"Solar ({weather})", "PV Valley", weather, seed: 42);
            // July 15, 2025 (summer), 13:00 is the peak of the bell-shaped curve
            var ts = new DateTime(2025, 7, 15, 13, 0, 0);
            var theoretical = SolarFarm.TheoreticalMaxPerInterval;
            var min = theoretical * minEff * 1.00; // season = 1 in summer
            var max = theoretical * maxEff * 1.00;

            // Act
            var kwh = await solar.GetEnergyReadingAsync(ts);

            // Assert
            Assert.InRange(kwh, min, max);
            Assert.True(kwh <= theoretical * 1.05, "Output must not exceed the theoretical cap plus jitter margin.");
        }

        /// <summary>
        /// This test verifies that all night hours and the exact boundary times of the daylight window
        /// return zero energy, according to the SolarFarm daylight model.
        /// </summary>
        [Fact]
        public async Task Night_And_EdgeTimes_Return_Zero()
        {
            // Arrange
            var solar = new SolarFarm("Solar (Clear)", "PV Valley", SolarFarm.WeatherKind.Clear, seed: 7);

            // Night times (definitely no sun)
            var night1 = new DateTime(2025, 7, 15, 2, 0, 0);
            var night2 = new DateTime(2025, 7, 15, 23, 45, 0);

            // Exact daylight boundaries in the model: t <= 06:00 => 0, t >= 20:00 => 0
            var atSunrise = new DateTime(2025, 7, 15, 6, 0, 0);
            var atSunset  = new DateTime(2025, 7, 15, 20, 0, 0);

            // Assert
            Assert.Equal(0.0, await solar.GetEnergyReadingAsync(night1), 3);
            Assert.Equal(0.0, await solar.GetEnergyReadingAsync(night2), 3);
            Assert.Equal(0.0, await solar.GetEnergyReadingAsync(atSunrise), 3);
            Assert.Equal(0.0, await solar.GetEnergyReadingAsync(atSunset), 3);
        }

        /// <summary>
        /// This test compares summer and winter midday production and confirms that
        /// the winter value is roughly 60% of the summer value, within a safe tolerance
        /// that accounts for jitter.
        /// </summary>
        [Fact]
        public async Task Winter_Reduction_Applies_At_Midday()
        {
            // Arrange
            var solar = new SolarFarm("Solar (Clear)", "PV Valley", SolarFarm.WeatherKind.Clear, seed: 99);

            var summer = new DateTime(2025, 7, 15, 13, 0, 0);
            var winter = new DateTime(2025, 1, 15, 13, 0, 0);

            // Act
            var summerKwh = await solar.GetEnergyReadingAsync(summer);
            var winterKwh = await solar.GetEnergyReadingAsync(winter);

            // Assert
            var ratio = (winterKwh <= 0) ? 0 : winterKwh / summerKwh;
            Assert.InRange(ratio, 0.50, 0.70);
        }

        /// <summary>
        /// This test samples several timestamps during the day and verifies the main invariants:
        /// - Output is never negative.
        /// - Output never exceeds the theoretical maximum by more than a small jitter margin.
        /// </summary>
        [Fact]
        public async Task Output_Is_NonNegative_And_Bounded()
        {
            // Arrange
            var solar = new SolarFarm("Solar (Partly)", "PV Valley", SolarFarm.WeatherKind.PartlyCloudy, seed: 1234);
            var checkpoints = new[]
            {
                new DateTime(2025, 7, 15, 5, 45, 0),  // night → 0
                new DateTime(2025, 7, 15, 9,  0, 0),  // morning
                new DateTime(2025, 7, 15, 13, 0, 0),  // peak
                new DateTime(2025, 7, 15, 18, 0, 0),  // afternoon
                new DateTime(2025, 7, 15, 20, 0, 0),  // boundary → 0
            };

            var cap = SolarFarm.TheoreticalMaxPerInterval;

            // Act & Assert
            foreach (var ts in checkpoints)
            {
                var kwh = await solar.GetEnergyReadingAsync(ts);
                Assert.True(kwh >= 0.0, $"Negative energy at {ts:o}");
                Assert.True(kwh <= cap * 1.05, $"Energy exceeds theoretical cap at {ts:o}");
            }
        }

        /// <summary>
        /// This test forces an invalid WeatherKind enum value to ensure that
        /// the default branch in WeatherEfficiency does not produce invalid values
        /// and still respects the overall theoretical bounds.
        /// </summary>
        [Fact]
        public async Task Invalid_WeatherKind_Falls_Back_To_Safe_Default()
        {
            // Arrange
            var invalidWeather = (SolarFarm.WeatherKind)999;
            var solar = new SolarFarm("Solar (InvalidWeather)", "PV Valley", invalidWeather, seed: 321);
            var ts = new DateTime(2025, 7, 15, 13, 0, 0); // summer midday
            var cap = SolarFarm.TheoreticalMaxPerInterval;

            // Act
            var kwh = await solar.GetEnergyReadingAsync(ts);

            // Assert
            Assert.True(kwh >= 0.0, "Energy must not be negative even with invalid weather enum.");
            Assert.True(kwh <= cap * 1.05, "Energy must not exceed theoretical cap plus small jitter margin.");
        }
    }
}
