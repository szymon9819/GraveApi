using Api.Domain.Entities;
using Api.Infra;
using Api.Infra.Seeders;
using Api.IntegrationTests.Utils;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace Api.IntegrationTests;

public class IntegrationTestWebAppFactory
    : WebApplicationFactory<Program>, IAsyncLifetime
{
    private DatabaseReset? _databaseReset;

    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("gravefix_test")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");

        builder.ConfigureTestServices(services =>
        {
            var descriptorType = typeof(DbContextOptions<AppDbContext>);
            var descriptor = services.SingleOrDefault(s => s.ServiceType == descriptorType);

            if (descriptor is not null)
                services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(_dbContainer.GetConnectionString()));

            services.AddScoped<TestAuthHelper<User, Guid>>();
            services.AddScoped<TestDataHelper>();
        });
    }

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        using (var scope = Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.MigrateAsync();
        }

        _databaseReset = new DatabaseReset(_dbContainer.GetConnectionString());
        await _databaseReset.InitializeAsync();
    }

    public new async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
        _databaseReset = null;
    }

    public async Task ResetDatabaseAsync()
    {
        await _databaseReset!.ResetAsync();

        using var scope = Services.CreateScope();
        await RoleSeeder.SeedRolesAsync(scope.ServiceProvider);
    }
}
