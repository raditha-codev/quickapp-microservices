using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Order.Domain.Entities;

namespace Order.Infrastructure.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<CustomerOrder> Orders => Set<CustomerOrder>();

    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // SQLite does not store DateTimeKind; all timestamps are written as UTC.
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        const string priceDecimalType = "decimal(18,2)";

        modelBuilder.Entity<CustomerOrder>(order =>
        {
            order.ToTable("Orders");
            order.Property(o => o.Comments).HasMaxLength(500);
            order.Property(o => o.Discount).HasColumnType(priceDecimalType);
            order.Property(o => o.CashierId).HasMaxLength(40);
            order.Property(o => o.CreatedBy).HasMaxLength(40);
            order.Property(o => o.UpdatedBy).HasMaxLength(40);
            order.HasIndex(o => o.CustomerId);
            order.HasIndex(o => o.CashierId);
            order.Ignore(o => o.Subtotal);
            order.Ignore(o => o.Total);
            order.HasMany(o => o.OrderDetails)
                .WithOne(d => d.Order)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderDetail>(detail =>
        {
            detail.ToTable("OrderDetails");
            detail.Property(d => d.UnitPrice).HasColumnType(priceDecimalType);
            detail.Property(d => d.Discount).HasColumnType(priceDecimalType);
            detail.Property(d => d.CreatedBy).HasMaxLength(40);
            detail.Property(d => d.UpdatedBy).HasMaxLength(40);
            detail.HasIndex(d => d.ProductId);
            detail.Ignore(d => d.LineTotal);
        });
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        AddAuditInfo();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        AddAuditInfo();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void AddAuditInfo()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedDate = now;
                entry.Entity.UpdatedDate = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedDate = now;
            }
        }
    }
}

internal sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : DateTime.SpecifyKind(v, DateTimeKind.Utc),
    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
