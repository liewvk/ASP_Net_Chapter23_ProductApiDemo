using Microsoft.EntityFrameworkCore;
using ProductApiDemo.Models;

namespace ProductApiDemo.Data;

public class ProductContext : DbContext
{
    public ProductContext(
        DbContextOptions<ProductContext> options)
        : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Notebook",
                Price = 12.50m,
                Stock = 20
            },
            new Product
            {
                Id = 2,
                Name = "Pen",
                Price = 2.00m,
                Stock = 100
            });
    }
}

