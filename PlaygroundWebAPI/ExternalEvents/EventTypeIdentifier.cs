using System.Diagnostics.CodeAnalysis;

namespace PlaygroundWebAPI.ExternalEvents;

/// <summary>
/// Identifies an EventType
/// </summary>
public readonly record struct EventTypeIdentifier : IEqualityComparer<EventTypeIdentifier>
{
    public required string Value { get; init; }

    [SetsRequiredMembers]
    private EventTypeIdentifier(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }
    
    public static implicit operator EventTypeIdentifier(string strValue) => new(strValue);
    
    public static implicit operator string(EventTypeIdentifier identifier) => identifier.Value;

    public bool Equals(EventTypeIdentifier x, EventTypeIdentifier y) => x.Value == y.Value;

    public int GetHashCode(EventTypeIdentifier obj) => obj.Value.GetHashCode();
    
    public override string ToString() => Value;
}