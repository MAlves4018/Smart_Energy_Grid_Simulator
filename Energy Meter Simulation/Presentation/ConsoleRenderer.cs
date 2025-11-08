using System.Text;
using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Domain.Time;
using Energy_Meter_Simulation.Engine;
using Shared;

namespace Energy_Meter_Simulation.Presentation;

/**
 * ConsoleRenderer
 * ---------------
 * View-layer to print a single frame (one timestamp) and the daily summary,
 * exactly in the layout requested by the assignment.
 * 
 * Usage:
 * ConsoleRenderer.PrintHeader("=== Energy Grid Simulation ===", result.Start, frameTs);
 * ConsoleRenderer.PrintFrame(result, frameTs);
 * ConsoleRenderer.PrintDailySummary(result);
 * 
 * Requirements/Assumptions:
 * - All meters have been simulated already (result.Engine has totals/statistics).
 * - Concrete meters derive from Energy_Meter_Simulation.Domain.Meters.EnergyMeter
 * and expose a read-only CurrentDay (TimeInterval[96]).
 * - Each meter class exposes TheoreticalMaxPerInterval for scaling bars/percentages.
 */
public abstract class ConsoleRenderer
{
    /**
     * Prints title + date + time header.
    */
    public static void PrintHeader(string title, DateTime date, DateTime time)
    {
        // Ensure UTF-8 for '■'/'□'
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine(title);
        Console.WriteLine($"Date: {date:yyyy-MM-dd}");
        Console.WriteLine($"Time: {time:HH:mm}");
    }

    /**
 * Prints PRODUCTION and CONSUMPTION sections and GRID BALANCE for a given timestamp.
 */
    public static void PrintFrame(ScenarioResult result, DateTime frameTs)
    {
        // Resolve tick index safely using the shared day start:
        var idx = SimulationClock.TimestampToIndex(result.Start, frameTs);

        // Split meters by type
        var producers = result.Meters.Where(m => m.Type == MeterType.Producer).ToList();
        var consumers = result.Meters.Where(m => m.Type == MeterType.Consumer).ToList();

        // ---- PRODUCTION ----
        Console.WriteLine("PRODUCTION:");
        var prodTotal = 0.0;
        foreach (var m in producers)
        {
            var (kwh, bar, pct) = ReadAt(m, idx);
            prodTotal += kwh;
            Console.WriteLine($"{m.Name,-18} {kwh,8:N0} kWh [{bar}] {pct,3}%");
        }

        Console.WriteLine($"Total Production: {prodTotal:N0} kWh");

        // ---- CONSUMPTION ----
        Console.WriteLine("CONSUMPTION:");
        var consTotal = 0.0;
        foreach (var m in consumers)
        {
            var (kwh, bar, pct) = ReadAt(m, idx);
            consTotal += kwh;
            Console.WriteLine($"{m.Name,-18} {kwh,8:N0} kWh [{bar}] {pct,3}%");
        }

        Console.WriteLine($"Total Consumption: {consTotal:N0} kWh");

        // ---- GRID BALANCE (for this frame) ----
        var balance = prodTotal - consTotal;
        var tag = balance < 0 ? "(IMPORTING)" : balance > 0 ? "(EXPORTING)" : "(BALANCED)";
        Console.WriteLine($"GRID BALANCE: {balance:N0} kWh {tag}");
    }

    /**
 * Prints daily statistics (peak/min load and total imported/exported) for the full 24h.
 */
    public static void PrintDailySummary(ScenarioResult result)
    {
        var eng = result.Engine;

        Console.WriteLine("Daily Statistics:");
        Console.WriteLine($"Peak Load Time: {eng.PeakLoad.Time:HH:mm}");
        Console.WriteLine($"Peak Load: {eng.PeakLoad.Value:N0} kWh");
        Console.WriteLine($"Min Load Time: {eng.MinLoad.Time:HH:mm}");
        Console.WriteLine($"Min Load: {eng.MinLoad.Value:N0} kWh");
        Console.WriteLine($"Energy Imported: {eng.EnergyImportedDay:N0} kWh");
        Console.WriteLine($"Energy Exported: {eng.EnergyExportedDay:N0} kWh");
    }

    // ---------------------------
    // Helpers (private)
    // ---------------------------

    /**
 * Reads meter value at tick index and builds the bar/percent using a class-specific theoretical max.
 */
    private static (double kwh, string bar, int pct) ReadAt(IEnergyMeter meter, int tickIndex)
    {
        var kwh = 0.0;
        if (meter is EnergyMeter em)
            kwh = em.CurrentDay[tickIndex].EnergyKwh;

        var max = TheoreticalMaxPerInterval(meter, meter.Name);
        var bar = BarGauge.Build(kwh, max);
        var pct = BarGauge.Percent(kwh, max);
        return (kwh, bar, pct);
    }

    /**
* Maps a meter instance to its theoretical max per 15 minutes for % scaling.
*/
    private static double TheoreticalMaxPerInterval(IEnergyMeter? meter, string nameFallback)
    {
        if (meter != null)
            // Instance-based switch (preferred)
            return meter switch
            {
                // Producers
                SolarFarm => SolarFarm.TheoreticalMaxPerInterval,
                WindTurbines => WindTurbines.TheoreticalMaxPerInterval,
                HydroPlant => HydroPlant.TheoreticalMaxPerInterval,
                // Consumers
                IndustrialFurnace => IndustrialFurnace.TheoreticalMaxPerInterval,
                ProductionLine => ProductionLine.TheoreticalMaxPerInterval,
                OfficeBuilding => OfficeBuilding.TheoreticalMaxPerInterval,
                _ => 0.0
            };

        // Name fallback (in case the instance wasn't found by name)
        var n = (nameFallback ?? string.Empty).Trim().ToLowerInvariant();
        if (n.Contains("solar")) return SolarFarm.TheoreticalMaxPerInterval;
        if (n.Contains("wind")) return WindTurbines.TheoreticalMaxPerInterval;
        if (n.Contains("hydro")) return HydroPlant.TheoreticalMaxPerInterval;
        if (n.Contains("furnace")) return IndustrialFurnace.TheoreticalMaxPerInterval;
        if (n.Contains("line")) return ProductionLine.TheoreticalMaxPerInterval;
        if (n.Contains("office") || n.Contains("hq")) return OfficeBuilding.TheoreticalMaxPerInterval;

        return 0.0;
    }

    /**
     * Maps a meter instance (or name fallback) to its theoretical max per 15 min.
     * We prefer instance-based type matching; if not available, fallback to name.
     */
    public static void ConsoleOutput(Scenario scenario, DateTime frame)
    {
        var result = scenario.Run();
        PrintHeader("=== Energy Grid Simulation ===", result.Start, frame);
        PrintFrame(result, frame);
        PrintDailySummary(result);

        Console.ReadKey();
    }
}