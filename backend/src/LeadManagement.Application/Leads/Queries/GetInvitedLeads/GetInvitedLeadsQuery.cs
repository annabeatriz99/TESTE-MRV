using MediatR;

namespace LeadManagement.Application.Leads.Queries.GetInvitedLeads;

public sealed record GetInvitedLeadsQuery : IRequest<IReadOnlyList<InvitedLeadDto>>;
