using Microsoft.EntityFrameworkCore;
using Models;

namespace DataAccess.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "History", DisplayOrder = 3, Photo = "https://example.com/h.jpg" },
                new Category { Id = 2, Name = "Phone", DisplayOrder = 4, Photo = "https://example.com/p.jpg" },
                new Category { Id = 3, Name = "Fantasy", DisplayOrder = 5, Photo = "https://example.com/f.jpg" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Title = "Book A", Author = "Author X", ISBN = "111", ListPrice = 20, Price = 18, Price50 = 15, Price100 = 10, Photo = "https://picsum.photos/id/101/300/300", CategoryId = 1 },
                new Product { Id = 2, Title = "Book B", Author = "Author Y", ISBN = "222", ListPrice = 25, Price = 23, Price50 = 20, Price100 = 15, Photo = "https://picsum.photos/id/102/300/300", CategoryId = 2 }
            );
        }
    }
}
