using LeadManagement.Domain.Leads;
using LeadManagement.Infrastructure.EventSourcing;
using LeadManagement.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LeadManagement.Infrastructure.Leads;

internal sealed class EventSourcedLeadRepository(
    LeadManagementDbContext dbContext,
    EventStore eventStore,
    IPublisher publisher) : ILeadRepository
{
    private const string NextIdSql = "SELECT NEXT VALUE FOR " + LeadManagementDbContext.LeadIdSequence + " AS Value";

    public async Task<int> NextIdAsync(CancellationToken cancellationToken)
    {
        var ids = await dbContext.Database.SqlQueryRaw<int>(NextIdSql).ToListAsync(cancellationToken);
        return ids.Single();
    }

    public async Task<Lead?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var history = await eventStore.LoadAsync(id, cancellationToken);

        return history.Count == 0 ? null : Lead.FromHistory(history);
    }

    public async Task SaveAsync(Lead lead, CancellationToken cancellationToken)
    {
        var events = lead.UncommittedEvents.ToArray();
        if (events.Length == 0)
            return;

        await eventStore.AppendAsync(lead.Id, lead.Version, events, cancellationToken);
        lead.MarkEventsAsCommitted();

        foreach (var @event in events)
            await publisher.Publish(@event, cancellationToken);
    }
}
