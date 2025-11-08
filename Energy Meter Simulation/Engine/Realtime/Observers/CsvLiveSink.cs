using System.Text;

namespace Energy_Meter_Simulation.Engine.Realtime.Observers;

/**
 * CsvLiveSink
 * -----------
 * Appends readings to a CSV file in real-time.
 */
public sealed class CsvLiveSink : IObserver<MeterReading>, IDisposable
{
    private readonly string _path;
    private readonly object _gate = new();
    private bool _headerWritten;

    public CsvLiveSink(string path)
    {
        _path = path ?? throw new ArgumentNullException(nameof(path));
    }

    public void OnCompleted() { /* no-op */ }
    public void OnError(Exception error) { /* no-op */ }

    public void OnNext(MeterReading value)
    {
        var line = $"{value.Timestamp:yyyy-MM-dd HH:mm},\"{value.MeterName}\",{value.Type},{value.Kwh.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
        lock (_gate)
        {
            if (!_headerWritten)
            {
                File.AppendAllText(_path, "Timestamp,Meter,Type,Kwh\n", Encoding.UTF8);
                _headerWritten = true;
            }
            File.AppendAllText(_path, line + "\n", Encoding.UTF8);
        }
    }

    public void Dispose() { /* nothing to dispose */ }
}