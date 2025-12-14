using Lab2.Models.Optimized;
using Microsoft.EntityFrameworkCore;

namespace Lab2.Data
{
    public class OptimizedDbContext : DbContext
    {
        public OptimizedDbContext(DbContextOptions<OptimizedDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .HasDatabaseName("IX_Users_Email");

            modelBuilder.Entity<User>()
                .HasIndex(u => u.CreatedAt)
                .HasDatabaseName("IX_Users_CreatedAt");

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.UserID)
                .HasDatabaseName("IX_Orders_UserID");

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderDate)
                .HasDatabaseName("IX_Orders_OrderDate");

            modelBuilder.Entity<Order>()
                .HasIndex(o => new { o.OrderDate, o.UserID })
                .HasDatabaseName("IX_Orders_OrderDate_UserID");

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.CategoryID)
                .HasDatabaseName("IX_Products_CategoryID");

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Name)
                .HasDatabaseName("IX_Products_Name");

            modelBuilder.Entity<OrderDetail>()
                .HasIndex(od => od.OrderID)
                .HasDatabaseName("IX_OrderDetails_OrderID");

            modelBuilder.Entity<OrderDetail>()
                .HasIndex(od => od.ProductID)
                .HasDatabaseName("IX_OrderDetails_ProductID");
        }
    }
}


