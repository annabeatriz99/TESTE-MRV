using FluentValidation;
using LeadManagement.Domain.Leads;

namespace LeadManagement.Application.Leads.Commands.CreateLead;

public sealed class CreateLeadCommandValidator : AbstractValidator<CreateLeadCommand>
{
    public CreateLeadCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.ContactFirstName).NotEmpty().MaximumLength(LeadLimits.NameMaxLength);
        RuleFor(command => command.ContactLastName).MaximumLength(LeadLimits.NameMaxLength);

        RuleFor(command => command.ContactPhoneNumber)
            .NotEmpty()
            .MaximumLength(LeadLimits.PhoneNumberMaxLength)
            .Matches(@"^\+?[0-9\s()-]+$")
            .WithMessage("Phone number may only contain digits, spaces, parentheses, dashes and a leading '+'.");

        RuleFor(command => command.ContactEmail).NotEmpty().EmailAddress().MaximumLength(LeadLimits.EmailMaxLength);
        RuleFor(command => command.Suburb).NotEmpty().MaximumLength(LeadLimits.SuburbMaxLength);
        RuleFor(command => command.Category).NotEmpty().MaximumLength(LeadLimits.CategoryMaxLength);
        RuleFor(command => command.Description).NotEmpty().MaximumLength(LeadLimits.DescriptionMaxLength);
        RuleFor(command => command.Price).GreaterThanOrEqualTo(0).PrecisionScale(18, 2, ignoreTrailingZeros: true);
    }
}
