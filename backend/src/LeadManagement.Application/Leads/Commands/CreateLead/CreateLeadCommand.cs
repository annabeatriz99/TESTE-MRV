using MediatR;

namespace LeadManagement.Application.Leads.Commands.CreateLead;

public sealed record CreateLeadCommand(
    string ContactFirstName,
    string? ContactLastName,
    string ContactPhoneNumber,
    string ContactEmail,
    string Suburb,
    string Category,
    string Description,
    decimal Price) : IRequest<int>;
