using LeadManagement.Domain.Common;

namespace LeadManagement.Infrastructure.EventSourcing;

internal interface IProjection
{
    Task ProjectAsync(IDomainEvent @event, CancellationToken cancellationToken);
}
