using Api.Common.Api.Extension;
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
            RoleCode.Admin,
            RoleCode.Contractor,
            RoleCode.Client
        };

        foreach (var r in roles)
        {
            var existing = await roleManager.FindByNameAsync(r.GetName());

            if (existing is not null)
            {
                continue;
            }

            var role = new AppRole
            {
                Id = Guid.NewGuid(),
                Name = r.GetName(),
                NormalizedName = r.GetName(),
                Code = r
            };

            await roleManager.CreateAsync(role);
        }
    }
}
