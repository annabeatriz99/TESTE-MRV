using LeadManagement.Api.Endpoints;
using LeadManagement.Api.ErrorHandling;
using LeadManagement.Application;
using LeadManagement.Infrastructure;
using LeadManagement.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication(builder.Configuration)
    .AddInfrastructure(builder.Configuration);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Lead Management API"));

    await app.Services.InitializeDatabaseAsync();
}

app.MapLeadEndpoints();

app.Run();
