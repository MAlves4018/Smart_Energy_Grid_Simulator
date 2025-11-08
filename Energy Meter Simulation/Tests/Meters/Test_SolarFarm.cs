using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Domain.Time;

namespace Energy_Meter_Simulation.Tests.Meters;

public static class TestSolarFarm
{
    public static async Task Run()
    {
        var start = new DateTime(2025, 7, 15);

        async Task RunCase(string label, SolarFarm.WeatherKind w, int seed)
        {
            var solar = new SolarFarm($"Solar ({label})", "PV Valley", w, seed);
            var total = 0.0;
            Console.WriteLine($"=== Solar Farm Test [{label}] ===");
            foreach (var ts in SimulationClock.GenerateDayStamps(start))
            {
                var kwh = await solar.GetEnergyReadingAsync(ts);
                total += kwh;
                if (ts.Hour is 6 or 11 or 13 or 20 && ts.Minute == 0)
                    Console.WriteLine($"{ts:dd/MM HH:mm} | {kwh,8:F2} kWh");
            }

            Console.WriteLine($"Total production: {total:F2} kWh");
            Console.WriteLine();
        }

        await RunCase("Clear", SolarFarm.WeatherKind.Clear, 11);
        await RunCase("Partly", SolarFarm.WeatherKind.PartlyCloudy, 42);
        await RunCase("Overcast", SolarFarm.WeatherKind.Overcast, 99);
    }
}