using FluentValidation;
using LeadManagement.Application.Common.Behaviors;
using LeadManagement.Application.Leads.Notifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LeadManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        ValidatorOptions.Global.LanguageManager.Enabled = false;
        services.AddValidatorsFromAssembly(assembly);
        services.Configure<SalesTeamOptions>(configuration.GetSection(SalesTeamOptions.SectionName));
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
