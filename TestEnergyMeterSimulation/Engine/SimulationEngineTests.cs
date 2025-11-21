using System;
using System.Collections.Generic;
using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Engine;
using Shared;
using Xunit;

namespace TestEnergyMeterSimulation.Engine
{
    /// <summary>
    /// Unit tests for the SimulationEngine.
    /// These tests verify that it drives meters over a full day and computes peak/min load.
    /// </summary>
    public class SimulationEngineTests
    {
        /// <summary>
        /// This test runs a full day with a small set of producers and consumers
        /// and verifies that PeakLoad and MinLoad are updated and have reasonable values.
        /// </summary>
        [Fact]
        public void RunFullDay_Computes_Peak_And_Min_Load()
        {
            // Arrange
            var meters = new List<IEnergyMeter>
            {
                new SolarFarm("Solar", "Valley", SolarFarm.WeatherKind.Clear, seed: 1),
                new WindTurbines("Wind", "Hill", initialWindMs: 8.0, seed: 2),
                new HydroPlant("Hydro", "River", seed: 3),
                new OfficeBuilding("Office", "City"),
                new IndustrialFurnace("Furnace", "Plant"),
                new ProductionLine("Line", "Factory")
            };

            var start = new DateTime(2025, 7, 15);
            var engine = new SimulationEngine(meters, start);

            // Act
            engine.RunFullDay();

            var peak = engine.PeakLoad;
            var min = engine.MinLoad;

            // Assert
            Assert.NotEqual(default, peak.Time);
            Assert.NotEqual(default, min.Time);
            Assert.True(peak.Value >= min.Value, "Peak load value should be greater than or equal to minimum load.");
        }
    }
}
