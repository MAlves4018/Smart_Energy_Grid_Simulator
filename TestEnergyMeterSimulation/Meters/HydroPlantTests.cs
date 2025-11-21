using System;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Domain.Time;
using Shared;
using Xunit;

namespace TestEnergyMeterSimulation.Meters
{
    /// <summary>
    /// Unit tests for the HydroPlant production model.
    /// These tests cover identity, theoretical constants, seasonal scaling,
    /// daily energy bounds and per-interval invariants.
    /// </summary>
    public class HydroPlantTests
    {
        /// <summary>
        /// This test verifies that the HydroPlant reports Producer type
        /// and preserves identity data from the constructor.
        /// </summary>
        [Fact]
        public void Create_HydroPlant_HasProducerType_And_PreservesIdentity()
        {
            // Arrange & Act
            var hydro = new HydroPlant("Hydro (River A)", "River A", seed: 7);

            // Assert
            Assert.NotNull(hydro);
            Assert.Equal(MeterType.Producer, hydro.Type);
            Assert.Equal("Hydro (River A)", hydro.Name);
            Assert.Equal("River A", hydro.Location);
        }

        /// <summary>
        /// This test validates that TheoreticalMaxPerInterval matches the design formula:
        /// BaseKwhPerInterval * SpringMultiplier * (1 + NoisePct) = 400 * 1.20 * 1.02.
        /// </summary>
        [Fact]
        public void TheoreticalMaxPerInterval_Matches_Design_Formula()
        {
            // Arrange
            const double expected = 400.0 * 1.20 * 1.02;

            // Act
            var max = HydroPlant.TheoreticalMaxPerInterval;

            // Assert
            Assert.Equal(expected, max, 6);
        }

        /// <summary>
        /// This test simulates one full day in each season (spring, summer, autumn, winter)
        /// and verifies that the total daily production follows the documented order:
        /// Spring &gt; Summer &gt; Autumn &gt; Winter.
        /// </summary>
        [Fact]
        public async Task Seasonal_Totals_Follow_Documented_Order()
        {
            // Arrange
            var seed = 7;
            var spring = new HydroPlant("Hydro (Spring)", "River", seed);
            var summer = new HydroPlant("Hydro (Summer)", "River", seed);
            var autumn = new HydroPlant("Hydro (Autumn)", "River", seed);
            var winter = new HydroPlant("Hydro (Winter)", "River", seed);

            var springDate = new DateTime(2025, 4, 15);
            var summerDate = new DateTime(2025, 7, 15);
            var autumnDate = new DateTime(2025, 10, 15);
            var winterDate = new DateTime(2025, 1, 15);

            // Act
            var springTotal = await SumDayAsync(spring, springDate);
            var summerTotal = await SumDayAsync(summer, summerDate);
            var autumnTotal = await SumDayAsync(autumn, autumnDate);
            var winterTotal = await SumDayAsync(winter, winterDate);

            // Assert
            Assert.True(springTotal > summerTotal, "Spring should produce more than Summer.");
            Assert.True(summerTotal > autumnTotal, "Summer should produce more than Autumn.");
            Assert.True(autumnTotal > winterTotal, "Autumn should produce more than Winter.");
        }

        /// <summary>
        /// This test checks that the daily production stays within the theoretical bounds
        /// derived from the base energy, seasonal multipliers and noise percentage.
        /// </summary>
        [Fact]
        public async Task Daily_Production_Stays_Within_Theoretical_Bounds()
        {
            // Arrange
            var plant = new HydroPlant("Hydro (Summer)", "River", seed: 5);
            var date = new DateTime(2025, 7, 15); // Summer

            const double basePerInterval = 400.0;
            const double maxMultiplier = 1.20;   // spring max
            const double minMultiplier = 0.60;   // winter min
            const double noisePct = 0.02;        // ±2%

            var minPerInterval = basePerInterval * minMultiplier * (1.0 - noisePct);
            var maxPerInterval = basePerInterval * maxMultiplier * (1.0 + noisePct);

            var minPerDay = minPerInterval * SimulationClock.MaxTicks;
            var maxPerDay = maxPerInterval * SimulationClock.MaxTicks;

            // Act
            var total = await SumDayAsync(plant, date);

            // Assert
            Assert.InRange(total, minPerDay, maxPerDay);
        }

