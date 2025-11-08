using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Time;

namespace Energy_Meter_Simulation.Tests.Meters;

public static class TestOfficeBuilding
{
    public static async Task Run()
    {
        var start = new DateTime(2025, 7, 18); // Friday
        var office = new OfficeBuilding("HQ Building", "CBD");

        var total = 0.0;
        Console.WriteLine("=== Office Building Test (Weekday) ===");
        foreach (var ts in SimulationClock.GenerateDayStamps(start))
        {
            var kwh = await office.GetEnergyReadingAsync(ts);
            total += kwh;
            if (ts.Hour is 8 or 12 or 17 or 22 && ts.Minute == 0)
                Console.WriteLine($"{ts:dd/MM HH:mm} | {kwh,9:F2} kWh");
        }

        Console.WriteLine($"Total consumption (weekday): {total:F2} kWh");

        start = new DateTime(2025, 7, 19); // Saturday
        office = new OfficeBuilding("HQ Building", "CBD");
        total = 0.0;
        foreach (var ts in SimulationClock.GenerateDayStamps(start))
            total += await office.GetEnergyReadingAsync(ts);
        Console.WriteLine($"Total consumption (weekend): {total:F2} kWh");
        Console.WriteLine();
    }
}