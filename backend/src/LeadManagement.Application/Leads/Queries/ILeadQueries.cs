namespace LeadManagement.Application.Leads.Queries;

public interface ILeadQueries
{
    Task<IReadOnlyList<InvitedLeadDto>> GetInvitedAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<AcceptedLeadDto>> GetAcceptedAsync(CancellationToken cancellationToken);
}
