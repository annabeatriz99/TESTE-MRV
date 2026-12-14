using LeadManagement.Application.Leads.Queries;
using LeadManagement.Domain.Leads;
using LeadManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LeadManagement.Infrastructure.Leads;

internal sealed class LeadQueries(LeadManagementDbContext dbContext) : ILeadQueries
{
    public async Task<IReadOnlyList<InvitedLeadDto>> GetInvitedAsync(CancellationToken cancellationToken) =>
        await LeadsWithStatus(LeadStatus.New)
            .Select(lead => new InvitedLeadDto(
                lead.Id,
                lead.ContactFirstName,
                lead.CreatedAt,
                lead.Suburb,
                lead.Category,
                lead.Description,
                lead.Price))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<AcceptedLeadDto>> GetAcceptedAsync(CancellationToken cancellationToken) =>
        await LeadsWithStatus(LeadStatus.Accepted)
            .Select(lead => new AcceptedLeadDto(
                lead.Id,
                lead.ContactLastName == string.Empty
                    ? lead.ContactFirstName
                    : lead.ContactFirstName + " " + lead.ContactLastName,
                lead.ContactPhoneNumber,
                lead.ContactEmail,
                lead.CreatedAt,
                lead.Suburb,
                lead.Category,
                lead.Description,
                lead.Price))
            .ToListAsync(cancellationToken);

    private IQueryable<LeadReadModel> LeadsWithStatus(LeadStatus status) =>
        dbContext.Leads
            .AsNoTracking()
            .Where(lead => lead.Status == status)
            .OrderByDescending(lead => lead.CreatedAt);
}
