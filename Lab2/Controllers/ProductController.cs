using Lab2.Data;
using Lab2.Models.Unoptimized;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Lab2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(AppDbContext context, IMemoryCache cache) : ControllerBase
    {
        private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(10);

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> Get(int id)
        {
            var cacheKey = $"product_{id}";
            if (cache.TryGetValue(cacheKey, out Product? cachedProduct))
            {
                return cachedProduct!;
            }

            var product = await context.Products.FindAsync(id);
            if (product == null) return NotFound();

            cache.Set(cacheKey, product, CacheExpiration);
            return product;
        }

        [HttpPost]
        public async Task<ActionResult<Product>> Create(Product product)
        {
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var cacheKey = $"product_{product.ProductID}";
            cache.Set(cacheKey, product, CacheExpiration);

            return CreatedAtAction(nameof(Get), new { id = product.ProductID }, product);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            if (id != product.ProductID) return BadRequest();

            context.Entry(product).State = EntityState.Modified;
            await context.SaveChangesAsync();

            var cacheKey = $"product_{id}";
            cache.Set(cacheKey, product, CacheExpiration);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await context.Products.FindAsync(id);
            if (product == null) return NotFound();

            context.Products.Remove(product);
            await context.SaveChangesAsync();

            var cacheKey = $"product_{id}";
            cache.Remove(cacheKey);

            return NoContent();
        }
    }
}