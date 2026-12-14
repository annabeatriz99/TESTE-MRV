namespace LeadManagement.Application.Leads.Queries;

public sealed record InvitedLeadDto(
    int Id,
    string ContactFirstName,
    DateTimeOffset CreatedAt,
    string Suburb,
    string Category,
    string Description,
    decimal Price);
