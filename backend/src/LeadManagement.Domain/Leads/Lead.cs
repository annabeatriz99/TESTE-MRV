using LeadManagement.Domain.Common;

namespace LeadManagement.Domain.Leads;

public sealed class Lead : EventSourcedAggregate<int>
{
    public const decimal DiscountThreshold = 500m;
    public const decimal DiscountRate = 0.10m;

    private Lead()
    {
    }

    public Contact Contact { get; private set; } = null!;

    public string Suburb { get; private set; } = string.Empty;

    public string Category { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public LeadStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public static Lead Create(
        int id,
        Contact contact,
        string suburb,
        string category,
        string description,
        decimal price,
        DateTimeOffset createdAt)
    {
        if (id <= 0)
            throw new DomainException("Lead id must be a positive number.");

        if (price < 0)
            throw new DomainException("Lead price cannot be negative.");

        ArgumentNullException.ThrowIfNull(contact);

        var lead = new Lead();
        lead.Raise(new LeadCreated(
            id,
            contact,
            Required(suburb, nameof(Suburb)),
            Required(category, nameof(Category)),
            Required(description, nameof(Description)),
            price,
            createdAt));
        return lead;
    }

    public static Lead FromHistory(IEnumerable<IDomainEvent> history)
    {
        var lead = new Lead();
        lead.LoadFromHistory(history);
        return lead;
    }

    public void Accept(DateTimeOffset acceptedAt)
    {
        EnsureIsNew();
        Raise(new LeadAccepted(Id, Price, PriceAfterDiscount(), acceptedAt));
    }

    public void Decline(DateTimeOffset declinedAt)
    {
        EnsureIsNew();
        Raise(new LeadDeclined(Id, declinedAt));
    }

    protected override void Apply(IDomainEvent @event)
    {
        switch (@event)
        {
            case LeadCreated created:
                Id = created.LeadId;
                Contact = created.Contact;
                Suburb = created.Suburb;
                Category = created.Category;
                Description = created.Description;
                Price = created.Price;
                Status = LeadStatus.New;
                CreatedAt = created.OccurredAt;
                break;
            case LeadAccepted accepted:
                Price = accepted.FinalPrice;
                Status = LeadStatus.Accepted;
                break;
            case LeadDeclined:
                Status = LeadStatus.Declined;
                break;
            default:
                throw new InvalidOperationException($"Unsupported event '{@event.GetType().Name}' for {nameof(Lead)}.");
        }
    }

    private decimal PriceAfterDiscount() =>
        Price > DiscountThreshold
            ? decimal.Round(Price * (1 - DiscountRate), 2, MidpointRounding.AwayFromZero)
            : Price;

    private static string Required(string value, string fieldName) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new DomainException($"Lead {fieldName.ToLowerInvariant()} is required.")
            : value.Trim();

    private void EnsureIsNew()
    {
        if (Status != LeadStatus.New)
            throw new DomainException($"Lead {Id} has already been {Status.ToString().ToLowerInvariant()}.");
    }
}
