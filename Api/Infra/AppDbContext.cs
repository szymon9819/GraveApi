using Api.Domain.Entities;
using Api.Infra.EntityTypeConfigurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra;

public class AppDbContext : IdentityDbContext<
        AppUser,
        AppRole,
        Guid,
        IdentityUserClaim<Guid>,
        IdentityUserRole<Guid>,
        IdentityUserLogin<Guid>,
        IdentityRoleClaim<Guid>,
        IdentityUserToken<Guid>>
    , IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> o) : base(o)
    {
    }

    public DbSet<Cemetery> Cemeteries => Set<Cemetery>();
    public DbSet<Grave> Graves => Set<Grave>();
    public DbSet<Correction> Corrections => Set<Correction>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ConfigureAppUser();
        modelBuilder.ConfigureAppRole();

        modelBuilder.ConfigureCemetery();
        modelBuilder.ConfigureGrave();
        modelBuilder.ConfigureCorrection();
        modelBuilder.ConfigureOrder();
        modelBuilder.ConfigureOrderItem();
    }
}
