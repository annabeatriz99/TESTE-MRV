using LeadManagement.Domain.Leads;
using MediatR;

namespace LeadManagement.Application.Leads.Commands.CreateLead;

public sealed class CreateLeadCommandHandler(ILeadRepository leads, TimeProvider timeProvider)
    : IRequestHandler<CreateLeadCommand, int>
{
    public async Task<int> Handle(CreateLeadCommand command, CancellationToken cancellationToken)
    {
        var contact = new Contact(
            command.ContactFirstName,
            command.ContactLastName,
            command.ContactPhoneNumber,
            command.ContactEmail);

        var lead = Lead.Create(
            await leads.NextIdAsync(cancellationToken),
            contact,
            command.Suburb,
            command.Category,
            command.Description,
            command.Price,
            timeProvider.GetUtcNow());

        await leads.SaveAsync(lead, cancellationToken);

        return lead.Id;
    }
}
