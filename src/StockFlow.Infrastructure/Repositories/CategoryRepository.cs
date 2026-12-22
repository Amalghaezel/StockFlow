using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Infrastructure.Persistence;
namespace StockFlow.Infrastructure.Repositories;
public class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    public Task<List<Category>> GetAllAsync(CancellationToken ct)
    => db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct);

    public Task<bool> ExistsAsync(int id, CancellationToken ct)
    => db.Categories.AnyAsync(c => c.Id == id, ct);
}
