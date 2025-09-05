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

            e.Property(x => x.Name)
                .HasMaxLength(255)
                .IsRequired();

            e.OwnsOne(x => x.Address, addr =>
            {
                addr.Property(p => p.Country)
                    .HasColumnName("Country")
                    .HasMaxLength(255)
                    .IsRequired();

                addr.Property(p => p.City)
                    .HasColumnName("City")
                    .HasMaxLength(255)
                    .IsRequired();

                addr.Property(p => p.PostalCode)
                    .HasColumnName("PostalCode")
                    .HasMaxLength(15)
                    .IsRequired();

                addr.Property(p => p.Street)
                    .HasColumnName("Street")
                    .HasMaxLength(255)
                    .IsRequired(false);

                addr.HasIndex(p => p.City);
            });
            e.Navigation(x => x.Address).IsRequired();

            e.OwnsOne(x => x.GeoLocation, geo =>
            {
                geo.Property(p => p.Latitude)
                    .HasColumnName("Latitude")
                    .HasPrecision(9, 6);

                geo.Property(p => p.Longitude)
                    .HasColumnName("Longitude")
                    .HasPrecision(9, 6);
            });
            e.Navigation(x => x.GeoLocation).IsRequired(false);

            e.HasIndex(x => x.Name);

            e.HasMany(x => x.Graves)
                .WithOne(g => g.Cemetery)
                .HasForeignKey(g => g.CemeteryId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
