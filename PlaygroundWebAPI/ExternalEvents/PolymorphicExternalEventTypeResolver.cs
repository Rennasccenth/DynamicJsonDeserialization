using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using PlaygroundWebAPI.ExternalEvents.Events.CardStatusUpdated;

namespace PlaygroundWebAPI.ExternalEvents;

public sealed class PolymorphicExternalEventTypeResolver : DefaultJsonTypeInfoResolver
{
    /// <summary>
    /// Allow memorizing previously handled Types.
    /// </summary>
    private static readonly Dictionary<Type, JsonTypeInfo> JsonTypeInfoDictionary = new();

    /// <summary>
    /// Holds information about which internal definition should handle a given event_type value.
    /// <list type="bullet">
    ///     <item>
    ///         <term>cards#card-status-change</term>
    ///         <description> -> should be mapped to type <see cref="CardStatusUpdatedExternalEvent"/></description>
    ///     </item>
    /// </list>
    /// </summary>
    private readonly FrozenDictionary<EventTypeIdentifier, BaseExternalEvent> _externalEventsDictionary;
    
    private static readonly Type BaseExternalEventType = typeof(BaseExternalEvent);
    public PolymorphicExternalEventTypeResolver(IEnumerable<BaseExternalEvent> externalEvents)
    {
        _externalEventsDictionary = externalEvents
            .OfType<IIdentifiableExternalEvent>() 
            .ToFrozenDictionary(
                keySelector: knownExternalEvent => knownExternalEvent.EventTypeIdentifier,
                elementSelector: knownExternalEvent => (BaseExternalEvent) knownExternalEvent);
    }

    public override JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options)
    {
        // Memoization for previously processed types.
        if (JsonTypeInfoDictionary.TryGetValue(type, out JsonTypeInfo? memoizedJsonTypeInfo)) return memoizedJsonTypeInfo;
        
        JsonTypeInfo jsonTypeInfo = base.GetTypeInfo(type: type, options: options);

        if (jsonTypeInfo.Type == BaseExternalEventType)
        {
            IEnumerable<JsonDerivedType> jsonDerivedTypes = _externalEventsDictionary
                .Select(kv => new JsonDerivedType(
                    derivedType: kv.Value.GetType(),
                    typeDiscriminator: kv.Key.Value)
                );

            jsonTypeInfo.PolymorphismOptions = new JsonPolymorphismOptions
            {
                IgnoreUnrecognizedTypeDiscriminators = true,
                TypeDiscriminatorPropertyName = BaseExternalEvent.TypeDiscriminatorPropertyName,
                UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FailSerialization,
            };

            foreach (JsonDerivedType externalEventJsonDerivedType in jsonDerivedTypes)
            {
                jsonTypeInfo.PolymorphismOptions.DerivedTypes.Add(externalEventJsonDerivedType);
            }
        }
        
        JsonTypeInfoDictionary.TryAdd(type, jsonTypeInfo);
        return jsonTypeInfo;
    }
}