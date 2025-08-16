using System;
using System.Text.Json;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Product.Application.Repositories;
using Product.Infrastructure.Database;

namespace Product.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
 private readonly ProductDbContext _context;
    private readonly IMapper _mapper;
    private readonly IDistributedCache _distributedCache;
    public ProductRepository(ProductDbContext context, IMapper mapper, IDistributedCache distributedCache)
    {
        _context = context;
        _mapper = mapper;
        _distributedCache = distributedCache;
    }

    public Task Create(Domain.Entities.Product entity)
    {
        _context.Add(entity);
        _context.SaveChanges();
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<Domain.Entities.Product>> GetAll(int pageNumber)
    {
        string cacheKey = $"productsPage:{pageNumber}";

        string? cacheProducts = await _distributedCache.GetStringAsync(cacheKey, CancellationToken.None);
        if (cacheProducts is null)
        {
            var productsEntity = await _context.products.Where(x => x.IsDelete == false).AsNoTracking().OrderBy(x => x.Id).Skip((pageNumber - 1) * 50).Take(50).ToListAsync();
            if (productsEntity is not null)
            {
                await _distributedCache.SetStringAsync(cacheKey, JsonSerializer.Serialize(productsEntity), new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromHours(1)
                });
                return productsEntity;
            }
        }
        var cachedProducts = JsonSerializer.Deserialize<IEnumerable<Domain.Entities.Product>>(cacheProducts).ToList();

        return cachedProducts;
    }

    public async Task<Domain.Entities.Product> GetById(int id)
    {
        string cacheKey = $"product:{id}";

        string? cacheProduct = await _distributedCache.GetStringAsync(cacheKey, CancellationToken.None);
        if (cacheProduct is null)
        {

            var productEntity = await _context.products.FirstOrDefaultAsync(x => x.Id == id);

            if (productEntity is not null)
            {
                await _distributedCache.SetStringAsync(cacheKey, JsonSerializer.Serialize(productEntity), new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromHours(1)
                });
                return productEntity;
            }
        }

        var cachedProduct = JsonSerializer.Deserialize<Domain.Entities.Product>(cacheProduct);

        return cachedProduct;
    }

    public async Task Update(Domain.Entities.Product entity)
    {
        _context.Update(entity);
        await _context.SaveChangesAsync();
    }
    
     public async Task Delete(Domain.Entities.Product entity)
    {
        var product = await _context.products.FirstOrDefaultAsync(x => x.Id == entity.Id);
        product.IsDelete = true;
        product.Updated = DateTime.UtcNow;
        _context.Update(product);
        await _context.SaveChangesAsync();

    }
}
