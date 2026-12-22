using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductApiDemo.Data;
using ProductApiDemo.Models;

namespace ProductApiDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductContext _db;

    public ProductsController(ProductContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Product>>>
        GetAll()
    {
        return await _db.Products.AsNoTracking()
            .OrderBy(p => p.Id).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>>
        GetById(int id)
    {
        var product = await _db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return NotFound();
        return product;
    }
    [HttpPost]
    public async Task<ActionResult<Product>> Create(
    ProductInput input)
    {
        var product = new Product
        {
            Name = input.Name.Trim(),
            Price = input.Price!.Value,
            Stock = input.Stock!.Value
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = product.Id }, product);
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, ProductInput input)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        product.Name = input.Name.Trim();
        product.Price = input.Price!.Value;
        product.Stock = input.Stock!.Value;

        await _db.SaveChangesAsync();
        return NoContent();
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return NoContent();
    }
[HttpGet]
public async Task<ActionResult<List<Product>>>
    GetAll(string? search)
{
    var query = _db.Products.AsNoTracking();
    if (!string.IsNullOrWhiteSpace(search))
    {
        string term = search.Trim();
        query = query.Where(p => p.Name.Contains(term));
    }
    return await query.OrderBy(p => p.Id).ToListAsync();
}

}

