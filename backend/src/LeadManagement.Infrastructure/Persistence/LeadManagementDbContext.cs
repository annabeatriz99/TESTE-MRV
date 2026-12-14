using LeadManagement.Infrastructure.EventSourcing;
using LeadManagement.Infrastructure.Leads;
using Microsoft.EntityFrameworkCore;

namespace LeadManagement.Infrastructure.Persistence;

public sealed class LeadManagementDbContext(DbContextOptions<LeadManagementDbContext> options) : DbContext(options)
{
    public const string LeadIdSequence = "LeadIds";

    public DbSet<StoredEvent> Events => Set<StoredEvent>();

    public DbSet<LeadReadModel> Leads => Set<LeadReadModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        if (Database.IsSqlServer())
            modelBuilder.HasSequence<int>(LeadIdSequence).StartsAt(6_000_000);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LeadManagementDbContext).Assembly);
    }
}
