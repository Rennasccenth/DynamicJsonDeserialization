namespace PlaygroundWebAPI.ExternalEvents.Events.BalanceUpdated;

public sealed class BalanceUpdatedExternalEvent : BaseExternalEvent, IIdentifiableExternalEvent
{
    public EventTypeIdentifier EventTypeIdentifier => "balances#update";
    public required BalanceUpdatedExternalEventData Data { get; init; }
}