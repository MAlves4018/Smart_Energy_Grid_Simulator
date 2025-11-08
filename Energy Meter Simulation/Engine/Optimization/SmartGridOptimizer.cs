namespace Energy_Meter_Simulation.Engine.Optimization;

/**
 * SmartGridOptimizer
 * ------------------
 * Greedy window selection over a surplus series (production - consumptionBase).
 * Finds K windows of size W ticks with the highest sum, non-overlapping.
 */
public static class SmartGridOptimizer
{
    public sealed record Suggestion(int StartIndex, int Length, double Score);

    public static List<Suggestion> BestWindows(double[] surplus, int windowSize, int windowsToPick)
    {
        var n = surplus.Length;
        var res = new List<Suggestion>();
        if (n == 0 || windowSize <= 0 || windowSize > n || windowsToPick <= 0) return res;

        // prefix sums for O(1) window sum
        var ps = new double[n + 1];
        for (var i = 0; i < n; i++) ps[i + 1] = ps[i] + surplus[i];

        var blocked = new bool[n];
        for (var k = 0; k < windowsToPick; k++)
        {
            var bestStart = -1; 
            var best = double.NegativeInfinity;

            for (var i = 0; i + windowSize <= n; i++)
            {
                // skip if any blocked in window
                var ok = true;
                for (var j = 0; j < windowSize; j++)
                    if (blocked[i + j]) { ok = false; break; }
                if (!ok) continue;

                var sum = ps[i + windowSize] - ps[i];
                if (!(sum > best)) continue;
                best = sum; bestStart = i;
            }

            if (bestStart < 0) break;
            res.Add(new Suggestion(bestStart, windowSize, best));
            for (var j = 0; j < windowSize; j++) blocked[bestStart + j] = true;
        }

        return res;
    }
}