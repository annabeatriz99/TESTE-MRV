using LeadManagement.Domain.Common;
using LeadManagement.Domain.Leads;
using LeadManagement.Infrastructure.EventSourcing;
using LeadManagement.Infrastructure.Persistence;

namespace LeadManagement.Infrastructure.Leads;

internal sealed class LeadReadModelProjection(LeadManagementDbContext dbContext) : IProjection
{
    public Task ProjectAsync(IDomainEvent @event, CancellationToken cancellationToken) => @event switch
    {
        LeadCreated created => AddAsync(created),
        LeadAccepted accepted => UpdateAsync(accepted.LeadId, lead =>
        {
            lead.Status = LeadStatus.Accepted;
            lead.Price = accepted.FinalPrice;
            lead.StatusChangedAt = accepted.OccurredAt;
        }, cancellationToken),
        LeadDeclined declined => UpdateAsync(declined.LeadId, lead =>
        {
            lead.Status = LeadStatus.Declined;
            lead.StatusChangedAt = declined.OccurredAt;
        }, cancellationToken),
        _ => Task.CompletedTask
    };

    private Task AddAsync(LeadCreated created)
    {
        dbContext.Leads.Add(new LeadReadModel
        {
            Id = created.LeadId,
            ContactFirstName = created.Contact.FirstName,
            ContactLastName = created.Contact.LastName,
            ContactPhoneNumber = created.Contact.PhoneNumber,
            ContactEmail = created.Contact.Email,
            Suburb = created.Suburb,
            Category = created.Category,
            Description = created.Description,
            Price = created.Price,
            Status = LeadStatus.New,
            CreatedAt = created.OccurredAt
        });

        return Task.CompletedTask;
    }

    private async Task UpdateAsync(int leadId, Action<LeadReadModel> update, CancellationToken cancellationToken)
    {
        var lead = await dbContext.Leads.FindAsync([leadId], cancellationToken)
            ?? throw new InvalidOperationException($"Read model for lead {leadId} was not found.");

        update(lead);
    }
}
