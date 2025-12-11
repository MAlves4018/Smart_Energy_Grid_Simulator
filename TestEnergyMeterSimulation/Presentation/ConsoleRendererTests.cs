using System;
using System.IO;
using Energy_Meter_Simulation.Engine;
using Energy_Meter_Simulation.Engine.Scenarios;
using Energy_Meter_Simulation.Presentation;
using Xunit;

namespace TestEnergyMeterSimulation.Presentation
{
    /// <summary>
    /// Unit tests for the ConsoleRenderer.
    /// These tests capture console output to ensure that rendering
    /// methods produce non-empty output without throwing exceptions.
    /// </summary>
    public class ConsoleRendererTests
    {
        /// <summary>
        /// This test runs a SummerDayScenario and calls PrintHeader, PrintFrame
        /// and PrintDailySummary while capturing Console output.
        /// </summary>
        [Fact]
        public void ConsoleRenderer_Prints_Header_Frame_And_Summary()
        {
            // Arrange
            var scenario = new SummerDayScenario();
            var result = scenario.Run();
            var frameTs = result.Start.AddHours(12); // midday frame

            using var sw = new StringWriter();
            var originalOut = Console.Out;
            Console.SetOut(sw);

            try
            {
                // Act
                ConsoleRenderer.PrintHeader(result.Name, result.Start, frameTs);
                ConsoleRenderer.PrintFrame(result, frameTs);
                ConsoleRenderer.PrintDailySummary(result);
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
