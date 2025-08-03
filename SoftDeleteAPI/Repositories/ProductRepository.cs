using Microsoft.EntityFrameworkCore;
using SoftDeleteAPI.Data;
using SoftDeleteAPI.Models;

namespace SoftDeleteAPI.Repositories;

public interface IProductRepository
{
    public IQueryable<Product?> GetProducts(bool isAdmin = false);
    public Task<Product?> GetById(int id);
    public void DeleteProduct(Product product);
    public void RestoreProduct(int id);
}

public class ProductRepository(ApplicationDbContext db) : IProductRepository
{
    public IQueryable<Product?> GetProducts(bool isAdmin = false)
    {
        if (isAdmin)
        {
            return db.Products.IgnoreQueryFilters();
        }
        return db.Products.AsQueryable();
    }

    public async Task<Product?> GetById(int id)
    {
        return await db.Products.FirstOrDefaultAsync(x => x.Id == id);
    }

    public void DeleteProduct(Product product)
    {
        product.IsDeleted = true;
        db.SaveChanges();
    }

    public void RestoreProduct(int id)
    {
        var product = db.Products.IgnoreQueryFilters().FirstOrDefault(x => x.Id == id);
        
        product.IsDeleted = false;
        db.SaveChanges();
    }
}