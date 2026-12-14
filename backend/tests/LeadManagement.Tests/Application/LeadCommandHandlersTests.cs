using LeadManagement.Application.Common.Exceptions;
using LeadManagement.Application.Leads.Commands.AcceptLead;
using LeadManagement.Application.Leads.Commands.CreateLead;
using LeadManagement.Application.Leads.Commands.DeclineLead;
using LeadManagement.Domain.Leads;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace LeadManagement.Tests.Application;

public sealed class LeadCommandHandlersTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);

    private readonly ILeadRepository _repository = Substitute.For<ILeadRepository>();
    private readonly FakeTimeProvider _timeProvider = new(Now);

    [Fact]
    public async Task CreateLead_CreatesNewLeadWithGeneratedId()
    {
        _repository.NextIdAsync(Arg.Any<CancellationToken>()).Returns(6_000_000);
        var handler = new CreateLeadCommandHandler(_repository, _timeProvider);
        var command = new CreateLeadCommand(
            "Laura", "Smith", "0412000111", "laura.smith@example.com",
            "Bondi 2026", "Electricians", "Install 6 LED downlights", 180m);

        var id = await handler.Handle(command, CancellationToken.None);

        Assert.Equal(6_000_000, id);
        await _repository.Received(1).SaveAsync(
            Arg.Is<Lead>(lead =>
                lead.Id == 6_000_000 &&
                lead.Status == LeadStatus.New &&
                lead.Contact.Email == "laura.smith@example.com" &&
                lead.Category == "Electricians" &&
                lead.Price == 180m &&
                lead.CreatedAt == Now),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AcceptLead_AcceptsAndSavesTheLead()
    {
        var lead = LeadFactory.PersistedLead(price: 650m);
        _repository.GetByIdAsync(lead.Id, Arg.Any<CancellationToken>()).Returns(lead);
        var handler = new AcceptLeadCommandHandler(_repository, _timeProvider);

        await handler.Handle(new AcceptLeadCommand(lead.Id), CancellationToken.None);

        Assert.Equal(LeadStatus.Accepted, lead.Status);
        Assert.Equal(585m, lead.Price);
        Assert.Equal(Now, Assert.IsType<LeadAccepted>(Assert.Single(lead.UncommittedEvents)).OccurredAt);
        await _repository.Received(1).SaveAsync(lead, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeclineLead_DeclinesAndSavesTheLead()
    {
        var lead = LeadFactory.PersistedLead();
        _repository.GetByIdAsync(lead.Id, Arg.Any<CancellationToken>()).Returns(lead);
        var handler = new DeclineLeadCommandHandler(_repository, _timeProvider);

        await handler.Handle(new DeclineLeadCommand(lead.Id), CancellationToken.None);

        Assert.Equal(LeadStatus.Declined, lead.Status);
        await _repository.Received(1).SaveAsync(lead, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AcceptLead_WhenLeadDoesNotExist_ThrowsNotFound()
    {
        var handler = new AcceptLeadCommandHandler(_repository, _timeProvider);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(new AcceptLeadCommand(42), CancellationToken.None));
        await _repository.DidNotReceiveWithAnyArgs().SaveAsync(default!, default);
    }

    [Fact]
    public async Task DeclineLead_WhenLeadDoesNotExist_ThrowsNotFound()
    {
        var handler = new DeclineLeadCommandHandler(_repository, _timeProvider);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(new DeclineLeadCommand(42), CancellationToken.None));
        await _repository.DidNotReceiveWithAnyArgs().SaveAsync(default!, default);
    }
}
