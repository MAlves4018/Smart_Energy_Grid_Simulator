using System;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Shared;
using Xunit;

namespace TestEnergyMeterSimulation.Meters
{
    /// <summary>
    /// Unit tests for the WindTurbines production model.
    /// These tests validate identity, theoretical constants, invariants, wind clamping
    /// and the catastrophe switch behavior.
    /// </summary>
    public class WindTurbinesTests
    {
        /// <summary>
        /// This test verifies that a WindTurbines instance is a Producer and preserves its identity.
        /// </summary>
        [Fact]
        public void Create_WindTurbines_HasProducerType_And_PreservesIdentity()
        {
            // Arrange & Act
            var wind = new WindTurbines("Wind Farm", "Hill Ridge", initialWindMs: 5.0, seed: 3);

            // Assert
            Assert.NotNull(wind);
            Assert.Equal(MeterType.Producer, wind.Type);
            Assert.Equal("Wind Farm", wind.Name);
            Assert.Equal("Hill Ridge", wind.Location);
        }

        /// <summary>
        /// This test validates that TheoreticalMaxPerInterval matches the documented formula:
        /// 3 MW * 0.25 h = 750 kWh per 15-minute interval.
        /// </summary>
        [Fact]
        public void TheoreticalMaxPerInterval_Matches_Design_Formula()
        {
            // Arrange
            const double expected = 3_000.0 * 0.25;

            // Act
            var max = WindTurbines.TheoreticalMaxPerInterval;

            // Assert
            Assert.Equal(expected, max, 6);
        }

        /// <summary>
        /// This test verifies that the constructor clamps the initial wind speed
        /// to the [0, 25] m/s range.
        /// </summary>
        [Fact]
        public void Constructor_Clamps_InitialWind_Speed()
        {
            // Arrange & Act
            var negative = new WindTurbines("Negative Wind", "Test", initialWindMs: -5.0, seed: 1);
            var tooHigh  = new WindTurbines("Too High Wind", "Test", initialWindMs: 40.0, seed: 2);
            var normal   = new WindTurbines("Normal Wind", "Test", initialWindMs: 10.0, seed: 3);

            // Assert
            Assert.InRange(negative.CurrentWindMs, 0.0, 25.0);
            Assert.InRange(tooHigh.CurrentWindMs, 0.0, 25.0);
            Assert.InRange(normal.CurrentWindMs, 0.0, 25.0);
        }

        /// <summary>
        /// This test samples several consecutive ticks and verifies that the per-interval
        /// production is always non-negative and never exceeds the theoretical maximum
        /// (with a small guard margin).
        /// It also checks that the internal wind speed stays within [0, 25] m/s.
        /// </summary>
        [Fact]
        public async Task Production_Is_NonNegative_And_Bounded_And_Wind_Stays_Clamped()
        {
            // Arrange
            var wind = new WindTurbines("Wind Farm", "Hill Ridge", initialWindMs: 8.0, seed: 5);
            var start = new DateTime(2025, 10, 5, 0, 0, 0);
            const int samples = 200;
            var maxPerInterval = WindTurbines.TheoreticalMaxPerInterval;
            var hardCap = maxPerInterval * 1.05; // small tolerance above theoretical max

            // Act & Assert
            var ts = start;
            for (var i = 0; i < samples; i++)
            {
                var kwh = await wind.GetEnergyReadingAsync(ts);

                Assert.True(kwh >= 0.0, "WindTurbines must never produce negative energy.");
                Assert.True(kwh <= hardCap,
                    "WindTurbines should never exceed its theoretical maximum by more than a small margin.");
                Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh),
                    "WindTurbines must always produce finite values.");

                // Internal wind speed must remain within [0, 25] m/s due to clamping
                Assert.InRange(wind.CurrentWindMs, 0.0, 25.0);

                ts = ts.AddMinutes(15);
            }
        }

        /// <summary>
        /// This test verifies that when catastrophe mode is forced on,
        /// all subsequent calls to GetEnergyReadingAsync return zero.
        /// </summary>
        [Fact]
        public async Task Catastrophe_Mode_Forces_Zero_Production()
        {
            // Arrange
            var wind = new WindTurbines("Wind Farm", "Storm Region", initialWindMs: 10.0, seed: 9);
            var ts = new DateTime(2025, 10, 5, 12, 0, 0);

            // Act - normal behavior first
            var normal = await wind.GetEnergyReadingAsync(ts);
            Assert.True(normal >= 0.0, "Normal production must be non-negative.");

            // Enable catastrophe and test again
            wind.ForceCatastofreOn();
            var afterCatastrophe1 = await wind.GetEnergyReadingAsync(ts.AddMinutes(15));
            var afterCatastrophe2 = await wind.GetEnergyReadingAsync(ts.AddMinutes(30));

            // Assert
            Assert.Equal(0.0, afterCatastrophe1, 3);
            Assert.Equal(0.0, afterCatastrophe2, 3);
        }

        /// <summary>
        /// This test toggles catastrophe mode on and off to exercise both branches
        /// of the internal flag. After turning catastrophe off, the turbine farm
        /// is allowed to produce again (although zero is still a valid value if
        /// wind conditions map to a non-producing band).
        /// </summary>
        [Fact]
        public async Task Catastrophe_Mode_Can_Be_Turned_Off_Safely()
        {
            // Arrange
            var wind = new WindTurbines("Wind Farm", "Recovery Region", initialWindMs: 6.0, seed: 10);
            var ts = new DateTime(2025, 10, 5, 10, 0, 0);

            // Act
            wind.ForceCatastofreOn();
            var duringCatastrophe = await wind.GetEnergyReadingAsync(ts);
            wind.ForceCatastofreOff();
            var afterRecovery = await wind.GetEnergyReadingAsync(ts.AddMinutes(15));

            // Assert
            Assert.Equal(0.0, duringCatastrophe, 3);
            // After turning catastrophe off, output must at least satisfy basic invariants
            Assert.True(afterRecovery >= 0.0, "Post-recovery production must not be negative.");
            Assert.True(afterRecovery <= WindTurbines.TheoreticalMaxPerInterval * 1.05,
                "Post-recovery production must not exceed theoretical maximum by more than a small margin.");
            Assert.False(double.IsNaN(afterRecovery) || double.IsInfinity(afterRecovery),
                "Post-recovery production must be finite.");
        }
    }
}
