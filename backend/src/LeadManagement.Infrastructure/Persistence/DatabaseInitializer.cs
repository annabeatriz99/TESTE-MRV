using LeadManagement.Infrastructure.EventSourcing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LeadManagement.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<LeadManagementDbContext>();

        await dbContext.Database.MigrateAsync(cancellationToken);

        if (await dbContext.Events.AnyAsync(cancellationToken))
            return;

        var eventStore = scope.ServiceProvider.GetRequiredService<EventStore>();
        var now = scope.ServiceProvider.GetRequiredService<TimeProvider>().GetUtcNow();

        foreach (var lead in LeadSeedData.Create(now))
            await eventStore.AppendAsync(lead.Id, lead.Version, lead.UncommittedEvents, cancellationToken);
    }
}
