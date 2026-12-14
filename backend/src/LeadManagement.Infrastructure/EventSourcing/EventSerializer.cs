using System.Text.Json;
using LeadManagement.Domain.Common;

namespace LeadManagement.Infrastructure.EventSourcing;

internal static class EventSerializer
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static readonly Dictionary<string, Type> EventTypes = typeof(IDomainEvent).Assembly
        .GetTypes()
        .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsAssignableTo(typeof(IDomainEvent)))
        .ToDictionary(type => type.Name);

    public static StoredEvent Serialize(int aggregateId, int version, IDomainEvent @event) => new()
    {
        AggregateId = aggregateId,
        Version = version,
        EventType = @event.GetType().Name,
        Payload = JsonSerializer.Serialize(@event, @event.GetType(), JsonOptions),
        OccurredAt = @event.OccurredAt
    };

    public static IDomainEvent Deserialize(StoredEvent storedEvent)
    {
        if (!EventTypes.TryGetValue(storedEvent.EventType, out var eventType))
            throw new InvalidOperationException($"Unknown event type '{storedEvent.EventType}'.");

        return (IDomainEvent)(JsonSerializer.Deserialize(storedEvent.Payload, eventType, JsonOptions)
            ?? throw new InvalidOperationException($"Event {storedEvent.Id} has an empty payload."));
    }
}
