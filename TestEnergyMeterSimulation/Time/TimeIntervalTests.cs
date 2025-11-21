using System;
using Energy_Meter_Simulation.Domain.Time;
using Xunit;

namespace TestEnergyMeterSimulation.Time
{
    /// <summary>
    /// Unit tests for the TimeInterval record.
    /// These tests check end-time calculation and default energy value.
    /// </summary>
    public class TimeIntervalTests
    {
        /// <summary>
        /// This test verifies that the End property is exactly 15 minutes after Start.
        /// </summary>
        [Fact]
        public void End_Is_15_Minutes_After_Start()
        {
            // Arrange
            var start = new DateTime(2025, 7, 15, 10, 30, 0);
            var interval = new TimeInterval(start, 12.34);

            // Act
            var end = interval.End;

            // Assert
            Assert.Equal(start.AddMinutes(15), end);
        }

        /// <summary>
        /// This test verifies that the default EnergyKwh value is zero when omitted.
        /// </summary>
        [Fact]
        public void Default_EnergyKwh_Is_Zero()
        {
            // Arrange
            var start = new DateTime(2025, 7, 15, 10, 30, 0);
            var interval = new TimeInterval(start);

            // Assert
            Assert.Equal(0.0, interval.EnergyKwh, 3);
        }
    }
}
