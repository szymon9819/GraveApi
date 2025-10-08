using Api;
using Api.Infra;
using Api.Infra.Seeders;
using Azure.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsProduction())
{
    var keyVaultName = builder.Configuration.GetSection("Azure:KeyVaultName").Value;

    builder.Configuration.AddAzureKeyVault(
        new Uri($"https://{keyVaultName}.vault.azure.net/"),
        new DefaultAzureCredential()

        );
}

builder.AddServices();

var app = builder.Build();

if (app.Environment.IsEnvironment("Test") || app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await RoleSeeder.SeedRolesAsync(scope.ServiceProvider);
}

await app.Configure();

// todo add Environment statement for production/dev/local
app.MapGet("/", () => Results.Redirect("/scalar/", permanent: false));


app.Run();
