using MediatR;

namespace LeadManagement.Application.Leads.Commands.DeclineLead;

public sealed record DeclineLeadCommand(int LeadId) : IRequest;
