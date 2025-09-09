using ConsoleApp10.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp10.Context
{
    class KontaktHomeDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.
                UseLazyLoadingProxies()
                .UseSqlServer("Data Source=LAPTOP-1QHMBOUE;Initial Catalog=KontaktHomeDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
