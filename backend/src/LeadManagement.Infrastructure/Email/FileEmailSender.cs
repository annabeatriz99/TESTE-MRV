using LeadManagement.Application.Common.Email;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LeadManagement.Infrastructure.Email;

internal sealed class FileEmailSender(
    IOptions<FileEmailSenderOptions> options,
    TimeProvider timeProvider,
    ILogger<FileEmailSender> logger) : IEmailSender
{
    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        var sentAt = timeProvider.GetUtcNow();
        var directory = Directory.CreateDirectory(options.Value.OutputDirectory);
        var filePath = Path.Combine(directory.FullName, $"{sentAt:yyyyMMdd-HHmmssfff}-{Guid.NewGuid():N}.txt");

        var content = $"""
            Date: {sentAt:O}
            To: {message.To}
            Subject: {message.Subject}

            {message.Body}
            """;

        await File.WriteAllTextAsync(filePath, content, cancellationToken);

        logger.LogInformation("Email '{Subject}' to {Recipient} written to {FilePath}", message.Subject, message.To, filePath);
    }
}
