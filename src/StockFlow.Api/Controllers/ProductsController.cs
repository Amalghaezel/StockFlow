using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Dtos;
using StockFlow.Api.Models;
namespace StockFlow.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> _products =
    [
    new() { Id = 1, Sku = "PRD-001", Name = "Clavier mécanique", Price = 189.90m, Quantity = 25 },
new() { Id = 2, Sku = "PRD-002", Name = "Souris sans fil", Price = 59.00m, Quantity = 3 },
new() { Id = 3, Sku = "PRD-003", Name = "Écran 27 pouces", Price = 899.00m, Quantity = 8 }
    ];
    private int _nextId = _products.Max(p => p.Id) + 1;


    [HttpPost]
    public ActionResult<ProductReadDto> Create(ProductCreateDto dto)
    {
        if (_products.Any(p => p.Sku.Equals(dto.Sku,
        StringComparison.OrdinalIgnoreCase)))
            return Problem(statusCode: 409, title: "SKU déjà utilisé");
        var product = new Product
        {
            Id = _nextId,
            Sku = dto.Sku.ToUpperInvariant(),
            Name = dto.Name,
            Price = dto.Price,
            Quantity = dto.Quantity
        };
        _products.Add(product);
        _nextId++;
        return CreatedAtAction(nameof(GetById),
        new { id = product.Id, version = "1.0" },
        product.ToReadDto());
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, ProductUpdateDto dto)
    {
        var p = _products.FirstOrDefault(x => x.Id == id);
        if (p is null) return NotFound();
        p.Name = dto.Name; p.Price = dto.Price;
        p.ReorderLevel = dto.ReorderLevel; p.IsActive = dto.IsActive;
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    => _products.RemoveAll(x => x.Id == id) == 0
    ? NotFound() : NoContent();

///<summary>Liste les produits, filtrables par nom.</summary>
/// <param name="search"></param>
/// <param name="activeOnly"></param>
/// <returns></returns>
    [HttpGet]
    public ActionResult<IEnumerable<ProductReadDto>> GetAll(
    [FromQuery] string? search, [FromQuery] bool activeOnly = false)
    { //filtrer _products, puis Select(p => p.ToReadDto())
      //add filtering by search and activeOnly
        var filteredProducts = _products.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            filteredProducts = filteredProducts.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            p.Sku.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        filteredProducts = filteredProducts.Where(p => p.IsActive == activeOnly);

        var result = filteredProducts.Select(p => p.ToReadDto());
        return Ok(result);
    }
    [HttpGet("{id:int}")]
    public ActionResult<ProductReadDto> GetById(int id)
    {
        var p = _products.FirstOrDefault(x => x.Id == id);
        return p is null ? NotFound() : Ok(p);
    }
    [HttpGet("sku/{sku}")]
    public ActionResult<Product> GetBySku(string sku)
    {
        var p = _products.FirstOrDefault(x =>
        x.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
        return p is null ? NotFound() : Ok(p);
    }
}
