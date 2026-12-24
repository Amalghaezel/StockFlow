using AutoMapper;
using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;
using static StockFlow.Domain.Exceptions.DomainExceptions;

namespace StockFlow.Application.Services;

public class ProductService(
    IProductRepository products,
    ICategoryRepository categories,
    IUnitOfWork uow,
    IMapper mapper) : IProductService
{
    public async Task<List<ProductReadDto>> GetAllAsync(
        CancellationToken ct)
        => mapper.Map<List<ProductReadDto>>(
            await products.GetAllAsync(ct));

    public async Task<ProductReadDto> GetByIdAsync(
        int id,
        CancellationToken ct)
    {
        var p = await products.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Produit", id);

        return mapper.Map<ProductReadDto>(p);
    }

    public async Task<ProductDetailsDto> GetDetailsAsync(
        int id,
        CancellationToken ct)
    {
        var p = await products.GetDetailsAsync(id, ct)
            ?? throw new NotFoundException("Produit", id);

        return mapper.Map<ProductDetailsDto>(p);
    }

    public async Task<List<ProductReadDto>> GetLowStockAsync(
        CancellationToken ct)
        => mapper.Map<List<ProductReadDto>>(
            await products.GetLowStockAsync(ct));

    public async Task<ProductReadDto> CreateAsync(
        ProductCreateDto dto,
        CancellationToken ct)
    {
        if (await products.SkuExistsAsync(dto.Sku, ct))
            throw new ConflictException(
                $"Le SKU {dto.Sku} existe déjà");

        if (!await categories.ExistsAsync(dto.CategoryId, ct))
            throw new NotFoundException(
                "Catégorie", dto.CategoryId);

        var product = mapper.Map<Product>(dto);

        products.Add(product);

        await uow.SaveChangesAsync(ct);

        return mapper.Map<ProductReadDto>(product);
    }

    public async Task UpdateAsync(
        int id,
        ProductUpdateDto dto,
        CancellationToken ct)
    {
        var p = await products.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Produit", id);

        mapper.Map(dto, p);

        p.UpdatedAt = DateTime.UtcNow;

        await uow.SaveChangesAsync(ct);
    }

    public async Task<int> RecordMovementAsync(
     int productId,
     MovementCreateDto dto,
     int? userId,
     CancellationToken ct)
    {
        var p = await products.GetByIdAsync(productId, ct)
            ?? throw new NotFoundException(
                "Produit", productId);

        p.ApplyMovement(
            dto.Type,
            dto.Quantity,
            dto.Reason,
            userId);

        await uow.SaveChangesAsync(ct);

        return p.Quantity;
    }

    public Task<IReadOnlyList<MovementReadDto>> GetHistoryAsync(int productId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    Task<object?> IProductService.GetByIdAsync(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}