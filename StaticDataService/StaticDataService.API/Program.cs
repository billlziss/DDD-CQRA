using Datum.Shared.KeyVault;
using StaticDataService.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddDatumKeyVault();
builder.Services.AddStaticDataApiLayer(builder.Configuration);

var app = builder.Build();

await app.VerifyDatabaseConnectionAsync();
app.ConfigureStaticDataPipeline();

app.Run();
