using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Services;

public class StockService(
    IProductRepository products,
    IUnitOfWork uow) : IStockService
{
    public async Task<MovementResultDto> RecordMovementAsync(
        int productId,
        MovementCreateDto dto,
        int? userId,
        CancellationToken ct)
    {
        var product = await products.GetByIdAsync(productId, ct)
            ?? throw new NotFoundException("Produit", productId);

        var movement = product.ApplyMovement(
            dto.Type,
            dto.Quantity,
            dto.Reason,
            userId);

        await uow.SaveChangesAsync(ct);

        return new MovementResultDto(
            product.Id,
            product.Name,
            movement.Type,
            movement.Quantity,
            product.Quantity,
            movement.Reason);
    }

    public async Task<IReadOnlyList<MovementReadDto>> GetHistoryAsync(
        int productId,
        CancellationToken ct)
    {
        if (await products.GetByIdAsync(productId, ct) is null)
            throw new NotFoundException("Produit", productId);

        var movements = await products.GetMovementsAsync(productId, ct);
        return movements
            .Select(m => new MovementReadDto(
                m.Id,
                m.Type,
                m.Quantity,
                new DateTimeOffset(DateTime.SpecifyKind(m.Date, DateTimeKind.Utc)),
                m.Reason,
                m.UserId))
            .ToList();
    }
}