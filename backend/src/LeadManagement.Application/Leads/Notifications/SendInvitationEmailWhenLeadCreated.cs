using LeadManagement.Application.Common.Email;
using LeadManagement.Domain.Leads;
using MediatR;

namespace LeadManagement.Application.Leads.Notifications;

public sealed class SendInvitationEmailWhenLeadCreated(IEmailSender emailSender) : INotificationHandler<LeadCreated>
{
    public Task Handle(LeadCreated notification, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(notification.Contact.Email))
            return Task.CompletedTask;

        var body = $"""
            Hi {notification.Contact.FirstName},

            Your {notification.Category} job in {notification.Suburb} was registered with Job ID {notification.LeadId} and sent as a lead invitation.

            Job description: {notification.Description}
            """;

        var message = new EmailMessage(
            notification.Contact.Email,
            $"Your job request {notification.LeadId} was sent as a lead invitation",
            body);

        return emailSender.SendAsync(message, cancellationToken);
    }
}
