using System.Collections.Immutable;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace PlaygroundWebAPI.ExternalEvents;

public static class ExternalEventsInstaller
{
    public static IServiceCollection AddExternalEvents(this IServiceCollection services)
    {
        // Retrieves all types implementing IIdentifiableExternalEvent and also are a BaseExternalEvent child
        ImmutableList<Type> identifiableExternalEvents = Assembly
            .GetCallingAssembly()
            .GetTypes() 
            .Where(evaluatingType =>
            {
                bool isIIdentifiableExternalEvent = evaluatingType.GetInterfaces().Contains(typeof(IIdentifiableExternalEvent));
                bool isBaseExternalEvent = evaluatingType.GetTypeInfo().IsAssignableTo(typeof(BaseExternalEvent));
                return isBaseExternalEvent && isIIdentifiableExternalEvent;
            }).ToImmutableList();

        // Register all the external event type as BaseExternalEvent and IIdentifiableExternalEvent instances in D.I.
        Dictionary<EventTypeIdentifier, Type> registeredExternalEventsMap = [];
        identifiableExternalEvents
            .ForEach(knownExternalEvent =>
            {
                if (!typeof(IIdentifiableExternalEvent).IsAssignableFrom(knownExternalEvent)) return;

                IIdentifiableExternalEvent identifiableExternalEvent = (IIdentifiableExternalEvent) Activator.CreateInstance(knownExternalEvent)!;
                EventTypeIdentifier eventTypeIdentifier = identifiableExternalEvent.EventTypeIdentifier;

                if (registeredExternalEventsMap.TryGetValue(eventTypeIdentifier, out Type? existingRegisteredExternalEvent))
                {
                    string errorMessage =
                        $"The event \"{eventTypeIdentifier.ToString()}\" from class \"{knownExternalEvent.Name}\" was previously registered by another external event named \"{existingRegisteredExternalEvent.Name}\". " +
                        $"Make sure only one type register an event type value.";
                    throw new InvalidOperationException(errorMessage);
                }

                services.Add(new ServiceDescriptor(typeof(BaseExternalEvent), knownExternalEvent, ServiceLifetime.Singleton));
                services.Add(new ServiceDescriptor(typeof(IIdentifiableExternalEvent), knownExternalEvent, ServiceLifetime.Singleton));
                registeredExternalEventsMap.Add(eventTypeIdentifier, knownExternalEvent);
            });
        
        services.TryAddSingleton<PolymorphicExternalEventTypeResolver>();
        
        return services;
    }
}