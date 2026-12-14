using MediatR;

namespace LeadManagement.Application.Leads.Queries.GetAcceptedLeads;

public sealed record GetAcceptedLeadsQuery : IRequest<IReadOnlyList<AcceptedLeadDto>>;
