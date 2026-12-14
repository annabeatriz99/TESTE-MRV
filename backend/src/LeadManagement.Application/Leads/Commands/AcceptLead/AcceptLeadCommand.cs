using MediatR;

namespace LeadManagement.Application.Leads.Commands.AcceptLead;

public sealed record AcceptLeadCommand(int LeadId) : IRequest;
