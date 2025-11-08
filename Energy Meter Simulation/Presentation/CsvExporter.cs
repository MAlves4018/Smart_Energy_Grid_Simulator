using System.Globalization;
using System.Text;
using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Domain.Time;
using Energy_Meter_Simulation.Engine;
using Shared;

namespace Energy_Meter_Simulation.Presentation;

/**
* CsvExporter
* -----------
* Exports a full 24h day (96 x 15-min ticks) of a ScenarioResult to a CSV file.
*
* Each CSV row corresponds to ONE meter at ONE timestamp:
* Timestamp, MeterName, MeterType, EnergyKwh, TotalProduction, TotalConsumption, GridBalance, PercentOfMax[, Bar]
*
* Data sources:
* - Timeline: SimulationClock.GenerateDayStamps(result.Start)
* - Per-meter readings: result.Recorder.RowsForTick(ts)
* - Totals and balance are computed on the fly per timestamp by summing those rows.
* - Percent/Bar are rendered using BarGauge against each meter's TheoreticalMaxPerInterval.
*
* Usage:
* var result = new SummerDayScenario().Run();
* CsvExporter.ExportScenarioDay(result); // -> "Summer Day_20250715.csv"
*
* Notes:
* - Writes UTF-8 (no BOM) by default.
* - Uses CultureInfo.InvariantCulture for numeric formatting (CSV-friendly).
* - Optional "Bar" column can be toggled off for compact files.
*/
public static class CsvExporter
{
    /**
 * Main entry: exports one scenario day to CSV.
 */
    public static string ExportScenarioDay(
        ScenarioResult result,
        string? filePath = null,
        bool includeBarColumn = true,
        int barWidth = 10)
    {
        var dayStart = result.Start.Date;
        var scenarioName = string.IsNullOrWhiteSpace(result.Name) ? "Scenario" : result.Name!;
        var safeName = MakeFileSafe(scenarioName);

        // Ensure export folder exists relative to project directory
        var root = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent;
        //var folder = Path.Combine(root, "Presentation", "CSVHistory");
        var folder = root + @"\Presentation\CSVHistory";
        var fileName = $"{safeName}_{dayStart:yyyyMMdd}.csv";
        var path = filePath ?? Path.Combine(folder, fileName);


        // Generate 96 timestamps (00:00 .. 23:45)
        var stamps = SimulationClock.GenerateDayStamps(dayStart);

        // Prepare writer (UTF-8 no BOM; Excel-friendly; ASCII bars are fine in UTF-8)
        using var writer = new StreamWriter(path, false, new UTF8Encoding(false));

        // Header
        writer.Write(
            "Timestamp,MeterName,MeterType,EnergyKwh,TotalProduction,TotalConsumption,GridBalance,PercentOfMax");
        if (includeBarColumn) writer.Write(",Bar");
        writer.WriteLine();

        foreach (var ts in stamps)
        {
            // Pull all meter rows for this timestamp
            // Expected shape from DataRecorder.RowsForTick(ts):
            //   IEnumerable<(DateTime Timestamp, string Meter, MeterType Type, double Kwh)>
            var rows = result.Recorder.RowsForTick(ts).ToList();

            // Compute totals at this ts
            double production = 0.0, consumption = 0.0;
            foreach (var row in rows)
                if (row.Type == MeterType.Producer) production += row.Kwh;
                else consumption += row.Kwh;
            var balance = production - consumption;

            // Emit one row per meter
            foreach (var row in rows)
            {
                // Find the actual meter instance for theoretical max lookup
                var meterInstance = result.Meters.FirstOrDefault(m => m.Name == row.Meter);
                var max = TheoreticalMaxPerInterval(meterInstance, row.Meter);
                var pct = BarGauge.Percent(row.Kwh, max);
                var bar = includeBarColumn ? BarGauge.Build(row.Kwh, max, barWidth) : null;

                // CSV row (invariant culture; commas as separators)
                writer.Write(ts.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
                writer.Write(',');
                writer.Write(Escape(row.Meter));
                writer.Write(',');
                writer.Write(row.Type.ToString());
                writer.Write(',');
                writer.Write(row.Kwh.ToString("F2", CultureInfo.InvariantCulture));
                writer.Write(',');
                writer.Write(production.ToString("F2", CultureInfo.InvariantCulture));
                writer.Write(',');
                writer.Write(consumption.ToString("F2", CultureInfo.InvariantCulture));
                writer.Write(',');
                writer.Write(balance.ToString("F2", CultureInfo.InvariantCulture));
                writer.Write(',');
                writer.Write(pct.ToString(CultureInfo.InvariantCulture));
                if (includeBarColumn)
                {
                    writer.Write(',');
                    writer.Write(bar);
                }

                writer.WriteLine();
            }
        }

        return path;
    }

    /**
 * Maps a meter instance (or name fallback) to its theoretical max per 15 min.
 * We prefer instance-based type matching; if not available, fallback to name.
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
 * Minimal CSV escaping for names: wrap with quotes if it contains comma or quote.
 */
    private static string Escape(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        var needsQuotes = text.Contains(',') || text.Contains('"');
        if (!needsQuotes) return text;
        var doubled = text.Replace("\"", "\"\"");
        return $"\"{doubled}\"";
    }

    /**
 * Sanitizes filename parts for Windows/macOS/Linux.
 */
    private static string MakeFileSafe(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var sb = new StringBuilder(name.Length);
        foreach (var ch in name)
            sb.Append(invalid.Contains(ch) ? '_' : ch);
        return sb.ToString();
    }
}