using Energy_Meter_Simulation.Presentation;

namespace Energy_Meter_Simulation.Tests.Presentation;

public static class TestBarGauge
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Test_BarGauge ===\n");
        
        Console.WriteLine("Static Bar Examples:");
        var samples = new (double value, double max)[]
        {
            (0, 1000),
            (250, 1000),
            (500, 1000),
            (750, 1000),
            (1000, 1000),
        };

        foreach (var s in samples)
        {
            var bar = BarGauge.Build(s.value, s.max);
            var pct = BarGauge.Percent(s.value, s.max);
            Console.WriteLine($"Value={s.value,5:N0} / {s.max,5:N0} → [{bar}] {pct,3}%");
        }
        
        Console.WriteLine("\nFormatted Lines:");
        Console.WriteLine(BarGauge.RenderLine("Solar Farm", 850, 1000));
        Console.WriteLine(BarGauge.RenderLine("Wind Turbines", 480, 1000));
        Console.WriteLine(BarGauge.RenderLine("Hydro Plant", 960, 1000));
        Console.WriteLine(BarGauge.RenderLine("Industrial Furnace", 12500, 15000));
        
        Console.WriteLine("\nDemo Progress Bar (Solar Farm simulation):");
        BarGauge.DemoProgress();

        Console.WriteLine("\n=== End of Test_BarGauge ===\n");
    }
}