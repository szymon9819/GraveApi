using Microsoft.EntityFrameworkCore;

namespace Api.Infra;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder b)
    {
        
    }
}
