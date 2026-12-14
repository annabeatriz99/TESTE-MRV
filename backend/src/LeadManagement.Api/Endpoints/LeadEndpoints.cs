using LeadManagement.Application.Leads.Commands.AcceptLead;
using LeadManagement.Application.Leads.Commands.CreateLead;
using LeadManagement.Application.Leads.Commands.DeclineLead;
using LeadManagement.Application.Leads.Queries;
using LeadManagement.Application.Leads.Queries.GetAcceptedLeads;
using LeadManagement.Application.Leads.Queries.GetInvitedLeads;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LeadManagement.Api.Endpoints;

public static class LeadEndpoints
{
    public static IEndpointRouteBuilder MapLeadEndpoints(this IEndpointRouteBuilder app)
    {
        var leads = app.MapGroup("/api/leads").WithTags("Leads");

        leads.MapGet("/invited", GetInvitedLeads);
        leads.MapGet("/accepted", GetAcceptedLeads);

        leads.MapPost("/", CreateLead)
            .ProducesValidationProblem();

        leads.MapPost("/{id:int}/accept", AcceptLead)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        leads.MapPost("/{id:int}/decline", DeclineLead)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }

    private static async Task<Ok<IReadOnlyList<InvitedLeadDto>>> GetInvitedLeads(ISender sender, CancellationToken cancellationToken) =>
        TypedResults.Ok(await sender.Send(new GetInvitedLeadsQuery(), cancellationToken));

    private static async Task<Ok<IReadOnlyList<AcceptedLeadDto>>> GetAcceptedLeads(ISender sender, CancellationToken cancellationToken) =>
        TypedResults.Ok(await sender.Send(new GetAcceptedLeadsQuery(), cancellationToken));

    private static async Task<Created<CreatedLeadResponse>> CreateLead(
        CreateLeadCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);
        return TypedResults.Created((string?)null, new CreatedLeadResponse(id));
    }

    private static async Task<NoContent> AcceptLead(int id, ISender sender, CancellationToken cancellationToken)
    {
        await sender.Send(new AcceptLeadCommand(id), cancellationToken);
        return TypedResults.NoContent();
    }

    private static async Task<NoContent> DeclineLead(int id, ISender sender, CancellationToken cancellationToken)
    {
        await sender.Send(new DeclineLeadCommand(id), cancellationToken);
        return TypedResults.NoContent();
    }
}
