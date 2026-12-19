using Datum.Shared.KeyVault;
using UserDirectoryService.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddDatumKeyVault();
builder.Services.AddUserDirectoryApiLayer(builder.Configuration);

var app = builder.Build();

await app.VerifyDatabaseConnectionAsync();
app.ConfigureUserDirectoryPipeline();

app.Run();
