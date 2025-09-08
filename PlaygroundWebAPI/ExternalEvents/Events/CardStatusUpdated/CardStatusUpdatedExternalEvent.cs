namespace PlaygroundWebAPI.ExternalEvents.Events.CardStatusUpdated;

public sealed class CardStatusUpdatedExternalEvent : BaseExternalEvent, IIdentifiableExternalEvent
{
    public EventTypeIdentifier EventTypeIdentifier => "cards#card-status-change";
    public required CardStatusUpdatedExternalEventData Data { get; init; }
}
