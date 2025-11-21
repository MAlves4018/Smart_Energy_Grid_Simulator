using Energy_Meter_Simulation.Domain.Meters;

namespace Energy_Meter_Simulation.Engine.Realtime.Observers;

/** Prints live readings as they arrive. */
public sealed class ConsoleLiveView : IObserver<MeterReading>
{
    public void OnCompleted() => Console.WriteLine("[Telemetry: completed]");
    public void OnError(Exception error) => Console.WriteLine($"[Telemetry: error] {error.Message}");
    public void OnNext(MeterReading value)
    {
        Console.WriteLine($"{value.Timestamp:HH:mm} | {value.MeterName,-18} | {value.Type,-8} | {value.Kwh,8:N2} kWh");
    }
}