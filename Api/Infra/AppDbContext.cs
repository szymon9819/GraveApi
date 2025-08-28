using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra;

public class AppDbContext(DbContextOptions<AppDbContext> o) : DbContext(o)
{
    public DbSet<Cemetery> Cemeteries => Set<Cemetery>();
    public DbSet<Grave> Graves => Set<Grave>();
    public DbSet<Correction> Corrections => Set<Correction>();
    
protected override void OnModelCreating(ModelBuilder builder)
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
        
    builder.Entity<Grave>(e =>
    {
        e.HasKey(x => x.Id);
        e.Property(x => x.Section).HasMaxLength(64);
        e.Property(x => x.Row).HasMaxLength(64);
        e.Property(x => x.PlotNumber).HasMaxLength(64);
        e.Property(x => x.BestPhotoUrl).HasMaxLength(1000);

        e.OwnsOne(x => x.Location, loc =>
        {
            loc.Property(p => p.Latitude)
                .HasColumnName("lat")
                .HasColumnType("double precision");
            loc.Property(p => p.Longitude)
                .HasColumnName("lng")
                .HasColumnType("double precision");
        });

        e.HasIndex(x => new { x.CemeteryId, x.Section, x.Row, x.PlotNumber });
        
        e.HasMany<Correction>()
            .WithOne(c => c.Grave)   
            .HasForeignKey(c => c.GraveId)
            .OnDelete(DeleteBehavior.Cascade);
    });

    builder.Entity<Correction>(e =>
    {
        e.HasKey(x => x.Id);
        e.Property(x => x.Reason).HasMaxLength(500);
        e.Property(x => x.PayloadJson).HasColumnType("jsonb");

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
