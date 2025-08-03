using Bogus;
using Microsoft.EntityFrameworkCore;
using SoftDeleteAPI.Models;

namespace SoftDeleteAPI.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public virtual DbSet<Product?> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().HasQueryFilter(p => !p.IsDeleted);
    }
    
    public static async Task SeedDataAsync(ApplicationDbContext context)
    {
        if (await context.Products.AnyAsync())
            return; // DB already seeded

        var faker = new Faker<Product>()
            .RuleFor(p => p.Name, f => f.Commerce.ProductName())
            .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
            .RuleFor(p => p.Price, f => decimal.Parse(f.Commerce.Price(1, 1000)));
        
        var products = faker.Generate(30);

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}