        /// <summary>
        /// This test compares per-interval production at the same time of day
        /// across the four seasons and validates the seasonal order on a single tick.
        /// </summary>
        [Fact]
        public async Task PerInterval_Seasonal_Order_Is_Respected()
        {
            // Arrange
            var seed = 11;
            var hour = 10;
            var spring = new HydroPlant("Hydro (Spring)", "River", seed);
            var summer = new HydroPlant("Hydro (Summer)", "River", seed);
            var autumn = new HydroPlant("Hydro (Autumn)", "River", seed);
            var winter = new HydroPlant("Hydro (Winter)", "River", seed);

            var springTs = new DateTime(2025, 4, 15, hour, 0, 0);
            var summerTs = new DateTime(2025, 7, 15, hour, 0, 0);
            var autumnTs = new DateTime(2025, 10, 15, hour, 0, 0);
            var winterTs = new DateTime(2025, 1, 15, hour, 0, 0);

            // Act
            var springKwh = await spring.GetEnergyReadingAsync(springTs);
            var summerKwh = await summer.GetEnergyReadingAsync(summerTs);
            var autumnKwh = await autumn.GetEnergyReadingAsync(autumnTs);
            var winterKwh = await winter.GetEnergyReadingAsync(winterTs);

            // Assert (allowing for ±2% jitter, but order should still hold)
            Assert.True(springKwh > summerKwh, "Spring tick should produce more than Summer tick.");
            Assert.True(summerKwh > autumnKwh, "Summer tick should produce more than Autumn tick.");
            Assert.True(autumnKwh > winterKwh, "Autumn tick should produce more than Winter tick.");
        }

        /// <summary>
        /// This test runs one full day for each season and checks strict per-interval
        /// invariants: non-negative, finite and not above the theoretical maximum.
        /// </summary>
        [Fact]
        public async Task PerInterval_Invariants_Hold_For_All_Seasons()
        {
            // Arrange
            var seasons = new (HydroPlant Plant, DateTime Date)[]
            {
                (new HydroPlant("Hydro (Spring)", "River", seed: 21), new DateTime(2025, 4, 15)),
                (new HydroPlant("Hydro (Summer)", "River", seed: 22), new DateTime(2025, 7, 15)),
                (new HydroPlant("Hydro (Autumn)", "River", seed: 23), new DateTime(2025, 10, 15)),
                (new HydroPlant("Hydro (Winter)", "River", seed: 24), new DateTime(2025, 1, 15)),
            };

            var maxPerInterval = HydroPlant.TheoreticalMaxPerInterval;

            // Act & Assert
            foreach (var (plant, date) in seasons)
            {
                foreach (var ts in SimulationClock.GenerateDayStamps(date))
                {
                    var kwh = await plant.GetEnergyReadingAsync(ts);
                    Assert.True(kwh >= 0.0, "Per-interval production must never be negative.");
                    Assert.True(kwh <= maxPerInterval,
                        "Per-interval production must not exceed the theoretical maximum.");
                    Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh),
                        "Per-interval production must be finite.");
                }
            }
        }

        /// <summary>
        /// Helper method that sums one full simulated day of production.
        /// </summary>
        private static async Task<double> SumDayAsync(HydroPlant plant, DateTime date)
        {
            var total = 0.0;
            foreach (var ts in SimulationClock.GenerateDayStamps(date))
            {
                var kwh = await plant.GetEnergyReadingAsync(ts);
                Assert.True(kwh >= 0.0, "Per-interval production must never be negative.");
                Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh), "Per-interval production must be finite.");
                total += kwh;
            }

            return total;
        }
    }
}
