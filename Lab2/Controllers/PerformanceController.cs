using Lab2.Data;
using Lab2.Models.Unoptimized;
using Lab2.Models.Optimized;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Lab2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<PerformanceController> _logger;

        public PerformanceController(IConfiguration configuration, ILogger<PerformanceController> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        [HttpGet("compare")]
        public async Task<ActionResult> CompareDatabases(
            [FromQuery] int userId = 1,
            [FromQuery] string? email = null,
            [FromQuery] int iterations = 10)
        {
            if (iterations <= 0)
                iterations = 10;

            var test1 = await CompareGetUserById(userId, iterations);
            var test2 = await CompareSearchUsersByEmail(email ?? "example.com", iterations);
            var test3 = await CompareGetOrdersByUserEmail(email ?? "user1@example.com", iterations);
            var test4 = await CompareCalculateIncome(iterations);
            var test5 = await CompareGetOrderWithDetails(1, iterations);

            var results = new
            {
                Test1_GetUserById = test1,
                Test2_SearchUsersByEmail = test2,
                Test3_GetOrdersByUserEmail = test3,
                Test4_CalculateIncome = test4,
                Test5_GetOrderWithDetails = test5,
            };

            return Ok(results);
        }


        private async Task<List<double>> MeasureAsync<TContext>(
            Func<TContext> contextFactory,
            Func<TContext, Task> action,
            int iterations)
            where TContext : DbContext
        {
            const int warmUpIterations = 3;

            for (int i = 0; i < warmUpIterations; i++)
            {
                using var warmContext = contextFactory();
                await action(warmContext);
            }

            var times = new List<double>(iterations);

            for (int i = 0; i < iterations; i++)
            {
                using var context = contextFactory();
                var sw = Stopwatch.StartNew();
                await action(context);
                sw.Stop();

                times.Add(sw.Elapsed.TotalMilliseconds);
            }

            return times;
        }

        private (double Average, double Min, double Max, double Total) CalculateStats(List<double> times)
        {
            if (times == null || times.Count == 0)
                return (0, 0, 0, 0);

            var ordered = times.OrderBy(t => t).ToList();
            int removeCount = (int)Math.Ceiling(ordered.Count * 0.1);

            if (removeCount > 0 && ordered.Count - removeCount >= 1)
            {
                ordered = ordered.Take(ordered.Count - removeCount).ToList();
            }

            return (
                Average: ordered.Average(),
                Min: ordered.Min(),
                Max: ordered.Max(),
                Total: ordered.Sum()
            );
        }

        private object CalculateImprovement(double unoptimized, double optimized)
        {
            if (unoptimized <= 0 || optimized <= 0)
                return new
                {
                    Percentage = "N/A",
                    Speedup = "N/A",
                    TimeSaved = "N/A"
                };

            var improvement = ((unoptimized - optimized) / unoptimized) * 100.0;
            var speedup = unoptimized / optimized;

            return new
            {
                Percentage = $"{improvement:F2}%",
                Speedup = $"{speedup:F2}x",
                TimeSaved = $"{unoptimized - optimized:F2}ms"
            };
        }


        private async Task<object> CompareGetUserById(int userId, int iterations)
        {
            var unoptimizedOptions = new DbContextOptionsBuilder<UnoptimizedDbContext>()
                .UseSqlServer(_configuration.GetConnectionString("DefaultConnection"))
                .Options;

            var optimizedOptions = new DbContextOptionsBuilder<OptimizedDbContext>()
                .UseSqlServer(_configuration.GetConnectionString("OptimizedConnection"))
                .Options;

            var unoptimizedTimes = await MeasureAsync(
                () => new UnoptimizedDbContext(unoptimizedOptions),
                async ctx => { await ctx.Users.FindAsync(userId); },
                iterations);

            var optimizedTimes = await MeasureAsync(
                () => new OptimizedDbContext(optimizedOptions),
                async ctx => { await ctx.Users.FindAsync(userId); },
                iterations);

            var unoptStats = CalculateStats(unoptimizedTimes);
            var optStats = CalculateStats(optimizedTimes);

            return new
            {
                TestName = "Get User By ID",
                UnoptimizedDB = new
                {
                    Average = unoptStats.Average,
                    Min = unoptStats.Min,
                    Max = unoptStats.Max,
                    Total = unoptStats.Total
                },
                OptimizedDB = new
                {
                    Average = optStats.Average,
                    Min = optStats.Min,
                    Max = optStats.Max,
                    Total = optStats.Total
                },
                Improvement = CalculateImprovement(unoptStats.Average, optStats.Average)
            };
        }

        private async Task<object> CompareSearchUsersByEmail(string email, int iterations)
        {
            var unoptimizedOptions = new DbContextOptionsBuilder<UnoptimizedDbContext>()
                .UseSqlServer(_configuration.GetConnectionString("DefaultConnection"))
                .Options;

            var optimizedOptions = new DbContextOptionsBuilder<OptimizedDbContext>()
                .UseSqlServer(_configuration.GetConnectionString("OptimizedConnection"))
                .Options;

            var unoptimizedTimes = await MeasureAsync(
                () => new UnoptimizedDbContext(unoptimizedOptions),
                async ctx =>
                {
                    await ctx.Users
                        .AsNoTracking()
                        .Where(u => u.Email.Contains(email))
                        .Take(50)
                        .ToListAsync();
                },
                iterations);

            var optimizedTimes = await MeasureAsync(
                () => new OptimizedDbContext(optimizedOptions),
                async ctx =>
                {
                    await ctx.Users
                        .AsNoTracking()
                        .Where(u => u.Email.Contains(email))
                        .Take(50)
                        .ToListAsync();
                },
                iterations);

            var unoptStats = CalculateStats(unoptimizedTimes);
            var optStats = CalculateStats(optimizedTimes);

            return new
            {
                TestName = "Search Users By Email",
                UnoptimizedDB = new
                {
                    Average = unoptStats.Average,
                    Min = unoptStats.Min,
                    Max = unoptStats.Max,
                    Total = unoptStats.Total
                },
                OptimizedDB = new
                {
                    Average = optStats.Average,
                    Min = optStats.Min,
                    Max = optStats.Max,
                    Total = optStats.Total
                },
                Improvement = CalculateImprovement(unoptStats.Average, optStats.Average)
            };
        }

        private async Task<object> CompareGetOrdersByUserEmail(string email, int iterations)
        {
            var unoptimizedOptions = new DbContextOptionsBuilder<UnoptimizedDbContext>()
                .UseSqlServer(_configuration.GetConnectionString("DefaultConnection"))
                .Options;

            var optimizedOptions = new DbContextOptionsBuilder<OptimizedDbContext>()
                .UseSqlServer(_configuration.GetConnectionString("OptimizedConnection"))
                .Options;

            var unoptimizedTimes = await MeasureAsync(
                () => new UnoptimizedDbContext(unoptimizedOptions),
                async ctx =>
                {
                    var userId = await ctx.Users
                        .AsNoTracking()
                        .Where(u => u.Email == email)
                        .Select(u => u.UserID)
                        .FirstOrDefaultAsync();

                    if (userId > 0)
                    {
                        await ctx.Orders
                            .AsNoTracking()
                            .Where(o => o.UserID == userId)
                            .Select(o => new
                            {
                                o.OrderID,
                                o.OrderDate,
                                o.TotalAmount,
                                o.Status
                            })
                            .ToListAsync();
                    }
                },
                iterations);

            var optimizedTimes = await MeasureAsync(
                () => new OptimizedDbContext(optimizedOptions),
                async ctx =>
                {
                    var userId = await ctx.Users
                        .AsNoTracking()
                        .Where(u => u.Email == email)
                        .Select(u => u.UserID)
                        .FirstOrDefaultAsync();

                    if (userId > 0)
                    {
                        await ctx.Orders
                            .AsNoTracking()
                            .Where(o => o.UserID == userId)
                            .Select(o => new
                            {
                                o.OrderID,
                                o.OrderDate,
                                o.TotalAmount,
                                o.Status
                            })
                            .ToListAsync();
                    }
                },
                iterations);

            var unoptStats = CalculateStats(unoptimizedTimes);
            var optStats = CalculateStats(optimizedTimes);

            return new
            {
                TestName = "Get Orders By User Email",
                UnoptimizedDB = new
                {
                    Average = unoptStats.Average,
                    Min = unoptStats.Min,
                    Max = unoptStats.Max,
                    Total = unoptStats.Total
                },
                OptimizedDB = new
                {
                    Average = optStats.Average,
                    Min = optStats.Min,
                    Max = optStats.Max,
                    Total = optStats.Total
                },
                Improvement = CalculateImprovement(unoptStats.Average, optStats.Average)
            };
        }

        private async Task<object> CompareCalculateIncome(int iterations)
        {
            var fromDate = DateTime.UtcNow.AddMonths(-6);
            var toDate = DateTime.UtcNow;

            var unoptimizedOptions = new DbContextOptionsBuilder<UnoptimizedDbContext>()
                .UseSqlServer(_configuration.GetConnectionString("DefaultConnection"))
                .Options;

            var optimizedOptions = new DbContextOptionsBuilder<OptimizedDbContext>()
                .UseSqlServer(_configuration.GetConnectionString("OptimizedConnection"))
                .Options;

            var unoptimizedTimes = await MeasureAsync(
                () => new UnoptimizedDbContext(unoptimizedOptions),
                async ctx =>
                {
                    await ctx.Orders
                        .Where(o => o.OrderDate >= fromDate && o.OrderDate < toDate)
                        .SumAsync(o => (decimal?)o.TotalAmount);
                },
                iterations);

            var optimizedTimes = await MeasureAsync(
                () => new OptimizedDbContext(optimizedOptions),
                async ctx =>
                {
                    await ctx.Orders
                        .Where(o => o.OrderDate >= fromDate && o.OrderDate < toDate)
                        .SumAsync(o => (decimal?)o.TotalAmount);
                },
                iterations);

            var unoptStats = CalculateStats(unoptimizedTimes);
            var optStats = CalculateStats(optimizedTimes);

            return new
            {
                TestName = "Calculate Income (SUM)",
                UnoptimizedDB = new
                {
                    Average = unoptStats.Average,
                    Min = unoptStats.Min,
                    Max = unoptStats.Max,
                    Total = unoptStats.Total
                },
                OptimizedDB = new
                {
                    Average = optStats.Average,
                    Min = optStats.Min,
                    Max = optStats.Max,
                    Total = optStats.Total
                },
                Improvement = CalculateImprovement(unoptStats.Average, optStats.Average)
            };
        }

        private async Task<object> CompareGetOrderWithDetails(int orderId, int iterations)
        {
            var unoptimizedOptions = new DbContextOptionsBuilder<UnoptimizedDbContext>()
                .UseSqlServer(_configuration.GetConnectionString("DefaultConnection"))
                .Options;

            var optimizedOptions = new DbContextOptionsBuilder<OptimizedDbContext>()
                .UseSqlServer(_configuration.GetConnectionString("OptimizedConnection"))
                .Options;

            var unoptimizedTimes = await MeasureAsync(
                () => new UnoptimizedDbContext(unoptimizedOptions),
                async ctx =>
                {
                    await ctx.Orders
                        .Include(o => o.User)
                        .Include(o => o.OrderDetails)
                        .ThenInclude(od => od.Product)
                        .FirstOrDefaultAsync(o => o.OrderID == orderId);
                },
                iterations);

            var optimizedTimes = await MeasureAsync(
                () => new OptimizedDbContext(optimizedOptions),
                async ctx =>
                {
                    await ctx.Orders
                        .Include(o => o.User)
                        .Include(o => o.OrderDetails)
                        .ThenInclude(od => od.Product)
                        .FirstOrDefaultAsync(o => o.OrderID == orderId);
                },
                iterations);

            var unoptStats = CalculateStats(unoptimizedTimes);
            var optStats = CalculateStats(optimizedTimes);

            return new
            {
                TestName = "Get Order With Details (JOIN)",
                UnoptimizedDB = new
                {
                    Average = unoptStats.Average,
                    Min = unoptStats.Min,
                    Max = unoptStats.Max,
                    Total = unoptStats.Total
                },
                OptimizedDB = new
                {
                    Average = optStats.Average,
                    Min = optStats.Min,
                    Max = optStats.Max,
                    Total = optStats.Total
                },
                Improvement = CalculateImprovement(unoptStats.Average, optStats.Average)
            };
        }
    }
}
