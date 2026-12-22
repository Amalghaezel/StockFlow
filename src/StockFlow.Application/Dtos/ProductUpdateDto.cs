using System.ComponentModel.DataAnnotations;

namespace StockFlow.Application.Dtos;
public record ProductUpdateDto : ProductCreateDto
{
    public int  ReorderLevel {get; set;} = 0 ; 
    public bool IsActive {get;set;}
}