using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra.EntityTypeConfigurations;

public static class CorrectionConfig
{
    public static void ConfigureCorrection(this ModelBuilder builder)
    {
        builder.Entity<Correction>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.GraveId)
                .IsRequired();

            e.Property(x => x.Reason)
                .HasMaxLength(500);

            e.Property(x => x.PayloadJson)
                .HasColumnType("jsonb");

            e.Property(x => x.Status)
                .HasConversion<int>()
                .HasColumnType("smallint");

            e.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone");

            e.Property(x => x.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at")
                .HasColumnType("timestamp with time zone");

            e.HasIndex(x => new { x.GraveId, x.Status });
        });
    }
}
