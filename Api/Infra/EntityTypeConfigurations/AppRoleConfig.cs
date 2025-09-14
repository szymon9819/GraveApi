using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra.EntityTypeConfigurations;

public static class AppRoleConfig
{
    public static void ConfigureAppRole(this ModelBuilder builder)
    {
        builder.HasDefaultSchema("identity");

        builder.Entity<AppRole>(e =>
        {
            e.Property(x => x.Code)
                .HasConversion<byte>()
                .HasColumnType("smallint")
                .IsRequired();
        });
    }
}
