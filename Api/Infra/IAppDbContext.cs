using Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra;

public interface IAppDbContext
{
    public DbSet<AppUser> Users { get; }
    public DbSet<IdentityRole<Guid>> Roles { get; }
    public DbSet<Cemetery> Cemeteries { get; }
    public DbSet<Grave> Graves { get; }
    public DbSet<Correction> Corrections { get; }
    public DbSet<Order> Orders { get; }
    public DbSet<OrderItem> OrderItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
