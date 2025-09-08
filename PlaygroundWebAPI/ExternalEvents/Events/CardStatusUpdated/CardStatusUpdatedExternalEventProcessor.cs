using System.Text.Json;
using MediatR;

namespace PlaygroundWebAPI.ExternalEvents.Events.CardStatusUpdated;

public sealed class CardStatusUpdatedExternalEventProcessor : INotificationHandler<CardStatusUpdatedExternalEvent>
{
    private readonly ILogger<CardStatusUpdatedExternalEventProcessor> _logger;

    public CardStatusUpdatedExternalEventProcessor(
        ILogger<CardStatusUpdatedExternalEventProcessor> logger)
    {
        _logger = logger;
    }

    public Task Handle(CardStatusUpdatedExternalEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("CardStatusUpdatedExternalEvent received: \n {Data}", JsonSerializer.Serialize(notification, 
            new JsonSerializerOptions()
            {
                WriteIndented = true
            }));
        return Task.CompletedTask;
    }
}