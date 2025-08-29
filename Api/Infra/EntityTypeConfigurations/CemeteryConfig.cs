using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra.EntityTypeConfigurations;

public static class CemeteryConfig
{
    public static void ConfigureCemetery(this ModelBuilder builder)
    {
        builder.Entity<Cemetery>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Name).HasMaxLength(255).IsRequired();
            e.Property(x => x.City).HasMaxLength(255).IsRequired();
            e.Property(x => x.Country).HasMaxLength(255).IsRequired();
            e.Property(x => x.PostalCode).HasMaxLength(15).IsRequired();
            e.Property(x => x.Street).HasMaxLength(255).IsRequired();

            e.OwnsOne(x => x.Location, loc =>
            {
                loc.Property(p => p.Latitude).HasColumnName("lat").HasColumnType("double precision");
                loc.Property(p => p.Longitude).HasColumnName("lng").HasColumnType("double precision");
            });

            e.HasIndex(x => new { x.Name, x.City });
        
            e.HasMany<Grave>()
                .WithOne(g => g.Cemetery)     
                .HasForeignKey(g => g.CemeteryId)
                .OnDelete(DeleteBehavior.Cascade);
        });       
    }
}
