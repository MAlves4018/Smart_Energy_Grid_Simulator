using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Domain.Time;

namespace Energy_Meter_Simulation.Tests.Meters;

public static class TestHydroPlant
{
    public static async Task Run()
    {
        async Task RunSeason(DateTime start, string label)
        {
            var hydro = new HydroPlant($"Hydro ({label})", "River", 7);
            var total = 0.0;
            foreach (var ts in SimulationClock.GenerateDayStamps(start))
                total += await hydro.GetEnergyReadingAsync(ts);
            Console.WriteLine($"{label,-10} total: {total:F2} kWh");
        }

        Console.WriteLine("=== Hydro Plant Test (Seasons) ===");
        await RunSeason(new DateTime(2025, 4, 15), "Spring");
        await RunSeason(new DateTime(2025, 7, 15), "Summer");
        await RunSeason(new DateTime(2025, 10, 15), "Autumn");
        await RunSeason(new DateTime(2025, 1, 15), "Winter");
        Console.WriteLine();
    }
}