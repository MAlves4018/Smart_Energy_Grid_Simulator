using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Engine;

namespace Energy_Meter_Simulation.Tests.Engine;

public static class TestDataRecorder
{
    public static void Run()
    {
        var meters = new List<IEnergyMeter>
        {
            new IndustrialFurnace("Furnace", "Factory"),
            new ProductionLine("Line", "Factory"),
            new OfficeBuilding("Office", "CBD"),
            new SolarFarm("Solar", "PV", SolarFarm.WeatherKind.Clear, 10),
            new WindTurbines("Wind", "Hills", 7.0, 321),
            new HydroPlant("Hydro", "River", 5)
        };

        var engine = new SimulationEngine(meters, new DateTime(2025, 7, 15));
        engine.RunFullDay();

        var rec = new DataRecorder(meters);
        var (prod, cons) = rec.GetCombinedTotals();

        Console.WriteLine("=== DataRecorder Test ===");
        Console.WriteLine($"Combined production: {prod:N0} kWh");
        Console.WriteLine($"Combined consumption: {cons:N0} kWh");

        foreach (var row in rec.ExportFlat().Take(5))
            Console.WriteLine($"{row.Timestamp:HH:mm} | {row.Name,-18} | {row.Type,8} | {row.Value,8:F2}");

        var peak = rec.GetPeakLoad();
        var min = rec.GetMinLoad();
        Console.WriteLine($"Peak at {peak.Time:HH:mm} = {peak.Value:N0} kWh");
        Console.WriteLine($"Min  at {min.Time:HH:mm} = {min.Value:N0} kWh");
        Console.WriteLine();
    }
}