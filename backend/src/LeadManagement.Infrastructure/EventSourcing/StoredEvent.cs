namespace LeadManagement.Infrastructure.EventSourcing;

public sealed class StoredEvent
{
    public long Id { get; init; }

    public int AggregateId { get; init; }

    public int Version { get; init; }

    public required string EventType { get; init; }

    public required string Payload { get; init; }

    public DateTimeOffset OccurredAt { get; init; }
}
