using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RedisClean.Domain.DTOs;
using RedisClean.Domain.Entities;
using RedisClean.Infrastructure.Interfaces;

namespace RedisCleanArchitecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetProductsAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Post(ProductCreateDto product)
        {
            await _service.AddProductAsync(product);
            return Ok("Product added & cache cleared");
        }
    }
}
