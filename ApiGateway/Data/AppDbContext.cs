using Microsoft.EntityFrameworkCore;

namespace ApiGateway.Data;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions options)
        : base(options)
    {
    }

    public DbSet<ApiRoute> ApiRoute { get; set; }
    public DbSet<ApiCluster> ApiCluster { get; set; }
    public DbSet<ClusterDestination> ClusterDestination { get; set; }
    public DbSet<ApiRouteConfig> ApiRouteConfig { get; set; }
    
}