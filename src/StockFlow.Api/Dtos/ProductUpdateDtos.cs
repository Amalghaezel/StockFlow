//updateProductDto.cs with heritage from ProductCreateDto.cs
namespace StockFlow.Api.Dtos;
public record ProductUpdateDto : ProductCreateDto   
{
   public int ReorderLevel { get; init; } = 0;
   public bool IsActive { get; init; } = true;
}