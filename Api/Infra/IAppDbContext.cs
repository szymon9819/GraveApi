using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Infra;

public interface IAppDbContext
{
    public DbSet<Cemetery> Cemeteries { get; }
    public DbSet<Grave> Graves { get; }
    public DbSet<Correction> Corrections { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
