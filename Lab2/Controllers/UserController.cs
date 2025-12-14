using Lab2.Data;
using Lab2.Models.Unoptimized;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Lab2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController(AppDbContext context, IMemoryCache cache) : ControllerBase
    {
        private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(5);

        [HttpGet("{id:int}")]
        public async Task<ActionResult<User>> Get(int id)
        {
            var cacheKey = $"user_{id}";
            if (cache.TryGetValue(cacheKey, out User? cachedUser))
            {
                return cachedUser!;
            }

            var user = await context.Users.FindAsync(id);
            if (user == null) return NotFound();

            cache.Set(cacheKey, user, CacheExpiration);
            return user;
        }

        [HttpPost]
        public async Task<ActionResult<User>> Create(User user)
        {
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var cacheKey = $"user_{user.UserID}";
            cache.Set(cacheKey, user, CacheExpiration);

            return CreatedAtAction(nameof(Get), new { id = user.UserID }, user);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, User user)
        {
            if (id != user.UserID) return BadRequest();

            context.Entry(user).State = EntityState.Modified;
            await context.SaveChangesAsync();

            var cacheKey = $"user_{id}";
            cache.Set(cacheKey, user, CacheExpiration);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await context.Users.FindAsync(id);
            if (user == null) return NotFound();

            context.Users.Remove(user);
            await context.SaveChangesAsync();

            var cacheKey = $"user_{id}";
            cache.Remove(cacheKey);

            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> Search(
            [FromQuery] string? email,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            if (page < 1) page = 1;
            if (pageSize <= 0 || pageSize > 1000) pageSize = 50;

            var cacheKey = $"users_search_{email}_{page}_{pageSize}";
            if (cache.TryGetValue(cacheKey, out object? cachedResult))
            {
                return Ok(cachedResult);
            }

            var query = context.Users.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(email))
            {
                query = query.Where(u => u.Email.Contains(email));
            }

            var total = await query.CountAsync();
            var items = await query
                .OrderBy(u => u.UserID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var result = new
            {
                total,
                page,
                pageSize,
                items
            };

            cache.Set(cacheKey, result, CacheExpiration);
            return Ok(result);
        }
    }
}