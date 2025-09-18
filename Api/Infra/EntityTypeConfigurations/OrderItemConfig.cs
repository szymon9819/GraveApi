using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra.EntityTypeConfigurations;

public static class OrderItemConfig
{
    public static void ConfigureOrderItem(this ModelBuilder builder)
    {
        builder.Entity<OrderItem>(e =>
        {
            e.HasKey(o => o.Id);

            e.Property(orderItem => orderItem.ServiceCode)
                .HasConversion<byte>()
                .HasColumnType("smallint")
                .IsRequired();

            e.Property(orderItem => orderItem.Quantity).IsRequired().HasDefaultValue(1);

            e.HasOne(orderItem => orderItem.Order)
                .WithMany(order => order.Items)
                .HasForeignKey(orderItem => orderItem.OrderId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });
    }
}
