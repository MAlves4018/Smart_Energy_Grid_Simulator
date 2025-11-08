using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Shared;

namespace Energy_Meter_Simulation.Engine.Scenarios;

/**
 * WinterNightScenario
 * -------------------
 * Date: January 20, 2025
 * Weather: Overcast (solar near-zero most of the day)
 * Wind: Strong winds (high starting speed; random-walk keeps it elevated)
 * 
 * Expected result:
 * - Very low solar production due to overcast winter conditions.
 * - Strong wind compensates for the lack of solar.
 * - Hydro provides a steady baseline with winter seasonal reduction.
 * 
 * Implementation notes:
 * - We seed RNGs for reproducibility while iterating.
 * - No special OnTick logic required; WindTurbines random-walk maintains high wind.
 */
public sealed class WinterNightScenario() : Scenario("Winter Night", new DateTime(2025, 1, 20))
{
    /**
     * Meters included:
     * Consumers: IndustrialFurnace, ProductionLine, OfficeBuilding
     * Producers: SolarFarm (Overcast), WindTurbines (strong), HydroPlant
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
            SolarFarm.WeatherKind.Overcast, // winter + overcast -> minimal output
            21
        );

        var wind = new WindTurbines(
            "Wind Park",
            "Coastal Hills",
            13.0, // strong wind to start (12–15 is a good range)
            321
        );

        var hydro = new HydroPlant(
            "Hydro Plant",
            "River Valley",
            11
        );

        return [furnace, line, office, solar, wind, hydro];
    }
}