using Shared.Messages;

namespace Shared.Time;

public interface ITimeSyncedMeter
{
    Task OnTimeTickAsync(TimeTickMessage tick, CancellationToken ct);
}