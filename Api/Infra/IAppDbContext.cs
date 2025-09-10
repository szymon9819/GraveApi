using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra;

public interface IAppDbContext
{
    public DbSet<AppUser> Users { get; }
    public DbSet<AppRole> Roles { get; }
    public DbSet<Cemetery> Cemeteries { get; }
    public DbSet<Grave> Graves { get; }
    public DbSet<Correction> Corrections { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
