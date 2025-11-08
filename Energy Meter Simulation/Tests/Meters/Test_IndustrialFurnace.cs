using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Time;

namespace Energy_Meter_Simulation.Tests.Meters;

public static class TestIndustrialFurnace
{
    public static async Task Run()
    {
        var start = new DateTime(2025, 7, 15);
        var furnace = new IndustrialFurnace("Furnace A", "Factory 1");

        var total = 0.0;
        Console.WriteLine("=== Industrial Furnace Test ===");
        foreach (var ts in SimulationClock.GenerateDayStamps(start))
        {
            var kwh = await furnace.GetEnergyReadingAsync(ts);
            total += kwh;
            Console.WriteLine($"{ts:dd/MM HH:mm} | {kwh,9:F2} kWh");
        }

        Console.WriteLine($"Total consumption: {total:F2} kWh");
        Console.WriteLine();
    }
}