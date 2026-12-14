using LeadManagement.Domain.Common;
using LeadManagement.Domain.Leads;
using LeadManagement.Infrastructure.EventSourcing;
using LeadManagement.Infrastructure.Leads;
using LeadManagement.Infrastructure.Persistence;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace LeadManagement.Tests.Infrastructure;

public sealed class EventSourcedLeadRepositoryTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly IPublisher _publisher = Substitute.For<IPublisher>();

    public EventSourcedLeadRepositoryTests()
    {
        _connection.Open();
        using var dbContext = CreateDbContext();
        dbContext.Database.EnsureCreated();
    }

    [Fact]
    public async Task SaveAsync_StoresEventsAndProjectsReadModel()
    {
        var lead = LeadFactory.NewLead(price: 650m);
        lead.Accept(Now);

        await SaveAsync(lead);

        await using var dbContext = CreateDbContext();
        var events = await dbContext.Events.OrderBy(storedEvent => storedEvent.Version).ToListAsync();
        Assert.Equal([nameof(LeadCreated), nameof(LeadAccepted)], events.Select(storedEvent => storedEvent.EventType));
        Assert.Equal([1, 2], events.Select(storedEvent => storedEvent.Version));

        var readModel = await dbContext.Leads.SingleAsync();
        Assert.Equal(LeadStatus.Accepted, readModel.Status);
        Assert.Equal(585m, readModel.Price);
        Assert.Equal("Turner", readModel.ContactLastName);
    }

    [Fact]
    public async Task GetByIdAsync_RebuildsLeadFromStoredEvents()
    {
        await SaveAsync(LeadFactory.NewLead());

        await using var dbContext = CreateDbContext();
        var lead = await CreateRepository(dbContext).GetByIdAsync(5577421, CancellationToken.None);

        Assert.NotNull(lead);
        Assert.Equal(LeadStatus.New, lead.Status);
        Assert.Equal("bill.turner@example.com", lead.Contact.Email);
        Assert.Equal(1, lead.Version);
    }

    [Fact]
    public async Task GetByIdAsync_WhenLeadDoesNotExist_ReturnsNull()
    {
        await using var dbContext = CreateDbContext();

        Assert.Null(await CreateRepository(dbContext).GetByIdAsync(1, CancellationToken.None));
    }

    [Fact]
    public async Task SaveAsync_AppendsNewEventsToExistingStream()
    {
        await SaveAsync(LeadFactory.NewLead());

        await using (var dbContext = CreateDbContext())
        {
            var repository = CreateRepository(dbContext);
            var lead = (await repository.GetByIdAsync(5577421, CancellationToken.None))!;
            lead.Decline(Now);
            await repository.SaveAsync(lead, CancellationToken.None);
        }

        await using var verification = CreateDbContext();
        Assert.Equal([1, 2], await verification.Events.Select(storedEvent => storedEvent.Version).OrderBy(version => version).ToListAsync());
        Assert.Equal(LeadStatus.Declined, (await verification.Leads.SingleAsync()).Status);
    }

    [Fact]
    public async Task SaveAsync_PublishesEventsAfterCommitting()
    {
        var lead = LeadFactory.NewLead();
        lead.Accept(Now);

        await SaveAsync(lead);

        Assert.Empty(lead.UncommittedEvents);
        await _publisher.Received(1).Publish(Arg.Is<IDomainEvent>(@event => @event is LeadCreated), Arg.Any<CancellationToken>());
        await _publisher.Received(1).Publish(Arg.Is<IDomainEvent>(@event => @event is LeadAccepted), Arg.Any<CancellationToken>());
    }

    public void Dispose() => _connection.Dispose();

    private async Task SaveAsync(Lead lead)
    {
        await using var dbContext = CreateDbContext();
        await CreateRepository(dbContext).SaveAsync(lead, CancellationToken.None);
    }

    private EventSourcedLeadRepository CreateRepository(LeadManagementDbContext dbContext) =>
        new(dbContext, new EventStore(dbContext, [new LeadReadModelProjection(dbContext)]), _publisher);

    private LeadManagementDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<LeadManagementDbContext>().UseSqlite(_connection).Options);
}
