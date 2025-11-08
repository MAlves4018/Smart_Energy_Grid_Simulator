using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Engine.Realtime;
using Energy_Meter_Simulation.Engine.Realtime.Observers;
using Shared;

namespace Energy_Meter_Simulation.Tests.Engine.Realtime;

public static class TestTelemetryStream
{
    public static async Task Run()
    {
        Console.WriteLine("=== TelemetryStream ===");
        var stream = new TelemetryStream();
        using var console = stream.Subscribe(new ConsoleLiveView());

        var csvPath = Path.Combine(Environment.CurrentDirectory, "telemetry_demo.csv");
        using var csv = stream.Subscribe(new CsvLiveSink(csvPath));

        var solar = new SolarFarm("Solar A","PV", SolarFarm.WeatherKind.PartlyCloudy, seed: 7);
        var ts0 = new DateTime(2025, 7, 15);

        // produce a few ticks as "live"
        for (int i = 0; i < 8; i++)
        {
            var ts = ts0.AddMinutes(15 * i);
            var kwh = await solar.GetEnergyReadingAsync(ts);
            stream.OnNext(new MeterReading(ts, "SOL-1", solar.Name, MeterType.Producer, kwh));
        }
        stream.OnCompleted();
        Console.WriteLine($"Telemetry written to: {csvPath}\n");
    }
}