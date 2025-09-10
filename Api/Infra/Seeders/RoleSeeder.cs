using Api.Domain.Entities;
using Api.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Api.Infra.Seeders;

public class RoleSeeder
{
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider, CancellationToken ct = default)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

        var roles = new[]
        {
            new { Name = "ADMIN",      Code = RoleCode.Admin },
            new { Name = "CONTRACTOR", Code = RoleCode.Contractor },
            new { Name = "CLIENT",     Code = RoleCode.Client }
        };

        foreach (var r in roles)
        {
            var existing = await roleManager.FindByNameAsync(r.Name);

            if (existing is null)
            {
                var role = new AppRole
                {
                    Id = Guid.NewGuid(),
                    Name = r.Name,
                    NormalizedName = r.Name,
                    Code = r.Code
                };
                await roleManager.CreateAsync(role);
            }
        }
    }
}
