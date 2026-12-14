namespace LeadManagement.Application.Leads.Queries;

public sealed record AcceptedLeadDto(
    int Id,
    string ContactFullName,
    string ContactPhoneNumber,
    string ContactEmail,
    DateTimeOffset CreatedAt,
    string Suburb,
    string Category,
    string Description,
    decimal Price);
