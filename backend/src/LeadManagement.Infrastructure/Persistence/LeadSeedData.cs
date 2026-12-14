using LeadManagement.Domain.Leads;

namespace LeadManagement.Infrastructure.Persistence;

internal static class LeadSeedData
{
    public static IEnumerable<Lead> Create(DateTimeOffset now)
    {
        yield return Lead.Create(
            5577421,
            new Contact("Bill", "Turner", "0423456789", "bill.turner@example.com"),
            "Yanderra 2574",
            "Painters",
            "Need to paint 2 aluminum windows and a sliding glass door",
            62.00m,
            now.AddHours(-2));

        yield return Lead.Create(
            5588872,
            new Contact("Craig", "Mitchell", "0434567890", "craig.mitchell@example.com"),
            "Woolooware 2230",
            "Interior Painters",
            "internal walls 3 colours",
            49.00m,
            now.AddHours(-3).AddMinutes(-22));

        yield return Lead.Create(
            5601348,
            new Contact("Amanda", "Clarke", "0445678901", "amanda.clarke@example.com"),
            "Bondi Beach 2026",
            "Bathroom Renovations",
            "Complete bathroom renovation: remove old tiles, waterproofing, new vanity and frameless shower screen.",
            650.00m,
            now.AddDays(-1));

        yield return Lead.Create(
            5609952,
            new Contact("Sophie", "Nguyen", "0456789012", "sophie.nguyen@example.com"),
            "Manly 2095",
            "Landscaping",
            "Design and build a small backyard garden with irrigation and paving.",
            520.00m,
            now.AddDays(-2));

        var pete = Lead.Create(
            5141895,
            new Contact("Pete", null, "0412345678", "fake@mailinator.com"),
            "Carramar 6031",
            "General Building Work",
            "Plaster exposed brick walls (see photos), square off 2 archways (see photos), and expand pantry (see photos).",
            26.00m,
            new DateTimeOffset(2018, 9, 5, 10, 36, 0, TimeSpan.Zero));
        pete.Accept(pete.CreatedAt.AddHours(1));
        yield return pete;

        var chris = Lead.Create(
            5121931,
            new Contact("Chris", "Sanderson", "04987654321", "another.fake@hipmail.com"),
            "Quinns Rocks 6030",
            "Home Renovations",
            "There is a two story building at the front of the main house that's about 10x5 that would like to convert into self contained living area.",
            32.00m,
            new DateTimeOffset(2018, 8, 30, 11, 14, 0, TimeSpan.Zero));
        chris.Accept(chris.CreatedAt.AddHours(1));
        yield return chris;
    }
}
