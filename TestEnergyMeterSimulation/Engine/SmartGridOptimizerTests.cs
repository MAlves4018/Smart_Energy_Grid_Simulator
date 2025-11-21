using System;
using Energy_Meter_Simulation.Engine.Optimization;
using Xunit;

namespace TestEnergyMeterSimulation.Engine
{
    /// <summary>
    /// Unit tests for the SmartGridOptimizer.
    /// These tests validate the window selection logic over a surplus series.
    /// </summary>
    public class SmartGridOptimizerTests
    {
        /// <summary>
        /// This test uses a simple surplus sequence with a clearly best window
        /// and verifies that BestWindows selects exactly that window.
        /// </summary>
        [Fact]
        public void BestWindows_Finds_Expected_Top_Window()
        {
            // Arrange
            var surplus = new[]
            {
                -1.0, 2.0, 3.0, 4.0, -2.0, 5.0, 6.0, 1.0
            };
            var windowSize = 3;
            var windowsToPick = 1;

            // Act
            var result = SmartGridOptimizer.BestWindows(surplus, windowSize, windowsToPick);

            // Assert
            Assert.Single(result);
            var suggestion = result[0];
            Assert.Equal(5, suggestion.StartIndex);
            Assert.Equal(windowSize, suggestion.Length);
        }
    }
}
