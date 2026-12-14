using LeadManagement.Application.Common.Email;
using LeadManagement.Infrastructure.Email;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace LeadManagement.Tests.Infrastructure;

public sealed class FileEmailSenderTests : IDisposable
{
    private readonly string _outputDirectory = Path.Combine(Path.GetTempPath(), $"lead-emails-{Guid.NewGuid():N}");

    [Fact]
    public async Task SendAsync_WritesEmailToTextFile()
    {
        var options = Options.Create(new FileEmailSenderOptions { OutputDirectory = _outputDirectory });
        var sender = new FileEmailSender(options, new FakeTimeProvider(), NullLogger<FileEmailSender>.Instance);

        await sender.SendAsync(new EmailMessage("vendas@test.com", "Lead 1 accepted", "Final price: $585.00"), CancellationToken.None);

        var content = await File.ReadAllTextAsync(Assert.Single(Directory.GetFiles(_outputDirectory, "*.txt")));
        Assert.Contains("To: vendas@test.com", content);
        Assert.Contains("Subject: Lead 1 accepted", content);
        Assert.Contains("Final price: $585.00", content);
    }

    public void Dispose()
    {
        if (Directory.Exists(_outputDirectory))
            Directory.Delete(_outputDirectory, recursive: true);
    }
}
