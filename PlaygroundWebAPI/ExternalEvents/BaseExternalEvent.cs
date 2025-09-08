namespace PlaygroundWebAPI.ExternalEvents;

public abstract class BaseExternalEvent
{
    public required string SubscriptionId { get; init; }
    public required string SchemaVersion { get; init; }
    public required string SentAt { get; init; }

    public const string TypeDiscriminatorPropertyName = "event_type";
}