using LeadManagement.Application.Common.Exceptions;
using LeadManagement.Domain.Leads;
using MediatR;

namespace LeadManagement.Application.Leads.Commands.DeclineLead;

public sealed class DeclineLeadCommandHandler(ILeadRepository leads, TimeProvider timeProvider)
    : IRequestHandler<DeclineLeadCommand>
{
    public async Task Handle(DeclineLeadCommand command, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(command.LeadId, cancellationToken)
            ?? throw new NotFoundException(nameof(Lead), command.LeadId);

        lead.Decline(timeProvider.GetUtcNow());

        await leads.SaveAsync(lead, cancellationToken);
    }
}
