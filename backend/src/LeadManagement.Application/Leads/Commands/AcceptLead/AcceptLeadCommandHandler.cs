using LeadManagement.Application.Common.Exceptions;
using LeadManagement.Domain.Leads;
using MediatR;

namespace LeadManagement.Application.Leads.Commands.AcceptLead;

public sealed class AcceptLeadCommandHandler(ILeadRepository leads, TimeProvider timeProvider)
    : IRequestHandler<AcceptLeadCommand>
{
    public async Task Handle(AcceptLeadCommand command, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(command.LeadId, cancellationToken)
            ?? throw new NotFoundException(nameof(Lead), command.LeadId);

        lead.Accept(timeProvider.GetUtcNow());

        await leads.SaveAsync(lead, cancellationToken);
    }
}
