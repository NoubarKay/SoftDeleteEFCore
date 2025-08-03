using Microsoft.AspNetCore.Mvc;
using SoftDeleteAPI.Repositories;

namespace SoftDeleteAPI.Controllers;

[Microsoft.AspNetCore.Components.Route("/api/products")]
public class ProductController(IProductRepository productRepository) : ControllerBase
{
    [HttpGet("/")]
    public IActionResult GetAllProducts(bool isAdmin = false)
    {
        var products = productRepository.GetProducts(isAdmin);
        
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await productRepository.GetById(id);

        if (product == null)
        {
            return NotFound();
        }
        
        return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await productRepository.GetById(id);

        if (product != null) productRepository.DeleteProduct(product);
        
        return Ok();
    }

    [HttpPost("{id}/restore")]
    public async Task<IActionResult> RestoreProduct(int id)
    {
        productRepository.RestoreProduct(id);
        return Ok();
    } 
    
}