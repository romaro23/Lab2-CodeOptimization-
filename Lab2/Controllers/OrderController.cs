using Lab2.Data;
using Lab2.Models.Unoptimized;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Lab2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController(AppDbContext context, IMemoryCache cache) : ControllerBase
    {
        private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(5);

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Order>> Get(int id)
        {
            var cacheKey = $"order_{id}";
            if (cache.TryGetValue(cacheKey, out Order? cachedOrder))
            {
                return cachedOrder!;
            }

            var order = await context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null) return NotFound();

            cache.Set(cacheKey, order, CacheExpiration);
            return order;
        }

        [HttpPost]
        public async Task<ActionResult<Order>> Create(Order order)
        {
            context.Orders.Add(order);
            await context.SaveChangesAsync();

            var userOrdersCacheKey = $"orders_user_{order.UserID}";
            cache.Remove(userOrdersCacheKey);

            return CreatedAtAction(nameof(Get), new { id = order.OrderID }, order);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Order order)
        {
            if (id != order.OrderID) return BadRequest();

            context.Entry(order).State = EntityState.Modified;
            await context.SaveChangesAsync();

            var cacheKey = $"order_{id}";
            cache.Remove(cacheKey);

            var userOrdersCacheKey = $"orders_user_{order.UserID}";
            cache.Remove(userOrdersCacheKey);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            var userId = order.UserID;
            context.Orders.Remove(order);
            await context.SaveChangesAsync();

            var cacheKey = $"order_{id}";
            cache.Remove(cacheKey);

            var userOrdersCacheKey = $"orders_user_{userId}";
            cache.Remove(userOrdersCacheKey);

            return NoContent();
        }

        [HttpGet("income")]
        public async Task<ActionResult<decimal>> GetIncome(
            [FromQuery] DateTime from,
            [FromQuery] DateTime? to = null)
        {
            var toDate = to ?? DateTime.UtcNow;

            var cacheKey = $"income_{from:yyyy-MM-dd}_{toDate:yyyy-MM-dd}";
            if (cache.TryGetValue(cacheKey, out decimal cachedIncome))
            {
                return Ok(cachedIncome);
            }

            var sum = await context.Orders
                .Where(o => o.OrderDate >= from && o.OrderDate < toDate)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

            cache.Set(cacheKey, sum, TimeSpan.FromMinutes(2));
            return Ok(sum);
        }

        [HttpGet("by-user")]
        public async Task<ActionResult> GetOrdersByUserEmail([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email is required");

            var cacheKey = $"orders_by_email_{email}";
            if (cache.TryGetValue(cacheKey, out object? cachedOrders))
            {
                return Ok(cachedOrders);
            }

            var orders = await context.Orders
                .AsNoTracking()
                .Where(o => o.User.Email == email)
                .Select(o => new
                {
                    o.OrderID,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status,
                    UserEmail = o.User.Email,
                    Details = o.OrderDetails.Select(od => new
                    {
                        od.ProductID,
                        od.Quantity,
                        od.UnitPrice,
                        od.TotalPrice
                    })
                })
                .ToListAsync();

            cache.Set(cacheKey, orders, CacheExpiration);
            return Ok(orders);
        }
    }
}