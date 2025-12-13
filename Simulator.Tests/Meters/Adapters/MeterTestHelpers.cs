using System;
using System.Threading.Tasks;

namespace Simulator.Tests.Meters.Adapters;

internal static class MeterTestHelpers
{
    /// <summary>
    /// Tries multiple timestamps until it finds a reading > 0.
    /// This avoids flaky tests if a specific timestamp yields 0.
    /// </summary>
    public static async Task<DateTime> FindTimestampWithPositiveReadingAsync(
        Func<DateTime, Task<double>> readAsync,
        DateTime start,
        int maxAttempts = 240,
        TimeSpan? step = null)
    {
        step ??= TimeSpan.FromMinutes(15);

        var ts = start;
        for (var i = 0; i < maxAttempts; i++)
        {
            var v = await readAsync(ts);
            if (v > 0.0)
                return ts;

            ts = ts.Add(step.Value);
        }

        // If we never find > 0, return start (tests will degrade gracefully and still cover branches)
        return start;
    }
}
