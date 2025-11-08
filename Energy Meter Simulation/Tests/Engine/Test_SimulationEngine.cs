using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Engine;
using Shared;

namespace Energy_Meter_Simulation.Tests.Engine;

public static class TestSimulationEngine
{
    public static void Run()
    {
        var meters = new List<IEnergyMeter>
        {
            new IndustrialFurnace("Furnace", "Factory"),
            new ProductionLine("Line", "Factory"),
            new OfficeBuilding("Office", "CBD"),
            new SolarFarm("Solar", "PV", SolarFarm.WeatherKind.PartlyCloudy, 42),
            new WindTurbines("Wind", "Hills", 6.0, 123),
            new HydroPlant("Hydro", "River", 7)
        };

        var engine = new SimulationEngine(meters, new DateTime(2025, 7, 15));
        engine.RunFullDay();

        Console.WriteLine("=== SimulationEngine Test ===");
        Console.WriteLine($"Total Production : {engine.TotalProductionDay:N0} kWh");
        Console.WriteLine($"Total Consumption: {engine.TotalConsumptionDay:N0} kWh");
        Console.WriteLine($"Imported         : {engine.EnergyImportedDay:N0} kWh");
        Console.WriteLine($"Exported         : {engine.EnergyExportedDay:N0} kWh");
        Console.WriteLine($"Peak Load        : {engine.PeakLoad.Time:HH:mm} = {engine.PeakLoad.Value:N0} kWh");
        Console.WriteLine($"Min  Load        : {engine.MinLoad.Time:HH:mm} = {engine.MinLoad.Value:N0} kWh");
        Console.WriteLine();
    }
}