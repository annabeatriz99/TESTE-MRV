using LeadManagement.Domain.Common;

namespace LeadManagement.Domain.Leads;

public sealed record LeadCreated(
    int LeadId,
    Contact Contact,
    string Suburb,
    string Category,
    string Description,
    decimal Price,
    DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record LeadAccepted(
    int LeadId,
    decimal OriginalPrice,
    decimal FinalPrice,
    DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record LeadDeclined(
    int LeadId,
    DateTimeOffset OccurredAt) : IDomainEvent;
