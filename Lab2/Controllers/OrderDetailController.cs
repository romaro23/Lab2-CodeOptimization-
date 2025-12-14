using Lab2.Data;
using Lab2.Models.Unoptimized;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Lab2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderDetailsController(AppDbContext context, IMemoryCache cache) : ControllerBase
    {
        private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(5);

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDetail>> Get(int id)
        {
            var cacheKey = $"orderdetail_{id}";
            if (cache.TryGetValue(cacheKey, out OrderDetail? cachedDetail))
            {
                return cachedDetail!;
            }

            var detail = await context.OrderDetails
                .Include(od => od.Order)
                .Include(od => od.Product)
                .FirstOrDefaultAsync(od => od.OrderDetailID == id);

            if (detail == null) return NotFound();

            cache.Set(cacheKey, detail, CacheExpiration);
            return detail;
        }

        [HttpPost]
        public async Task<ActionResult<OrderDetail>> Create(OrderDetail detail)
        {
            context.OrderDetails.Add(detail);
            await context.SaveChangesAsync();

            var cacheKey = $"orderdetail_{detail.OrderDetailID}";
            cache.Set(cacheKey, detail, CacheExpiration);

            var orderCacheKey = $"order_{detail.OrderID}";
            cache.Remove(orderCacheKey);

            var order = await context.Orders
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.OrderID == detail.OrderID);

            if (order != null)
            {
                var userOrdersCacheKey = $"orders_user_{order.UserID}";
                cache.Remove(userOrdersCacheKey);
            }

            return CreatedAtAction(nameof(Get), new { id = detail.OrderDetailID }, detail);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, OrderDetail detail)
        {
            if (id != detail.OrderDetailID) return BadRequest();

            var existingDetail = await context.OrderDetails
                .AsNoTracking()
                .FirstOrDefaultAsync(od => od.OrderDetailID == id);

            if (existingDetail == null) return NotFound();

            var orderId = existingDetail.OrderID;

            context.Entry(detail).State = EntityState.Modified;
            await context.SaveChangesAsync();

            var cacheKey = $"orderdetail_{id}";
            cache.Set(cacheKey, detail, CacheExpiration);

            var orderCacheKey = $"order_{orderId}";
            cache.Remove(orderCacheKey);

            var order = await context.Orders
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.OrderID == orderId);

            if (order != null)
            {
                var userOrdersCacheKey = $"orders_user_{order.UserID}";
                cache.Remove(userOrdersCacheKey);
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var detail = await context.OrderDetails
                .Include(od => od.Order)
                .FirstOrDefaultAsync(od => od.OrderDetailID == id);

            if (detail == null) return NotFound();

            var orderId = detail.OrderID;
            var userId = detail.Order?.UserID;

            context.OrderDetails.Remove(detail);
            await context.SaveChangesAsync();

            var cacheKey = $"orderdetail_{id}";
            cache.Remove(cacheKey);

            var orderCacheKey = $"order_{orderId}";
            cache.Remove(orderCacheKey);

            if (userId.HasValue)
            {
                var userOrdersCacheKey = $"orders_user_{userId.Value}";
                cache.Remove(userOrdersCacheKey);
            }

            return NoContent();
        }

        [HttpGet("by-order/{orderId:int}")]
        public async Task<ActionResult<IEnumerable<OrderDetail>>> GetByOrder(int orderId)
        {
            var cacheKey = $"orderdetails_order_{orderId}";
            if (cache.TryGetValue(cacheKey, out IEnumerable<OrderDetail>? cachedDetails))
            {
                return Ok(cachedDetails);
            }

            var details = await context.OrderDetails
                .AsNoTracking()
                .Include(od => od.Product)
                .Where(od => od.OrderID == orderId)
                .ToListAsync();

            cache.Set(cacheKey, details, CacheExpiration);
            return Ok(details);
        }
    }
}