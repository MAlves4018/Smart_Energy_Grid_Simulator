using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Domain.Time;

namespace Energy_Meter_Simulation.Tests.Meters;

public static class TestWindTurbines
{
    public static async Task Run()
    {
        var start = new DateTime(2025, 1, 15);
        var wind = new WindTurbines("Wind Park", "Hills", 6.0, 123);

        var total = 0.0;
        Console.WriteLine("=== Wind Turbines Test ===");
        var i = 0;
        foreach (var ts in SimulationClock.GenerateDayStamps(start))
        {
            if (i == 40) wind.ForceCatastofreOn();
            if (i == 48) wind.ForceCatastofreOff();

            var kwh = await wind.GetEnergyReadingAsync(ts);
            total += kwh;
            if (ts.Minute == 0)
                Console.WriteLine($"{ts:dd/MM HH:mm} | wind={wind.CurrentWindMs,5:F2} m/s | kWh={kwh,7:F1}");
            i++;
        }

        Console.WriteLine($"Total production: {total:F1} kWh");
        Console.WriteLine();
    }
}