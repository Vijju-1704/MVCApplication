using Microsoft.EntityFrameworkCore;

namespace MVCApplication.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed data
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Fiction" },
                new Category { Id = 2, Name = "Non-Fiction" },
                new Category { Id = 3, Name = "Science" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "1984", Author = "George Orwell", Price = 15.99m, CategoryId = 1, PublishedDate = new DateTime(1949, 6, 8) },
                new Book { Id = 2, Title = "Sapiens", Author = "Yuval Noah Harari", Price = 22.99m, CategoryId = 2, PublishedDate = new DateTime(2011, 1, 1) }
            );
        }
    }
}
