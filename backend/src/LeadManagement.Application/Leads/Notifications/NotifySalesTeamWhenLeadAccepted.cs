using System.Globalization;
using LeadManagement.Application.Common.Email;
using LeadManagement.Domain.Leads;
using MediatR;
using Microsoft.Extensions.Options;

namespace LeadManagement.Application.Leads.Notifications;

public sealed class NotifySalesTeamWhenLeadAccepted(IEmailSender emailSender, IOptions<SalesTeamOptions> options)
    : INotificationHandler<LeadAccepted>
{
    public Task Handle(LeadAccepted notification, CancellationToken cancellationToken)
    {
        var body = string.Create(
            CultureInfo.InvariantCulture,
            $"""
            Lead {notification.LeadId} was accepted at {notification.OccurredAt:yyyy-MM-dd HH:mm:ss zzz}.
            Original price: ${notification.OriginalPrice:0.00}
            Final price: ${notification.FinalPrice:0.00}
            """);

        var message = new EmailMessage(options.Value.Email, $"Lead {notification.LeadId} accepted", body);

        return emailSender.SendAsync(message, cancellationToken);
    }
}
