using Microsoft.EntityFrameworkCore;

namespace MarketSatisSistemi.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<User> Users { get; set; } // BU SƏTRİN OLDUĞUNDAN ƏMİN OL
    }
}