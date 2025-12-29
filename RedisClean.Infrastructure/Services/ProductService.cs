using Microsoft.Extensions.Caching.Distributed;
using RedisClean.Domain.DTOs;
using RedisClean.Domain.Entities;
using RedisClean.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RedisClean.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly IDistributedCache _cache;
        private const string CACHE_KEY = "products";

        public ProductService(IProductRepository repo, IDistributedCache cache)
        {
            _repo = repo;
            _cache = cache;
        }

        public async Task<List<Product>> GetProductsAsync()
        {                                           
            var cached = await _cache.GetStringAsync(CACHE_KEY);
            if (cached != null) 
            {
                Console.WriteLine(" From Redis");
                return JsonSerializer.Deserialize<List<Product>>(cached);
            }

            Console.WriteLine(" From DB");
            var products = await _repo.GetAllAsync();

            await _cache.SetStringAsync(
                CACHE_KEY,
                JsonSerializer.Serialize(products),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

            return products;
        }

        public async Task AddProductAsync(ProductCreateDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };

            await _repo.AddAsync(product); 
            await _cache.RemoveAsync(CACHE_KEY);
        }

    }
}
