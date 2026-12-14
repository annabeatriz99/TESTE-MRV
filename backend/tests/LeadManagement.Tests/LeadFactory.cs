using LeadManagement.Domain.Leads;

namespace LeadManagement.Tests;

internal static class LeadFactory
{
    public static readonly DateTimeOffset CreatedAt = new(2026, 1, 4, 14, 37, 0, TimeSpan.Zero);

    public static Lead NewLead(decimal price = 62m, int id = 5577421) =>
        Lead.Create(
            id,
            new Contact("Bill", "Turner", "0423456789", "bill.turner@example.com"),
            "Yanderra 2574",
            "Painters",
            "Need to paint 2 aluminum windows and a sliding glass door",
            price,
            CreatedAt);

    public static Lead PersistedLead(decimal price = 62m, int id = 5577421)
    {
        var lead = NewLead(price, id);
        lead.MarkEventsAsCommitted();
        return lead;
    }
}
