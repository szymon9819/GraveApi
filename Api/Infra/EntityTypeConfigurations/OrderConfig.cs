using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra.EntityTypeConfigurations;

public static class OrderConfig
{
    public static void ConfigureOrder(this ModelBuilder builder)
    {
        builder.Entity<Order>(e =>
        {
            e.HasKey(order => order.Id);

            e.Property(order => order.Status)
                .HasConversion<byte>()
                .HasColumnType("smallint")
                .IsRequired();

            e.Property(o => o.Note)
                .HasMaxLength(2048);

            e.Property(o => o.BeforePhotoUrl).HasMaxLength(2048);
            e.Property(o => o.AfterPhotoUrl).HasMaxLength(2048);

            e.HasOne(o => o.Client)
                .WithMany(c => c.ClientOrders)
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            e.HasOne(o => o.Grave)
                .WithMany(g => g.Orders)
                .HasForeignKey(o => o.GraveId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            e.HasOne(o => o.Contractor)
                .WithMany(c => c.ContractorOrders)
                .HasForeignKey(o => o.ContractorId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            e.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(o => o.ClientId);
            e.HasIndex(o => o.ContractorId);
            e.HasIndex(o => o.ApprovalDeadlineUtc);
            e.HasIndex(o => o.GraveId);
            e.HasIndex(o => o.RequestedAtDateUtc);
            e.HasIndex(o => o.IsDeleted);

            e.HasIndex(o => new { o.ClientId, o.Status });
            e.HasIndex(o => new { o.ContractorId, o.Status });
            e.HasIndex(o => new { o.GraveId, o.Status });

            e.HasQueryFilter(o => !o.IsDeleted);
        });
    }
}
