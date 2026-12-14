using LeadManagement.Application.Common.Email;
using LeadManagement.Application.Leads.Queries;
using LeadManagement.Domain.Leads;
using LeadManagement.Infrastructure.Email;
using LeadManagement.Infrastructure.EventSourcing;
using LeadManagement.Infrastructure.Leads;
using LeadManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LeadManagement.Infrastructure;

public static class DependencyInjection
{
    private const string ConnectionStringName = "LeadManagement";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");

        services.AddDbContext<LeadManagementDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<EventStore>();
        services.AddScoped<IProjection, LeadReadModelProjection>();
        services.AddScoped<ILeadRepository, EventSourcedLeadRepository>();
        services.AddScoped<ILeadQueries, LeadQueries>();

        services.Configure<FileEmailSenderOptions>(configuration.GetSection(FileEmailSenderOptions.SectionName));
        services.AddSingleton<IEmailSender, FileEmailSender>();

        return services;
    }
}
