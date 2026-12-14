using MediatR;

namespace LeadManagement.Application.Leads.Queries.GetInvitedLeads;

public sealed class GetInvitedLeadsQueryHandler(ILeadQueries queries)
    : IRequestHandler<GetInvitedLeadsQuery, IReadOnlyList<InvitedLeadDto>>
{
    public Task<IReadOnlyList<InvitedLeadDto>> Handle(GetInvitedLeadsQuery query, CancellationToken cancellationToken) =>
        queries.GetInvitedAsync(cancellationToken);
}
