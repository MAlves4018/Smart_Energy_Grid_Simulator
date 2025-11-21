using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Energy_Meter_Simulation.Presentation.Charts
{
    /**
     * ASCII Chart
     * ---------------------
     * Renders up to 3 series (e.g., Production, Consumption, Balance)
     * across the 96 ticks of the day
     */
    
    public static class AsciiChart
    {
        public static void RenderSeries(
            string title,
            IReadOnlyList<DateTime>? timestamps,
            IReadOnlyList<(string Name, IReadOnlyList<double> Values)>? series,
            int height = 12)
        {
            if (timestamps == null || timestamps.Count == 0) { Console.WriteLine("No data"); return; }
            if (series == null || series.Count == 0) { Console.WriteLine("No series"); return; }

            var n = timestamps.Count;
            foreach (var s in series)
                if (s.Values.Count != n)
                { Console.WriteLine($"Incompatible length, try again"); return; }

            var min = series.SelectMany(s => s.Values).Min();
            var max = series.SelectMany(s => s.Values).Max();
            if (Math.Abs(max - min) < 1e-9) max = min + 1;

            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine(title);
            Console.WriteLine($"Range: [{min:N0} .. {max:N0}] kWh  (height={height})");

            for (var row = height; row >= 1; row--)
            {
                var sb = new StringBuilder();
                for (var i = 0; i < n; i++)
                {
                    var filled = false;
                    foreach (var s in series)
                    {
                        var v = s.Values[i];
                        var level = (int)Math.Round(((v - min) / (max - min)) * height);
                        if (level < row) continue;
                        filled = true; break;
                    }
                    sb.Append(filled ? '█' : ' ');
                }
                Console.WriteLine(sb.ToString());
            }

            var marks = new HashSet<int> { 0, 24, 48, 72, 95 };
            var axis = new StringBuilder();
            for (var i = 0; i < n; i++) axis.Append(marks.Contains(i) ? '│' : '─');
            Console.WriteLine(axis.ToString());
            Console.WriteLine("00:00   06:00   12:00   18:00        24:00");
            Console.WriteLine("Legend: " + string.Join(" | ", series.Select(s => s.Name)));
            Console.WriteLine();
        }
    }
}
