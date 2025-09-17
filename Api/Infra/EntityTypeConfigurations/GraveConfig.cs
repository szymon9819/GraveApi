using Api.Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace Api.Infra.EntityTypeConfigurations;

public static class GraveConfig
{
    public static void ConfigureGrave(this ModelBuilder builder)
    {
        builder.Entity<Grave>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Section).HasMaxLength(64);
            e.Property(x => x.Row).HasMaxLength(64);
            e.Property(x => x.PlotNumber).HasMaxLength(64);
            e.Property(x => x.ApprovalStatus).HasConversion<int>().IsRequired();
            e.Property(x => x.BestPhotoUrl).HasMaxLength(1000);

            e.OwnsOne(x => x.Location, loc =>
            {
                loc.Property(p => p.Latitude)
                    .HasColumnName("lat")
                    .HasColumnType("double precision");
                loc.Property(p => p.Longitude)
                    .HasColumnName("lng")
                    .HasColumnType("double precision");
            }).Navigation(x => x.Location).IsRequired();

            e.HasIndex(x => new { x.CemeteryId, x.Section, x.Row, x.PlotNumber });
            e.HasIndex(x => new { x.CemeteryId, x.ApprovalStatus });

            e.HasMany(g => g.Corrections)
                .WithOne(c => c.Grave)
                .HasForeignKey(c => c.GraveId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
