using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Models;
namespace StockFlow.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
private static readonly List<Product> _products =
[
new() { Id = 1, Sku = "PRD-001", Name = "Clavier mécanique", Price = 189.90m, Quantity = 25 },
new() { Id = 2, Sku = "PRD-002", Name = "Souris sans fil", Price = 59.00m, Quantity = 3 },
new() { Id = 3, Sku = "PRD-003", Name = "Écran 27 pouces", Price = 899.00m, Quantity = 8 }
];
[HttpGet]
public ActionResult<IEnumerable<Product>> GetAll() => Ok(_products);
[HttpGet("{id:int}")]
public ActionResult<Product> GetById(int id)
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