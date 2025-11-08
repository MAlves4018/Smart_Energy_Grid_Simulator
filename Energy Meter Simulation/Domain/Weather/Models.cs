namespace Energy_Meter_Simulation.Domain.Weather;

/** Simple record for explicit weather if needed later. */
public readonly record struct WeatherSample(
    DateTime Timestamp,
    double CloudCover, // 0..1
    double WindMs      // m/s
);