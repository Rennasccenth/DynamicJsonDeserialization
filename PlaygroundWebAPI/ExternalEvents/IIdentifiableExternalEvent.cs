using MediatR;

namespace PlaygroundWebAPI.ExternalEvents;

public interface IIdentifiableExternalEvent : INotification
{
    public EventTypeIdentifier EventTypeIdentifier { get; }
}