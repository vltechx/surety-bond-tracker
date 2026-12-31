using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SuretyBondTracker.Data;

namespace SuretyBondTracker.Functions;

public class UpdateBondStatuses(BondStatusUpdater updater, ILogger<UpdateBondStatuses> logger)
{
    // Fields: second minute hour day month weekday. Runs daily at 06:00 UTC.
    [Function(nameof(UpdateBondStatuses))]
    public async Task Run([TimerTrigger("0 0 6 * * *")] TimerInfo timer, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var (expired, expiring) = await updater.UpdateAsync(today, cancellationToken);

        logger.LogInformation(
            "Bond statuses updated for {Today}: {Expired} marked Expired, {Expiring} marked Expiring.",
            today, expired, expiring);
    }
}
