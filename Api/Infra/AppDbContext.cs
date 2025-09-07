using Api.Domain.Entities;
using Api.Infra.EntityTypeConfigurations;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> o) : base(o) { }

    public DbSet<Cemetery> Cemeteries => Set<Cemetery>();
    public DbSet<Grave> Graves => Set<Grave>();
    public DbSet<Correction> Corrections => Set<Correction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ConfigureCemetery();
        modelBuilder.ConfigureGrave();
        modelBuilder.ConfigureCorrection();
    }
}
