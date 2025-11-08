using System.Reflection;
using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Shared;

// IndustrialFurnace

// WindTurbines, SolarFarm, HydroPlant

namespace Energy_Meter_Simulation.Engine.Scenarios;

/**
 * EmergencyScenario
 * -----------------
 * Event: Sudden wind turbine shutdown due to storm
 * Industrial furnace at peak consumption (Processing)
 * Goal : Stress the grid; calculate required import (engine.EnergyImportedDay)
 * 
 * Implementation strategy:
 * - Build a “normal” day (you can reuse summer-like parameters or pick any date).
 * - At a chosen tick (e.g., 14:00), force:
 * * WindTurbines → storm for N ticks (wind > 20 m/s → 0 kWh).
 * * IndustrialFurnace → Processing phase for N ticks (peak load).
 * - Let SimulationEngine run the full day. Import is available as:
 * result.Engine.EnergyImportedDay
 * 
 * Hooks expected on models (add these small helpers if missing):
 * in WindTurbines:
 * public void ForceStorm(int ticks)
 * => set an internal counter _stormTicksLeft = ticks;
 * while counter>0, StepWind() keeps wind >= 25 m/s (and/or short-circuits output to 0).
 * 
 * in IndustrialFurnace:
 * public void ForceProcessing(int ticks)
 * => set phase = Processing and _phaseEnd at least “ticks” ahead, so ComputeKwh() uses 100% base.
 * 
 * As a last resort, this scenario tries a reflection fallback to nudge internals,
 * but the recommended way is to add the tiny public helpers above.
 */
public sealed class EmergencyScenario : Scenario
{
    /**
     * How many ticks the emergency lasts. Example: 8 ticks = 2 hours.
     */
    private readonly int _durationTicks;

    /**
     * When to trigger the event inside the day (0..95). Example: 14:00 = 56
     */
    private readonly int _triggerTick;

    public EmergencyScenario(DateTime? date = null, int triggerTick = 56, int durationTicks = 8)
        : base("Emergency", date ?? new DateTime(2025, 7, 15))
    {
        _triggerTick = Math.Clamp(triggerTick, 0, 95);
        _durationTicks = Math.Clamp(durationTicks, 1, 96 - _triggerTick);
    }

    /**
     * Build a representative grid:
     * - Consumers: IndustrialFurnace, ProductionLine, OfficeBuilding
     * - Producers: Solar (PartlyCloudy), Wind (moderate), Hydro
     * 
     * You can tune seeds/initial wind to your liking; the emergency effect dominates anyway.
     */
    protected override IEnumerable<IEnergyMeter> BuildMeters()
    {
        // Consumers
        var furnace = new IndustrialFurnace("Industrial Furnace", "Factory A");
        var line = new ProductionLine("Production Line", "Factory A");
        var office = new OfficeBuilding("HQ Office", "Business District");

        // Producers
        var solar = new SolarFarm("Solar Farm", "PV Field",
            SolarFarm.WeatherKind.PartlyCloudy, 99);

        var wind = new WindTurbines("Wind Park", "Hills", 6.5, 777);

        var hydro = new HydroPlant("Hydro Plant", "River", 5);

        return [furnace, line, office, solar, wind, hydro];
    }

    /**
     * Per-tick hook:
     * - When tickIndex == _triggerTick:
     * Force storm on all WindTurbines for _durationTicks.
     * Force furnace into Processing for _durationTicks.
     * - No need to do anything else; models will respect the forced window.
     */
    protected override void OnTick(DateTime timestamp, int tickIndex, IReadOnlyList<IEnergyMeter> meters)
    {
        if (tickIndex == _triggerTick)
        {
            foreach (var w in meters.OfType<WindTurbines>())
                w.ForceCatastofreOn();

            foreach (var f in meters.OfType<IndustrialFurnace>())
                f.ForceProcessingOn();
        }

        if (tickIndex == _triggerTick + _durationTicks)
        {
            foreach (var w in meters.OfType<WindTurbines>())
                w.ForceCatastofreOff();

            foreach (var f in meters.OfType<IndustrialFurnace>())
                f.ForceProcessingOff();
        }
    }
}