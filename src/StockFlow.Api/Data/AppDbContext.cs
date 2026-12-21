using Microsoft.EntityFrameworkCore;
using StockFlow.Api.Models;

public class AppDbContext(DbContextOptions<AppDbContext> options)
: DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
<<    public DbSet<Category> Categories => Set<Category>();        });
    }
}