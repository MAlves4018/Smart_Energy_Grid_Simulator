using System;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Time;
using Shared;
using Xunit;

namespace TestEnergyMeterSimulation.Meters
{
    /// <summary>
    /// Unit tests for the IndustrialFurnace load model.
    /// These tests validate identity, theoretical limits, forced-processing mode,
    /// full-day behavior and numeric invariants.
    /// </summary>
    public class IndustrialFurnaceTests
    {
        /// <summary>
        /// This test verifies that IndustrialFurnace is a Consumer and preserves identity.
        /// </summary>
        [Fact]
        public void Create_IndustrialFurnace_HasConsumerType_And_PreservesIdentity()
        {
            // Arrange & Act
            var furnace = new IndustrialFurnace("Steel Furnace #1", "Plant A");

            // Assert
            Assert.NotNull(furnace);
            Assert.Equal(MeterType.Consumer, furnace.Type);
            Assert.Equal("Steel Furnace #1", furnace.Name);
            Assert.Equal("Plant A", furnace.Location);
        }

        /// <summary>
        /// This test validates that TheoreticalMaxPerInterval matches the design constants
        /// (BaseLoadKwh * (1 + VariationPct) = 15000 * 1.05).
        /// </summary>
        [Fact]
        public void TheoreticalMaxPerInterval_Matches_Design_Formula()
        {
            // Arrange
            const double expected = 15_000 * 1.05;

            // Act
            var max = IndustrialFurnace.TheoreticalMaxPerInterval;

            // Assert
            Assert.Equal(expected, max, 6);
        }

        /// <summary>
        /// This test forces the furnace into Processing mode and checks that the energy
        /// output is close to the base load, within a small variation window and below
        /// the theoretical maximum.
        /// </summary>
        [Fact]
        public async Task ForcedProcessing_Produces_High_Load_Near_BaseLoad()
        {
            // Arrange
            var furnace = new IndustrialFurnace("Steel Furnace Forced", "Plant A");
            furnace.ForceProcessingOn();

            var timestamp = new DateTime(2025, 7, 16, 12, 0, 0);

            // Base load can be derived from the theoretical max (max = base * 1.05)
            var theoreticalMax = IndustrialFurnace.TheoreticalMaxPerInterval;
            var baseLoad = theoreticalMax / 1.05;

            var minExpected = baseLoad * 0.95; // allow for ±5% jitter
            var maxExpected = theoreticalMax;

            // Act
            var kwh = await furnace.GetEnergyReadingAsync(timestamp);

            // Assert
            Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh),
                "Forced processing output must be a finite value.");
            Assert.InRange(kwh, minExpected, maxExpected);
        }

        /// <summary>
        /// This test keeps the furnace in forced processing mode across multiple timestamps
        /// to exercise the branch that extends the processing window (_phaseEnd <= timestamp).
        /// It validates that all outputs remain finite and within bounds.
        /// </summary>
        [Fact]
        public async Task ForcedProcessing_Window_Is_Extended_And_Stays_Bounded()
        {
            // Arrange
            var furnace = new IndustrialFurnace("Steel Furnace Forced", "Plant B");
            furnace.ForceProcessingOn();

            var start = new DateTime(2025, 7, 16, 8, 0, 0);
            var theoreticalMax = IndustrialFurnace.TheoreticalMaxPerInterval;

            // Act & Assert
            var ts = start;
            for (var i = 0; i < 10; i++)
            {
                var kwh = await furnace.GetEnergyReadingAsync(ts);

                Assert.True(kwh >= 0.0, "Forced processing must not produce negative energy.");
                Assert.True(kwh <= theoreticalMax,
                    "Forced processing must not exceed the theoretical maximum.");
                Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh),
                    "Forced processing must produce finite values.");

                ts = ts.AddMinutes(30); // ensure _phaseEnd is updated several times
            }
        }

        /// <summary>
        /// This test simulates a full working day and ensures that the total consumption
        /// is strictly positive and each interval stays within [0, TheoreticalMaxPerInterval].
        /// </summary>
        [Fact]
        public async Task Full_Day_Consumption_Is_Positive_And_Bounded()
        {
            // Arrange
            var date = new DateTime(2025, 7, 16);
            var furnace = new IndustrialFurnace("Steel Furnace #1", "Plant A");
            var theoreticalMax = IndustrialFurnace.TheoreticalMaxPerInterval;

            // Act
            var total = 0.0;
            foreach (var ts in SimulationClock.GenerateDayStamps(date))
            {
                var kwh = await furnace.GetEnergyReadingAsync(ts);

                // Per-interval invariants
                Assert.True(kwh >= 0.0, "IndustrialFurnace consumption must not be negative.");
                Assert.True(kwh <= theoreticalMax,
                    "IndustrialFurnace consumption must stay below the theoretical maximum.");
                Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh),
                    "IndustrialFurnace consumption must be finite.");

                total += kwh;
            }

            // Assert
            Assert.True(total > 0.0, "Full-day consumption must be strictly positive.");
        }

        /// <summary>
        /// This test samples a subset of timestamps and checks that values are finite and
        /// non-negative when the furnace is in normal (non-forced) mode.
        /// </summary>
        [Fact]
        public async Task PerInterval_Consumption_Is_Finite_And_NonNegative_In_Normal_Mode()
        {
            // Arrange
            var date = new DateTime(2025, 7, 16);
            var furnace = new IndustrialFurnace("Steel Furnace #2", "Plant B");

            // Act & Assert
            foreach (var ts in SimulationClock.GenerateDayStamps(date))
            {
                var kwh = await furnace.GetEnergyReadingAsync(ts);
                Assert.True(kwh >= 0.0, "IndustrialFurnace consumption must not be negative.");
                Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh),
                    "IndustrialFurnace consumption must be finite.");
            }
        }
    }
}
