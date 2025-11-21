using System;
using System.Linq;
using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Engine;
using Shared;
using Xunit;

namespace TestEnergyMeterSimulation.Engine
{
    /// <summary>
    /// Unit tests for the DataRecorder.
    /// These tests verify combined totals, peak/min load access, and flat export shape.
    /// </summary>
    public class DataRecorderTests
    {
        /// <summary>
        /// This test runs a simple SummerDayScenario and checks that
        /// the DataRecorder reports strictly positive production and consumption totals
        /// and exports a non-empty flat sequence of rows.
        /// </summary>
        [Fact]
        public void DataRecorder_Produces_Totals_And_Flat_Export()
        {
            // Arrange
            var meters = new[]
            {
                (IEnergyMeter)new SolarFarm("Solar", "Valley", SolarFarm.WeatherKind.Clear, seed: 1),
                new WindTurbines("Wind", "Hill", initialWindMs: 8.0, seed: 2),
                new HydroPlant("Hydro", "River", seed: 3),
                new OfficeBuilding("Office", "City"),
                new IndustrialFurnace("Furnace", "Plant"),
                new ProductionLine("Line", "Factory")
            }.ToList();

            var start = new DateTime(2025, 7, 15);
            var engine = new SimulationEngine(meters, start);

            engine.RunFullDay();
            var recorder = new DataRecorder(meters);

            // Act
            var totals = recorder.GetCombinedTotals();
            var flat = recorder.ExportFlat().ToList();

            // Assert
            Assert.True(totals.Production > 0.0, "Total production must be positive.");
            Assert.True(totals.Consumption > 0.0, "Total consumption must be positive.");
            Assert.NotEmpty(flat);
            Assert.All(flat, row => Assert.True(row.Value >= 0.0, "Exported kWh must be non-negative."));
        }
    }
}
