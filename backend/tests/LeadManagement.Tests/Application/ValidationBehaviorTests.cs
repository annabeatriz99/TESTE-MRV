using FluentValidation;
using LeadManagement.Application.Common.Behaviors;
using LeadManagement.Application.Leads.Commands.CreateLead;

namespace LeadManagement.Tests.Application;

public sealed class ValidationBehaviorTests
{
    private readonly ValidationBehavior<CreateLeadCommand, int> _behavior = new([new CreateLeadCommandValidator()]);

    [Fact]
    public async Task Handle_WhenRequestIsInvalid_ThrowsWithoutCallingTheHandler()
    {
        var command = new CreateLeadCommand("", null, "", "invalid", "", "", "", -1m);
        var handlerCalled = false;

        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            _behavior.Handle(command, _ => { handlerCalled = true; return Task.FromResult(1); }, CancellationToken.None));

        Assert.False(handlerCalled);
        Assert.Contains(exception.Errors, failure => failure.PropertyName == nameof(CreateLeadCommand.ContactEmail));
    }

    [Fact]
    public async Task Handle_WhenRequestIsValid_CallsTheHandler()
    {
        var command = new CreateLeadCommand(
            "Laura", null, "0412000111", "laura.smith@example.com", "Bondi 2026", "Electricians", "Install downlights", 180m);

        var result = await _behavior.Handle(command, _ => Task.FromResult(6_000_000), CancellationToken.None);

        Assert.Equal(6_000_000, result);
    }
}
