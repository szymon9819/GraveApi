using Api;
using Api.Infra;
using Api.Infra.Seeders;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServices();

var app = builder.Build();

if (app.Environment.IsEnvironment("Test") || app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsProduction() || app.Environment.IsEnvironment("Test") || app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await RoleSeeder.SeedRolesAsync(scope.ServiceProvider);
}

await app.Configure();

// todo add Environment statement for production/dev/local
app.MapGet("/", () => Results.Redirect("/scalar/", permanent: false));

app.Run();
