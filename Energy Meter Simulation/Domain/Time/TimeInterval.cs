namespace Energy_Meter_Simulation.Domain.Time;

/**
 * Class that defines a Time Interval.
 * A Time Interval is always 15 minute long corresponding to 1 second in real time.
 * Values are in Kilowatt-hours.
 */
public record TimeInterval(DateTime Start, double EnergyKwh = 0.0)
{
    public DateTime End => Start.AddMinutes(15);
}