using Api.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Api.Infra.Seeders;

public class RoleSeeder
{
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider, CancellationToken ct = default)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        foreach (var roleName in UserRoles.GetRoles)
        {
            var existing = await roleManager.FindByNameAsync(roleName);

            if (existing is not null)
            {
                continue;
            }

            var role = new IdentityRole<Guid>
            {
                Id = Guid.NewGuid(),
                Name = roleName,
                NormalizedName = roleName,
            };

            await roleManager.CreateAsync(role);
        }
    }
}
