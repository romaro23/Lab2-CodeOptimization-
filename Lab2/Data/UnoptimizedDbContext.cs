using Lab2.Models.Unoptimized;
using Microsoft.EntityFrameworkCore;

namespace Lab2.Data
{
    public class UnoptimizedDbContext : DbContext
    {
        public UnoptimizedDbContext(DbContextOptions<UnoptimizedDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    }
}


