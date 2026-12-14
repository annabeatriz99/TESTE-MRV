using LeadManagement.Application.Leads.Commands.CreateLead;

namespace LeadManagement.Tests.Application;

public sealed class CreateLeadCommandValidatorTests
{
    private static readonly CreateLeadCommand ValidCommand = new(
        "Laura", "Smith", "+61 (04) 1200-0111", "laura.smith@example.com",
        "Bondi 2026", "Electricians", "Install 6 LED downlights", 180.50m);

    private readonly CreateLeadCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_Succeeds()
    {
        Assert.True(_validator.Validate(ValidCommand).IsValid);
    }

    [Fact]
    public void Validate_WithoutLastName_Succeeds()
    {
        Assert.True(_validator.Validate(ValidCommand with { ContactLastName = null }).IsValid);
    }

    public static TheoryData<CreateLeadCommand, string> InvalidCommands => new()
    {
        { ValidCommand with { ContactFirstName = "" }, nameof(CreateLeadCommand.ContactFirstName) },
        { ValidCommand with { ContactPhoneNumber = "" }, nameof(CreateLeadCommand.ContactPhoneNumber) },
        { ValidCommand with { ContactPhoneNumber = "call me" }, nameof(CreateLeadCommand.ContactPhoneNumber) },
        { ValidCommand with { ContactEmail = "" }, nameof(CreateLeadCommand.ContactEmail) },
        { ValidCommand with { ContactEmail = "not-an-email" }, nameof(CreateLeadCommand.ContactEmail) },
        { ValidCommand with { Suburb = "" }, nameof(CreateLeadCommand.Suburb) },
        { ValidCommand with { Category = "" }, nameof(CreateLeadCommand.Category) },
        { ValidCommand with { Description = new string('a', 2001) }, nameof(CreateLeadCommand.Description) },
        { ValidCommand with { Price = -1m }, nameof(CreateLeadCommand.Price) },
        { ValidCommand with { Price = 10.555m }, nameof(CreateLeadCommand.Price) }
    };

    [Theory]
    [MemberData(nameof(InvalidCommands))]
    public void Validate_WithInvalidField_ReportsThatField(CreateLeadCommand command, string expectedProperty)
    {
        var result = _validator.Validate(command);

        var error = Assert.Single(result.Errors);
        Assert.Equal(expectedProperty, error.PropertyName);
    }
}
