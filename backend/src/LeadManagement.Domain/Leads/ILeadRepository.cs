namespace LeadManagement.Domain.Leads;

public interface ILeadRepository
{
    Task<int> NextIdAsync(CancellationToken cancellationToken);

    Task<Lead?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task SaveAsync(Lead lead, CancellationToken cancellationToken);
}
