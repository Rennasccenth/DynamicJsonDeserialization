using System.Text.Json;
using MediatR;

namespace PlaygroundWebAPI.ExternalEvents.Events.BalanceUpdated;

public sealed class BalanceUpdatedExternalEventProcessor : INotificationHandler<BalanceUpdatedExternalEvent>
{
    private readonly ILogger<BalanceUpdatedExternalEventProcessor> _logger;

    public BalanceUpdatedExternalEventProcessor(
        ILogger<BalanceUpdatedExternalEventProcessor> logger)
    {
        _logger = logger;
    }

    public Task Handle(BalanceUpdatedExternalEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("BalanceUpdatedExternalEvent received: \n {Data}",
            JsonSerializer.Serialize(notification, new JsonSerializerOptions()
            {
                WriteIndented = true
            }));
        return Task.CompletedTask;
    }
}