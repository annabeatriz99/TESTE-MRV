using LeadManagement.Application.Common.Exceptions;
using LeadManagement.Domain.Common;
using LeadManagement.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LeadManagement.Infrastructure.EventSourcing;

internal sealed class EventStore(LeadManagementDbContext dbContext, IEnumerable<IProjection> projections)
{
    private const int SqlServerUniqueIndexViolation = 2601;

    public async Task<IReadOnlyList<IDomainEvent>> LoadAsync(int aggregateId, CancellationToken cancellationToken)
    {
        var storedEvents = await dbContext.Events
            .AsNoTracking()
            .Where(storedEvent => storedEvent.AggregateId == aggregateId)
            .OrderBy(storedEvent => storedEvent.Version)
            .ToListAsync(cancellationToken);

        return storedEvents.Select(EventSerializer.Deserialize).ToList();
    }

    public async Task AppendAsync(
        int aggregateId,
        int expectedVersion,
        IReadOnlyList<IDomainEvent> events,
        CancellationToken cancellationToken)
    {
        var version = expectedVersion;

        foreach (var @event in events)
        {
            dbContext.Events.Add(EventSerializer.Serialize(aggregateId, ++version, @event));

            foreach (var projection in projections)
                await projection.ProjectAsync(@event, cancellationToken);
        }

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: SqlServerUniqueIndexViolation })
        {
            throw new ConcurrencyConflictException(
                $"Aggregate {aggregateId} was modified by another operation. Reload it and try again.",
                exception);
        }
    }
}
