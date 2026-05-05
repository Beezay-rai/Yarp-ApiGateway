using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using ApiGateway.Data;
using ApiGateway.Repository.Common;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using ServiceHub.Common;
using ServiceHub.Extensions;
using Yarp.ReverseProxy.Configuration;

namespace ApiGateway.Services;

public sealed class YarpService<T> : IGenericRepository<T> where T : class
{
    private readonly DbSet<T> _dbSet;
    private readonly YarpConfigProviderV2  _yarpConfig;
    private readonly AppDbContext _context;

    public YarpService(YarpConfigProviderV2 yarpConfig,AppDbContext context)
    {
        _context = context;
        _yarpConfig = yarpConfig;
        _dbSet = _context.Set<T>();
    }
    
    // public IQueryable<T> AsQueryable => _dbSet.AsQueryable();


    public IQueryable<T> AsQueryable()=> _dbSet.AsQueryable();
    public async Task<PaginatedResponse<T>> GetAllAsync(PaginationRequest request)
    {
        return await _dbSet.ToPaginatedListAsync(request);
    }


    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T?> GetByIdAsync(object id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await _dbSet.AddRangeAsync(entities);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }

    public void RemoveRange(IEnumerable<T> entities)
    {
        _dbSet.RemoveRange(entities);
    }

    public async Task<int> SaveChangesAsync()
    {
        var result = await _context.SaveChangesAsync();
        _yarpConfig.Reload();
        return result;
    }

}
public class YarpConfigProviderV2 : IProxyConfigProvider
{
    private InMemoryConfigV2 _config;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IMapper _mapper;
    private CancellationTokenSource _cts = new();

    public YarpConfigProviderV2(IServiceScopeFactory scopeFactory, IMapper mapper)
    {
        _scopeFactory = scopeFactory;
        _mapper = mapper;
        _config = BuildConfig();
    }

    public IProxyConfig GetConfig() => _config;

    public void Reload()
    {
        var oldConfig = _config;
        _config = BuildConfig();
        oldConfig.SignalChange();
    }

    private InMemoryConfigV2 BuildConfig()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var apiRoute = db.ApiRoute.Include(x => x.ApiRouteConfig)
            .ToList();
        
        var routes = _mapper.Map<List<ApiRoute>, List<RouteConfig>>(apiRoute);
        // var routes = _mapper.Map<List<ApiRoute>, List<RouteConfig>>(db.ApiRoute.ToList());
        var dbClusters = db.ApiCluster.Include(c => c.ClusterDestination).ToList();
        var clusters = _mapper.Map<List<ApiCluster>, List<ClusterConfig>>(dbClusters);
        return new InMemoryConfigV2(routes, clusters);
    }
}
public class InMemoryConfigV2 : IProxyConfig
{
    private List<RouteConfig> _routes;
    private List<ClusterConfig> _clusters;
    private readonly CancellationTokenSource _cts = new();
    
    public InMemoryConfigV2(List<RouteConfig> routes,List<ClusterConfig> clusters)
    {
        _routes = routes;
        _clusters = clusters;
    }

    public IReadOnlyList<RouteConfig> Routes => _routes;
    public IReadOnlyList<ClusterConfig> Clusters => _clusters;
    public IChangeToken ChangeToken => new CancellationChangeToken(_cts.Token);

    internal void SignalChange()
    {
        _cts.Cancel();  
    }
}
