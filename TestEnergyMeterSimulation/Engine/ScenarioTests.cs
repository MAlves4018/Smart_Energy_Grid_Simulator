using System;
using System.Linq;
using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Engine.Scenarios;
using Xunit;

namespace TestEnergyMeterSimulation.Engine
{
    /// <summary>
    /// Unit tests for predefined scenarios (SummerDay, WinterNight, Emergency).
    /// These tests verify that each scenario creates a non-empty meter set
    /// with both producers and consumers.
    /// </summary>
    public class ScenarioTests
    {
        /// <summary>
        /// This test checks the SummerDayScenario meter composition.
        /// </summary>
        [Fact]
        public void SummerDayScenario_Contains_Producers_And_Consumers()
        {
            // Arrange
            var scenario = new SummerDayScenario();

            // Act
            var result = scenario.Run();
            var meters = result.Meters;

            // Assert
            Assert.NotEmpty(meters);
            Assert.Contains(meters, m => m is SolarFarm || m is WindTurbines || m is HydroPlant);
            Assert.Contains(meters, m => m is OfficeBuilding || m is IndustrialFurnace || m is ProductionLine);
        }

        /// <summary>
        /// This test checks the WinterNightScenario meter composition.
        /// </summary>
        [Fact]
        public void WinterNightScenario_Contains_Producers_And_Consumers()
        {
            // Arrange
            var scenario = new WinterNightScenario();

            // Act
            var result = scenario.Run();
            var meters = result.Meters;

            // Assert
            Assert.NotEmpty(meters);
            Assert.Contains(meters, m => m is SolarFarm || m is WindTurbines || m is HydroPlant);
            Assert.Contains(meters, m => m is OfficeBuilding || m is IndustrialFurnace || m is ProductionLine);
        }

        /// <summary>
        /// This test checks the EmergencyScenario meter composition.
        /// </summary>
        [Fact]
        public void EmergencyScenario_Contains_Producers_And_Consumers()
        {
            // Arrange
            var scenario = new EmergencyScenario();

            // Act
            var result = scenario.Run();
            var meters = result.Meters;

            // Assert
            Assert.NotEmpty(meters);
            Assert.Contains(meters, m => m is SolarFarm || m is WindTurbines || m is HydroPlant);
            Assert.Contains(meters, m => m is OfficeBuilding || m is IndustrialFurnace || m is ProductionLine);
        }
    }
}
