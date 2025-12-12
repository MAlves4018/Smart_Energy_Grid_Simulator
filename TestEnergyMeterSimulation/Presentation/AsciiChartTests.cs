using System;
using System.Collections.Generic;
using System.IO;
using Energy_Meter_Simulation.Presentation.Charts;
using Xunit;

namespace TestEnergyMeterSimulation.Presentation
{
    /// <summary>
    /// Unit tests for the AsciiChart helper.
    /// These tests capture console output and ensure that a simple chart is rendered.
    /// </summary>
    [Collection("ConsoleTests")]
    public class AsciiChartTests
    {
        /// <summary>
        /// This test renders a small sequence of values and checks that
        /// the console output is non-empty.
        /// </summary>
        [Fact]
        public void RenderSeries_Produces_NonEmpty_Output()
        {
            // Arrange
            var timestamps = new List<DateTime>
            {
                new DateTime(2025, 7, 15, 0, 0, 0),
                new DateTime(2025, 7, 15, 0, 15, 0),
                new DateTime(2025, 7, 15, 0, 30, 0),
                new DateTime(2025, 7, 15, 0, 45, 0),
            };
            var series = new List<(string Name, IReadOnlyList<double> Values)>
            {
                ("TestSeries", new List<double> { 1, 2, 3, 2 })
            };

            using var sw = new StringWriter();
            var originalOut = Console.Out;
            Console.SetOut(sw);

            try
            {
                // Act
                AsciiChart.RenderSeries("Test Chart", timestamps, series, height: 4);
            }
            finally
            {
                Console.SetOut(originalOut);
            }

            var output = sw.ToString();

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(output));
        }
    }
}
