namespace Energy_Meter_Simulation.Domain.Weather;

/**
 * IWeatherProvider
 * ----------------
 * Provides simple weather factors per timestamp:
 * - CloudCover in [0..1]
 * - WindSpeed in m/s
 */
public interface IWeatherProvider
{
    double GetCloudCover(DateTime timestamp);
    double GetWindSpeed(DateTime timestamp);
}