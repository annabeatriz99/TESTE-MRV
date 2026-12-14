using LeadManagement.Domain.Common;
using LeadManagement.Domain.Leads;

namespace LeadManagement.Tests.Domain;

public sealed class LeadTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_StartsAsNewLeadAndRaisesLeadCreated()
    {
        var lead = LeadFactory.NewLead();

        Assert.Equal(5577421, lead.Id);
        Assert.Equal(LeadStatus.New, lead.Status);
        Assert.Equal("Bill", lead.Contact.FirstName);
        Assert.Equal(LeadFactory.CreatedAt, lead.CreatedAt);
        Assert.IsType<LeadCreated>(Assert.Single(lead.UncommittedEvents));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithInvalidId_Throws(int id)
    {
        Assert.Throws<DomainException>(() => LeadFactory.NewLead(id: id));
    }

    [Fact]
    public void Create_WithNegativePrice_Throws()
    {
        Assert.Throws<DomainException>(() => LeadFactory.NewLead(price: -1m));
    }

    [Theory]
    [InlineData("", "Painters", "Paint the house", "Lead suburb is required.")]
    [InlineData("Yanderra 2574", " ", "Paint the house", "Lead category is required.")]
    [InlineData("Yanderra 2574", "Painters", "", "Lead description is required.")]
    public void Create_WithMissingRequiredField_Throws(string suburb, string category, string description, string expectedMessage)
    {
        var contact = new Contact("Bill", null, null, null);

        var exception = Assert.Throws<DomainException>(() =>
            Lead.Create(1, contact, suburb, category, description, 10m, Now));

        Assert.Equal(expectedMessage, exception.Message);
    }

    [Fact]
    public void Create_TrimsTextFields()
    {
        var lead = Lead.Create(1, new Contact(" Bill ", null, null, null), " Yanderra 2574 ", " Painters ", " Paint ", 10m, Now);

        Assert.Equal("Bill", lead.Contact.FirstName);
        Assert.Equal("Yanderra 2574", lead.Suburb);
        Assert.Equal("Painters", lead.Category);
        Assert.Equal("Paint", lead.Description);
    }

    [Theory]
    [InlineData(650.00, 585.00)]
    [InlineData(520.00, 468.00)]
    [InlineData(500.01, 450.01)]
    [InlineData(1000.00, 900.00)]
    public void Accept_WhenPriceIsAbove500_AppliesTenPercentDiscount(decimal price, decimal expectedPrice)
    {
        var lead = LeadFactory.PersistedLead(price);

        lead.Accept(Now);

        Assert.Equal(expectedPrice, lead.Price);
        var accepted = Assert.IsType<LeadAccepted>(Assert.Single(lead.UncommittedEvents));
        Assert.Equal(price, accepted.OriginalPrice);
        Assert.Equal(expectedPrice, accepted.FinalPrice);
    }

    [Theory]
    [InlineData(500.00)]
    [InlineData(62.00)]
    [InlineData(0)]
    public void Accept_WhenPriceIsUpTo500_KeepsOriginalPrice(decimal price)
    {
        var lead = LeadFactory.PersistedLead(price);

        lead.Accept(Now);

        Assert.Equal(price, lead.Price);
    }

    [Fact]
    public void Accept_ChangesStatusToAccepted()
    {
        var lead = LeadFactory.PersistedLead();

        lead.Accept(Now);

        Assert.Equal(LeadStatus.Accepted, lead.Status);
        Assert.Equal(Now, Assert.IsType<LeadAccepted>(Assert.Single(lead.UncommittedEvents)).OccurredAt);
    }

    [Fact]
    public void Decline_ChangesStatusToDeclinedAndKeepsPrice()
    {
        var lead = LeadFactory.PersistedLead(price: 650m);

        lead.Decline(Now);

        Assert.Equal(LeadStatus.Declined, lead.Status);
        Assert.Equal(650m, lead.Price);
        Assert.IsType<LeadDeclined>(Assert.Single(lead.UncommittedEvents));
    }

    [Fact]
    public void Accept_WhenAlreadyAccepted_Throws()
    {
        var lead = LeadFactory.PersistedLead();
        lead.Accept(Now);

        var exception = Assert.Throws<DomainException>(() => lead.Accept(Now));

        Assert.Equal("Lead 5577421 has already been accepted.", exception.Message);
    }

    [Fact]
    public void Decline_WhenAlreadyAccepted_Throws()
    {
        var lead = LeadFactory.PersistedLead();
        lead.Accept(Now);

        Assert.Throws<DomainException>(() => lead.Decline(Now));
    }

    [Fact]
    public void Accept_WhenAlreadyDeclined_Throws()
    {
        var lead = LeadFactory.PersistedLead();
        lead.Decline(Now);

        Assert.Throws<DomainException>(() => lead.Accept(Now));
    }

    [Fact]
    public void FromHistory_RebuildsStateWithoutPendingEvents()
    {
        var original = LeadFactory.NewLead(price: 650m);
        original.Accept(Now);

        var rebuilt = Lead.FromHistory(original.UncommittedEvents);

        Assert.Equal(original.Id, rebuilt.Id);
        Assert.Equal(LeadStatus.Accepted, rebuilt.Status);
        Assert.Equal(585m, rebuilt.Price);
        Assert.Equal(2, rebuilt.Version);
        Assert.Empty(rebuilt.UncommittedEvents);
    }

    [Fact]
    public void MarkEventsAsCommitted_AdvancesVersion()
    {
        var lead = LeadFactory.NewLead();

        lead.MarkEventsAsCommitted();

        Assert.Equal(1, lead.Version);
        Assert.Empty(lead.UncommittedEvents);
    }
}
