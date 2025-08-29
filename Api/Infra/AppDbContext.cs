using Api.Domain.Entities;
using Api.Infra.EntityTypeConfigurations;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra;

public class AppDbContext(DbContextOptions<AppDbContext> o) : DbContext(o)
{
    public DbSet<Cemetery> Cemeteries => Set<Cemetery>();
    public DbSet<Grave> Graves => Set<Grave>();
    public DbSet<Correction> Corrections => Set<Correction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ConfigureCemetery();

        builder.ConfigureGrave();

        builder.ConfigureCorrection();
    }
}
