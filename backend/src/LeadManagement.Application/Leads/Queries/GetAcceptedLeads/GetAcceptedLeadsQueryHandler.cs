using MediatR;

namespace LeadManagement.Application.Leads.Queries.GetAcceptedLeads;

public sealed class GetAcceptedLeadsQueryHandler(ILeadQueries queries)
    : IRequestHandler<GetAcceptedLeadsQuery, IReadOnlyList<AcceptedLeadDto>>
{
    public Task<IReadOnlyList<AcceptedLeadDto>> Handle(GetAcceptedLeadsQuery query, CancellationToken cancellationToken) =>
        queries.GetAcceptedAsync(cancellationToken);
}
