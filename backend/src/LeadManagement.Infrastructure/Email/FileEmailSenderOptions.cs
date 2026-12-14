namespace LeadManagement.Infrastructure.Email;

public sealed class FileEmailSenderOptions
{
    public const string SectionName = "Email";

    public string OutputDirectory { get; init; } = "emails";
}
