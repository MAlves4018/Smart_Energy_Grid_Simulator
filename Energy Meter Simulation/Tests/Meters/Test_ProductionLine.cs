using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Time;

namespace Energy_Meter_Simulation.Tests.Meters;

public static class TestProductionLine
{
    public static async Task Run()
    {
        var start = new DateTime(2025, 7, 15);
        var line = new ProductionLine("Line A", "Factory 1");

        var total = 0.0;
        Console.WriteLine("=== Production Line Test ===");
        foreach (var ts in SimulationClock.GenerateDayStamps(start))
        {
            var kwh = await line.GetEnergyReadingAsync(ts);
            total += kwh;
            if (ts.Hour % 6 == 0 && ts.Minute == 0)
                Console.WriteLine($"{ts:dd/MM HH:mm} | {kwh,9:F2} kWh");
        }

        Console.WriteLine($"Total consumption: {total:F2} kWh");
        Console.WriteLine();
    }
}