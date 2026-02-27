using Asp.Versioning;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Reflection;
using Zurich.Challenge.Api.Middlewares;
using Zurich.Challenge.Application.Interfaces.Services;
using Zurich.Challenge.Application.UseCases.CreateInsurance;
using Zurich.Challenge.Application.UseCases.GetInsuranceById;
using Zurich.Challenge.Application.UseCases.GetInsurancePremiumBreakdown;
using Zurich.Challenge.Application.UseCases.GetInsuranceReport;
using Zurich.Challenge.Application.UseCases.ListInsurances;
using Zurich.Challenge.Infrastructure;
using Zurich.Challenge.Infrastructure.ExternalServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var path = Path.Combine(AppContext.BaseDirectory, xml);

    options.IncludeXmlComments(path);
});
builder.Services.AddOpenApi();

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
// Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);
// UseCases
builder.Services.AddScoped<CreateInsuranceHandler>();
builder.Services.AddScoped<GetInsuranceByIdHandler>();
builder.Services.AddScoped<GetInsuranceReportHandler>();
builder.Services.AddScoped<ListInsurancesHandler>();
builder.Services.AddScoped<GetPremiumBreakdownHandler>();
// External Services
builder.Services.AddScoped<IInsuredExternalService, FakeInsuredExternalService>();
// HealthChecks
builder.Services.AddHealthChecks()
    .AddNpgSql(
        builder.Configuration.GetConnectionString("Default")!,
        name: "postgres",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "db", "postgres" });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins(
                "http://localhost:4200",
                "http://localhost:8080"
                )
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseErrorHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        var result = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString()
            })
        };

        await context.Response.WriteAsJsonAsync(result);
    }
});

app.Run();