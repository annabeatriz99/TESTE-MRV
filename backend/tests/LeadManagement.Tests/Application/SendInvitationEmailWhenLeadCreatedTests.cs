using LeadManagement.Application.Common.Email;
using LeadManagement.Application.Leads.Notifications;
using LeadManagement.Domain.Leads;
using NSubstitute;

namespace LeadManagement.Tests.Application;

public sealed class SendInvitationEmailWhenLeadCreatedTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);

    private readonly IEmailSender _emailSender = Substitute.For<IEmailSender>();

    [Fact]
    public async Task Handle_SendsInvitationToTheContact()
    {
        var handler = new SendInvitationEmailWhenLeadCreated(_emailSender);
        var contact = new Contact("Laura", "Smith", "0412000111", "laura.smith@example.com");

        await handler.Handle(
            new LeadCreated(6_000_000, contact, "Bondi 2026", "Electricians", "Install 6 LED downlights", 180m, Now),
            CancellationToken.None);

        await _emailSender.Received(1).SendAsync(
            Arg.Is<EmailMessage>(message =>
                message.To == "laura.smith@example.com" &&
                message.Subject == "Your job request 6000000 was sent as a lead invitation" &&
                message.Body.Contains("Hi Laura,") &&
                message.Body.Contains("Electricians job in Bondi 2026")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenContactHasNoEmail_DoesNotSendAnything()
    {
        var handler = new SendInvitationEmailWhenLeadCreated(_emailSender);
        var contact = new Contact("Pete", null, "0412345678", null);

        await handler.Handle(
            new LeadCreated(5141895, contact, "Carramar 6031", "General Building Work", "Plaster walls", 26m, Now),
            CancellationToken.None);

        await _emailSender.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }
}
