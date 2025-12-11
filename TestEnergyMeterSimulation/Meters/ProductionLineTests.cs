using System;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Time;
using Shared;
using Xunit;

namespace TestEnergyMeterSimulation.Meters
{
    /// <summary>
    /// Unit tests for the ProductionLine load model.
    /// These tests check identity, theoretical limits, full-day behavior,
    /// and numeric invariants across different shifts.
    /// </summary>
    public class ProductionLineTests
    {
        /// <summary>
        /// This test verifies that ProductionLine is a Consumer and preserves identity details.
        /// </summary>
        [Fact]
        public void Create_ProductionLine_HasConsumerType_And_PreservesIdentity()
        {
            // Arrange & Act
            var line = new ProductionLine("Assembly Line #1", "Factory X");

            // Assert
            Assert.NotNull(line);
            Assert.Equal(MeterType.Consumer, line.Type);
            Assert.Equal("Assembly Line #1", line.Name);
            Assert.Equal("Factory X", line.Location);
        }

        /// <summary>
        /// This test validates that TheoreticalMaxPerInterval matches the documented formula:
        /// BaseLoadKwh * SpikeMaxMultiplier = 3000 * 1.30.
        /// </summary>
        [Fact]
        public void TheoreticalMaxPerInterval_Matches_Design_Formula()
        {
            // Arrange
            const double expected = 3_000 * 1.30;

            // Act
            var max = ProductionLine.TheoreticalMaxPerInterval;

            // Assert
            Assert.Equal(expected, max, 6);
        }

        /// <summary>
        /// This test simulates a full working day and verifies that the total energy
        /// consumption is strictly positive and that each per-interval value is
        /// non-negative, finite and bounded.
        /// </summary>
        [Fact]
        public async Task Full_Day_Consumption_Is_Positive_And_PerInterval_Bounded()
        {
            // Arrange
            var date = new DateTime(2025, 7, 17);
            var line = new ProductionLine("Assembly Line #1", "Factory X");
            var theoreticalMax = ProductionLine.TheoreticalMaxPerInterval;

            // We allow a small margin above the theoretical max to account for
            // the ±3% noise applied on top of the spike multiplier.
            var hardCap = theoreticalMax * 1.05;

            // Act
            var total = 0.0;
            foreach (var ts in SimulationClock.GenerateDayStamps(date))
            {
                var kwh = await line.GetEnergyReadingAsync(ts);

                // Per-interval invariants
                Assert.True(kwh >= 0.0, "ProductionLine consumption must not be negative.");
                Assert.True(kwh <= hardCap,
                    "ProductionLine consumption must not significantly exceed the theoretical maximum plus noise.");
                Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh),
                    "ProductionLine consumption must be finite.");

                total += kwh;
            }

            // Assert
            Assert.True(total > 0.0, "Full-day consumption must be strictly positive.");
        }

        /// <summary>
        /// This test samples day, evening and night hours to ensure that the model
        /// remains numerically stable across all shift multipliers.
        /// </summary>
        [Fact]
        public async Task PerInterval_Consumption_Is_Finite_Across_All_Shifts()
        {
            // Arrange
            var line = new ProductionLine("Assembly Line #2", "Factory Y");
            var date = new DateTime(2025, 7, 17);

            // Choose representative hours for each shift:
            // Day:     07:00
            // Evening: 15:00
            // Night:   23:00
            var checkpoints = new[]
            {
                date.AddHours(7),
                date.AddHours(15),
                date.AddHours(23)
            };

            // Act & Assert
            foreach (var ts in checkpoints)
            {
                // Sample a few consecutive ticks for each checkpoint
                var current = ts;
                for (var i = 0; i < 8; i++)
                {
                    var kwh = await line.GetEnergyReadingAsync(current);
                    Assert.True(kwh >= 0.0, "ProductionLine consumption must not be negative.");
                    Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh),
                        "ProductionLine consumption must be finite.");

                    current = current.AddMinutes(15);
                }
            }
        }
    }
}
