namespace PlaygroundWebAPI.ExternalEvents.Events.CardStatusUpdated;

public readonly struct CardStatusUpdatedExternalEventData
{
    public required CardStatusUpdatedResource Resource { get; init; }
    public required string CardStatus { get; init; }
    public required string ChangedBy { get; init; }
    public required string OccurredAt { get; init; }
}

public readonly struct CardStatusUpdatedResource
{
    public required int ProfileId { get; init; }
    public required string ClientId { get; init; }
    public required string CardToken { get; init; }
    public required string Type { get; init; }
}