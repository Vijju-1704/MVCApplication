using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using ServiceLifetimeDemo.Models;

namespace ServiceLifetimeDemo.Data
{
    
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }

            public DbSet<Product> Products { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // Seed some initial data
                modelBuilder.Entity<Product>().HasData(
                    new Product { Id = 1, Name = "Laptop", Price = 999.99m, Stock = 10 },
                    new Product { Id = 2, Name = "Mouse", Price = 29.99m, Stock = 50 },
                    new Product { Id = 3, Name = "Keyboard", Price = 79.99m, Stock = 30 }
                );
            }
        }
    
}
