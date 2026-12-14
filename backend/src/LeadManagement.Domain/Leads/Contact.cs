using LeadManagement.Domain.Common;

namespace LeadManagement.Domain.Leads;

public sealed record Contact
{
    public Contact(string firstName, string? lastName, string? phoneNumber, string? email)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainException("Contact first name is required.");

        FirstName = firstName.Trim();
        LastName = lastName?.Trim() ?? string.Empty;
        PhoneNumber = phoneNumber?.Trim() ?? string.Empty;
        Email = email?.Trim() ?? string.Empty;
    }

    public string FirstName { get; }

    public string LastName { get; }

    public string PhoneNumber { get; }

    public string Email { get; }
}
