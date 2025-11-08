namespace Energy_Meter_Simulation.Engine.Realtime;

/**
 * TelemetryStream
 * ---------------
 * Minimal IObservable<MeterReading> implementation.
 * Thread-safety: simple (lock around observers).
 */
public sealed class TelemetryStream : IObservable<MeterReading>, IDisposable
{
    private readonly List<IObserver<MeterReading>> _observers = new();
    private readonly object _gate = new();

    public IDisposable Subscribe(IObserver<MeterReading> observer)
    {
        if (observer is null) throw new ArgumentNullException(nameof(observer));
        lock (_gate) _observers.Add(observer);
        return new Unsubscriber(_observers, observer, _gate);
    }

    public void OnNext(MeterReading value)
    {
        List<IObserver<MeterReading>> snap;
        lock (_gate) snap = _observers.ToList();
        foreach (var o in snap) o.OnNext(value);
    }

    public void OnError(Exception ex)
    {
        List<IObserver<MeterReading>> snap;
        lock (_gate) snap = _observers.ToList();
        foreach (var o in snap) o.OnError(ex);
    }

    public void OnCompleted()
    {
        List<IObserver<MeterReading>> snap;
        lock (_gate) snap = _observers.ToList();
        foreach (var o in snap) o.OnCompleted();
    }

    public void Dispose()
    {
        lock (_gate) _observers.Clear();
    }

    private sealed class Unsubscriber(List<IObserver<MeterReading>> list, IObserver<MeterReading> obs, object gate)
        : IDisposable
    {
        public void Dispose()
        {
            lock (gate) list.Remove(obs);
        }
    }
}