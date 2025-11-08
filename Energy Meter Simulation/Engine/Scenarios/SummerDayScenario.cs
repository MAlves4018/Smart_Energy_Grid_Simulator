using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Shared;

// IndustrialFurnace, ProductionLine, OfficeBuilding

// SolarFarm, WindTurbines, HydroPlant

namespace Energy_Meter_Simulation.Engine.Scenarios;

/**
 * SummerDayScenario
 * -----------------
 * Date: July 15, 2025
 * Weather: Mostly sunny with afternoon clouds
 * Wind: Light to moderate
 * 
 * Goal/Expectation:
 * - Solar production has a strong midday peak (11:00–14:00) that helps cover
 * the industrial load at lunchtime/early afternoon.
 * - PartlyCloudy weather introduces variable dips consistent with “afternoon clouds”.
 * - Wind starts around 6 m/s (light–moderate) and meanders via its internal random walk.
 * 
 * Implementation Notes:
 * - BuildMeters() returns both Consumers and Producers.
 * - We pass seeds to keep runs reproducible while you iterate.
 * - No need to override OnTick() here; SolarFarm(PartlyCloudy) already varies per tick.
 */
public sealed class SummerDayScenario() : Scenario("Summer Day", new DateTime(2025, 7, 15))
{
    /**
     * Creates the set of meters for the summer day:
     * Consumers: IndustrialFurnace, ProductionLine, OfficeBuilding
     * Producers: SolarFarm (PartlyCloudy), WindTurbines (light–moderate), HydroPlant
     */
    protected override IEnumerable<IEnergyMeter> BuildMeters()
    {
        // --- Consumers ---
        var furnace = new IndustrialFurnace("Industrial Furnace", "Factory A");
        var line = new ProductionLine("Production Line", "Factory A");
        var office = new OfficeBuilding("HQ Office", "Business District");

        // --- Producers ---
        var solar = new SolarFarm(
            "Solar Farm",
            "PV Field",
            SolarFarm.WeatherKind.PartlyCloudy, // mostly sunny with afternoon clouds
            42
        );

        var wind = new WindTurbines(
            "Wind Park",
            "Coastal Hills",
            6.0, // light–moderate
            123
        );

        var hydro = new HydroPlant(
            "Hydro Plant",
            "River Valley",
            7
        );

        return [furnace, line, office, solar, wind, hydro];
    }
}