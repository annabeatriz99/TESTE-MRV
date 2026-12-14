using LeadManagement.Application.Common.Email;
using LeadManagement.Application.Leads.Notifications;
using LeadManagement.Domain.Leads;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace LeadManagement.Tests.Application;

public sealed class NotifySalesTeamWhenLeadAcceptedTests
{
    [Fact]
    public async Task Handle_SendsEmailToSalesTeam()
    {
        var emailSender = Substitute.For<IEmailSender>();
        var handler = new NotifySalesTeamWhenLeadAccepted(emailSender, Options.Create(new SalesTeamOptions()));
        var acceptedAt = new DateTimeOffset(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);

        await handler.Handle(new LeadAccepted(5601348, 650m, 585m, acceptedAt), CancellationToken.None);

        await emailSender.Received(1).SendAsync(
            Arg.Is<EmailMessage>(message =>
                message.To == "vendas@test.com" &&
                message.Subject == "Lead 5601348 accepted" &&
                message.Body.Contains("Original price: $650.00") &&
                message.Body.Contains("Final price: $585.00")),
            Arg.Any<CancellationToken>());
    }
}
