using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StockFlow.Api.Data.Configurations;

public class ProductSupplierConfiguration : IEntityTypeConfiguration<global::ProductSupplier>
{
<<    public void Configure(EntityTypeBuilder<global::ProductSupplier> e)
    {
        e.HasKey(ps => new { ps.ProductId, ps.SupplierId });
        e.Property(ps => ps.UnitCost).HasPrecision(18, 2);
    }}