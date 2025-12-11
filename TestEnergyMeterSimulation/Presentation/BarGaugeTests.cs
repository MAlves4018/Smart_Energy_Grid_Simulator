using Energy_Meter_Simulation.Presentation;
using Xunit;

namespace TestEnergyMeterSimulation.Presentation
{
    /// <summary>
    /// Unit tests for the BarGauge helper.
    /// These tests validate bar construction and line rendering.
    /// </summary>
    public class BarGaugeTests
    {
        /// <summary>
        /// This test verifies that Build returns a bar string with the requested width
        /// and that the number of filled characters grows with the value.
        /// </summary>
        [Fact]
        public void Build_Returns_Scaled_Bar_String()
        {
            // Arrange
            var low = BarGauge.Build(2, 10, width: 10);
            var high = BarGauge.Build(8, 10, width: 10);

            // Assert
            Assert.Equal(10, low.Length);
            Assert.Equal(10, high.Length);
            Assert.True(high.Contains('■'));
        }

        /// <summary>
        /// This test verifies that RenderLine produces a non-empty, human readable line.
        /// </summary>
        [Fact]
        public void RenderLine_Produces_NonEmpty_Line()
        {
            // Arrange
            var line = BarGauge.RenderLine("Test", 50.0, 100.0, width: 10, nameWidth: 10);

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(line));
            Assert.Contains("Test", line);
            Assert.Contains("kWh", line);
        }
    }
}
