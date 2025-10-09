using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra.EntityTypeConfigurations;

public static class AppUserConfig
{
    public static void ConfigureAppUser(this ModelBuilder builder)
    {
        builder.HasDefaultSchema("identity");

        builder.Entity<User>(e =>
        {
            e.Property(x => x.FirstName).HasMaxLength(100);
            e.Property(x => x.LastName).HasMaxLength(100);
            e.Property(x => x.AddressStreet).HasMaxLength(200);
            e.Property(x => x.AddressCity).HasMaxLength(120);
            e.Property(x => x.AddressPostal).HasMaxLength(20);
            e.Property(x => x.CreatedAtUtc).HasColumnType("timestamp with time zone");
            e.Property(x => x.AvatarUrl).HasMaxLength(2000).IsRequired(false);

            e.HasIndex(u => u.NormalizedUserName)
                .IsUnique(false);
        });
    }
}
