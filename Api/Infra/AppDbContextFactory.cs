using Azure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Api.Infra;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var cwd = Directory.GetCurrentDirectory();
        var tryRoot = Path.Combine(cwd, "AppSettings");
        var basePath = Directory.Exists(tryRoot)
            ? tryRoot
            : Path.Combine(AppContext.BaseDirectory, "AppSettings");

        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();

        var configuration = builder.Build();

        var environment = configuration["ASPNETCORE_ENVIRONMENT"] ?? "Production";

        if (environment.Equals("Production", StringComparison.OrdinalIgnoreCase))
        {
            var keyVaultName = configuration.GetSection("Azure:KeyVaultName").Value;
            if (string.IsNullOrWhiteSpace(keyVaultName))
            {
                throw new InvalidOperationException("Azure KeyVault name is missing in configuration (Azure:KeyVaultName).");
            }

            builder.AddAzureKeyVault(
                new Uri($"https://{keyVaultName}.vault.azure.net/"),
                new DefaultAzureCredential()
            );

            configuration = builder.Build();
        }

        var connectionString = configuration.GetConnectionString("Default");

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}
