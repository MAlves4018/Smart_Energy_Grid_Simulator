using System.Text;

namespace Energy_Meter_Simulation.Presentation;

public static class BarGauge
{
    /**
     * Ensures UTF-8 once (for ■ / □ in Windows console)
     */
    static BarGauge()
    {
        Console.OutputEncoding = Encoding.UTF8;
    }

    /// <summary>
    ///     Builds a fixed-width bar like "■■■■■■■■■□" scaled by value/max.
    ///     Clamps to [0..width]. If max <= 0 → empty bar.
    /// </summary>
    public static string Build(double value, double max, int width = 10)
    {
        if (max <= 0) return new string('□', width);
        var ratio = Math.Clamp(value / max, 0.0, 1.0);
        var filled = (int)Math.Round(ratio * width, MidpointRounding.AwayFromZero);
        if (filled > width) filled = width;
        return new string('■', filled) + new string('□', width - filled);
    }

    /// <summary>
    ///     Returns integer percent [0..100] for value/max.
    /// </summary>
    public static int Percent(double value, double max)
    {
        if (max <= 0) return 0;
        var pct = (int)Math.Round(100.0 * value / max, MidpointRounding.AwayFromZero);
        return pct;
    }

    /// <summary>
    ///     Renders a full line "{name} {kWh} kWh [bar] {pct}%".
    /// </summary>
    public static string RenderLine(string name, double valueKwh, double max, int width = 10, int nameWidth = 18)
    {
        var bar = Build(valueKwh, max, width);
        var pct = Percent(valueKwh, max);
        return $"{name} {valueKwh,8:N0} kWh [{bar}] {pct,3}%";
    }

    //Solar Farm demo
    public static void DemoProgress()
    {
        Console.CursorVisible = false;
        for (var current = 0; current <= 1125; current += 125)
        {
            WriteProgress("Solar Farm", current, 1125);
            Thread.Sleep(500);
        }

        Console.WriteLine();
        Console.CursorVisible = true;
    }

    private static void WriteProgress(string name, int current, int total)
    {
        var barWidth = 10;
        var percentage = total > 0 ? (int)Math.Round((double)current / total * 100) : 0;
        var filled = total > 0 ? (int)Math.Floor((double)current / total * barWidth) : 0;
        var bar = new string('■', Math.Clamp(filled, 0, barWidth)) +
                  new string('□', Math.Clamp(barWidth - filled, 0, barWidth));
        Console.Write($"\r{name,-15} {current,6:N0} kWh [{bar}] {percentage,3}%   ");
    }
}