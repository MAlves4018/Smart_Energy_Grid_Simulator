using System;
using System.Linq;
using Energy_Meter_Simulation.Domain.Time;
using Xunit;

namespace TestEnergyMeterSimulation.Time
{
    /// <summary>
    /// Unit tests for the SimulationClock static utility.
    /// These tests validate tick generation, alignment and index mapping.
    /// </summary>
    public class SimulationClockTests
    {
        /// <summary>
        /// This test ensures that GenerateDayStamps returns exactly 96 timestamps
        /// spaced by 15 minutes from 00:00 to 23:45.
        /// </summary>
        [Fact]
        public void GenerateDayStamps_Returns_96_Aligned_Timestamps()
        {
            // Arrange
            var dayStart = new DateTime(2025, 7, 15);

            // Act
            var stamps = SimulationClock.GenerateDayStamps(dayStart);

            // Assert
            Assert.Equal(SimulationClock.MaxTicks, stamps.Count);
            Assert.Equal(dayStart, stamps[0]);
            Assert.Equal(dayStart.AddMinutes(15 * (SimulationClock.MaxTicks - 1)), stamps[^1]);
            for (var i = 1; i < stamps.Count; i++)
            {
                var diff = stamps[i] - stamps[i - 1];
                Assert.Equal(15, diff.TotalMinutes);
            }
        }

        /// <summary>
        /// This test verifies that TimestampToIndex and IsAlignedToDay behave
        /// correctly for aligned timestamps, and reject misaligned ones.
        /// </summary>
        [Fact]
        public void TimestampToIndex_And_IsAlignedToDay_Work_For_Aligned_Timestamps()
        {
            // Arrange
            var dayStart = new DateTime(2025, 7, 15);
            var aligned = new DateTime(2025, 7, 15, 14, 30, 0);
            var misaligned = new DateTime(2025, 7, 15, 14, 37, 0);

            // Act
            var index = SimulationClock.TimestampToIndex(dayStart, aligned);
            var isAligned = SimulationClock.IsAlignedToDay(dayStart, aligned);
            var isMisaligned = SimulationClock.IsAlignedToDay(dayStart, misaligned);

            // Assert
            Assert.True(isAligned);
            Assert.False(isMisaligned);
            Assert.Equal(14 * 4 + 2, index); // 14h * 4 ticks per hour + 2 ticks (30 min)
        }
    }
}
