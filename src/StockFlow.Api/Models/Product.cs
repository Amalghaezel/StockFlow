namespace StockFlow.Api.Models;
public class Product
{
public int Id { get; set; }
public string Sku { get; set; } = string.Empty;
public string Name { get; set; } = string.Empty;
public decimal Price { get; set; }
public int Quantity { get; set; }
public int ReorderLevel { get; set; } = 5;
public bool IsActive { get; set; } = true;
}