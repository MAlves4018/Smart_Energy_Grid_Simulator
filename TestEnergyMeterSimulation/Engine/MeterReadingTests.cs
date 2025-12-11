using System;
using Energy_Meter_Simulation.Engine.Realtime;
using Shared;
using Xunit;

namespace TestEnergyMeterSimulation.Engine
{
    /// <summary>
    /// Unit tests for the MeterReading record struct.
    /// These tests verify property initialization and basic equality behavior.
    /// </summary>
    public class MeterReadingTests
    {
        /// <summary>
        /// This test verifies that the constructor correctly populates all properties.
        /// </summary>
        [Fact]
        public void Constructor_Sets_All_Properties()
        {
            // Arrange
            var ts = new DateTime(2025, 7, 15, 12, 0, 0);
            const string meterId = "M1";
            const string meterName = "Main Meter";
            const MeterType type = MeterType.Producer;
            const double kwh = 42.5;

            // Act
            var reading = new MeterReading(ts, meterId, meterName, type, kwh);

            // Assert
            Assert.Equal(ts, reading.Timestamp);
            Assert.Equal(meterId, reading.MeterId);
            Assert.Equal(meterName, reading.MeterName);
            Assert.Equal(type, reading.Type);
            Assert.Equal(kwh, reading.Kwh, 3);
        }

        /// <summary>
        /// This test verifies that two MeterReadings with the same data are equal.
        /// </summary>
        [Fact]
        public void Equal_Readings_Are_Recognized_As_Equal()
        {
            // Arrange
            var ts = new DateTime(2025, 7, 15, 12, 0, 0);
            var r1 = new MeterReading(ts, "M1", "Main Meter", MeterType.Consumer, 10.0);
            var r2 = new MeterReading(ts, "M1", "Main Meter", MeterType.Consumer, 10.0);

            // Assert
            Assert.Equal(r1, r2);
        }
    }
}
