
using StockFlow.Application.Dtos;
using StockFlow.Domain.Entities;
namespace StockFlow.Application.Mapping;

using AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductReadDto>();
        CreateMap<Product, ProductDetailsDto>()
        .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name));
        CreateMap<ProductCreateDto, Product>();
        CreateMap<User, UserDto>();
    }

}