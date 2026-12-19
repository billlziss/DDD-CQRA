
using CompanyEnrichment.API.Middleware;
using CompanyEnrichment.Api.Behaviors;
using CompanyEnrichment.Infrastructure;
using CompanyEnrichment.Infrastructure.Persistence;
using CompanyEnrichment.Proxies;
using MediatR;
using FluentValidation;

namespace CompanyEnrichment.API;

var builder = WebApplication.CreateBuilder(args);

// MediatR & Validation
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
});
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Infrastructure & Proxies
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProxies(builder.Configuration);

// API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks().AddDbContextCheck<CompanyEnrichmentDbContext>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
// app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

await app.RunAsync();

