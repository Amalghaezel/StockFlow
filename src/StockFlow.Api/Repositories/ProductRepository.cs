using Microsoft.EntityFrameworkCore;
using StockFlow.Api.Models;

public interface IProductRepository
{
    Task<Product?> GetDetailsAsync(int id, CancellationToken ct);
    Task<List<Product>> GetLowStockAsync(CancellationToken ct);
}

public class ProductRepository(AppDbContext db) : IProductRepository
{
    public Task<Product?> GetDetailsAsync(int id, CancellationToken ct)
    => db.Products.AsNoTracking()
    .Include(p => p.Category)
    .Include(p => p.ProductSuppliers).ThenInclude(ps => ps.Supplier)
    .AsSplitQuery()
    .FirstOrDefaultAsync(p => p.Id == id, ct);
    public Task<List<Product>> GetLowStockAsync(CancellationToken ct)
    => db.Products.AsNoTracking()
    .Where(p => p.IsActive && p.Quantity <= p.ReorderLevel)
    .OrderBy(p => p.Quantity).ToListAsync(ct);
}

