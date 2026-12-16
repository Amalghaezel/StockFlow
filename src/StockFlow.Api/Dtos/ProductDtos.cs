using System.ComponentModel.DataAnnotations;

namespace StockFlow.Api.Dtos;
public record ProductReadDto(int Id, string Sku, string Name,
decimal Price, int Quantity, int ReorderLevel,
bool IsActive, bool IsLowStock);
public record ProductCreateDto
{
[Required, RegularExpression(@"^PRD-\d{3,}$")]
public string Sku { get; init; } = "";
[Required, StringLength(100, MinimumLength = 2)]
public string Name { get; init; } = "";

[Required, StringLength(100, MinimumLength = 5)]
public string Description { get; init; } = "";

[Range(0.01, 1_000_000)] public decimal Price { get; init; }
[Range(0, int.MaxValue)] public int Quantity { get; init; }
}