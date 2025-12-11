using Shared.Messages;

namespace Shared.Time;

/*
 * Summary:
 *     Contract for meters that are driven entirely by external time ticks.
 *
 * Responsibilities:
 *     - Define a single async callback OnTimeTickAsync that is invoked
 *       whenever a TimeTickMessage is received from the centralized
 *       ClockService.
 *     - Allow simulator hosts to adapt any IEnergyMeter implementation to
 *       the time-synchronized model required by the assignment.
 *
 * Why this exists:
 *     Assignment 02 removes internal time management from meters. Instead,
 *     they must react to time signals published over RabbitMQ. This
 *     interface formalizes that behavior and decouples the clock and
 *     messaging infrastructure from the meter's domain logic.
 */

public interface ITimeSyncedMeter
{
    Task OnTimeTickAsync(TimeTickMessage tick, CancellationToken ct);
}