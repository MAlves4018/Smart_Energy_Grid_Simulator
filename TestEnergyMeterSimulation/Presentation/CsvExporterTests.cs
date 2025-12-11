using System;
using System.IO;
using System.Linq;
using Energy_Meter_Simulation.Engine.Scenarios;
using Energy_Meter_Simulation.Presentation;
using Xunit;

namespace TestEnergyMeterSimulation.Presentation
{
    /// <summary>
    /// Unit tests for the CsvExporter.
    /// These tests export a SummerDayScenario and validate the CSV structure.
    /// </summary>
    public class CsvExporterTests
    {
        /// <summary>
        /// This test runs a SummerDayScenario and exports the full day to CSV,
        /// then checks that the header is present and that there are data rows.
        /// </summary>
        [Fact]
        public void ExportScenarioDay_Produces_Header_And_Data_Rows()
        {
            // Arrange
            var scenario = new SummerDayScenario();
            var result = scenario.Run();

            // (Opcional mas recomendado) garantir que a pasta existe
            var root = Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!;
            var folder = Path.Combine(root.FullName, "Presentation", "CSVHistory");
            Directory.CreateDirectory(folder);

            // Act
            var path = CsvExporter.ExportScenarioDay(
                result,
                filePath: null,
                includeBarColumn: true,
                barWidth: 10);

            // Assert – agora usamos o ficheiro em disco
            Assert.False(string.IsNullOrWhiteSpace(path));
            Assert.True(File.Exists(path), $"CSV file was not created at path: {path}");

            var lines = File.ReadAllLines(path);
            Assert.True(lines.Length > 1, "CSV must contain at least header + one data row.");
            Assert.Contains("Timestamp", lines[0]);
            Assert.Contains("MeterName", lines[0]);
        }
    }
}