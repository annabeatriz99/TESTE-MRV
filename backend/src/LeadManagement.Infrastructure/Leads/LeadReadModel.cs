using LeadManagement.Domain.Leads;

namespace LeadManagement.Infrastructure.Leads;

public sealed class LeadReadModel
{
    public int Id { get; init; }

    public required string ContactFirstName { get; init; }

    public required string ContactLastName { get; init; }

    public required string ContactPhoneNumber { get; init; }

    public required string ContactEmail { get; init; }

    public required string Suburb { get; init; }

    public required string Category { get; init; }

    public required string Description { get; init; }

    public decimal Price { get; set; }

    public LeadStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? StatusChangedAt { get; set; }
}
