using Energy_Meter_Simulation.Domain.Meters;
using Shared;

namespace Energy_Meter_Simulation.Engine.Realtime;

/** Lightweight reading model for IObservable<T> streaming. */
public readonly record struct MeterReading(
    DateTime Timestamp,
    string MeterId,
    string MeterName,
    MeterType Type,
    double Kwh
);