using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockFlow.Api.Dtos;
using StockFlow.Api.Models;
namespace StockFlow.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController(AppDbContext db) : ControllerBase
{
    // Add a new product
    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateDto dto)
    {
        var p = new Product
        {
            Sku = dto.Sku,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Quantity = dto.Quantity,
            ReorderLevel = 5,
            IsActive = false
        };
        db.Products.Add(p);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = p.Id }, p.ToReadDto());
    }

    // POST /api/v1/products/{productId}/movements
    [HttpPost("{productId:int}/movements")]
    public async Task<IActionResult> MovementStock(int productId, ProductCreateDto dto)
    {
        if (dto.Quantity <= 0)
        {
            return Problem(statusCode: 422, title: "Quantite invalide");
        }
        var p = await db.Products.FindAsync(productId);
        if (p is null) return NotFound();
        p.Quantity += dto.Quantity;
        p.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(new
        {
            message = "Mouvement de stock enregistre avec succes",
            product = p.ToReadDto()
        });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetAll()
    {
        var items = await db.Products.AsNoTracking()
        .OrderBy(p => p.Name).ToListAsync();
        return Ok(items.Select(p => p.ToReadDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetById(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();
        return Ok(p.ToReadDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductUpdateDto dto)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();
        p.Name = dto.Name; p.Price = dto.Price; p.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(new
        {
            message = "Produit mis a jour avec succes",
            product = p.ToReadDto()
        });
    }

    // Delete a product
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();
        db.Products.Remove(p);
        await db.SaveChangesAsync();
        return Ok(new { message = "Produit supprime avec succes" });
    }
}