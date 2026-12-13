namespace Order.Domain.Entities;

/// <summary>
/// Order aggregate extracted from the QuickApp monolith (<c>QuickApp.Core.Models.Shop.Order</c>).
/// Customer, product and cashier are owned by other services and are referenced by id only.
/// </summary>
public class CustomerOrder : AuditableEntity
{
    public decimal Discount { get; set; }
    public string? Comments { get; set; }

    public string? CashierId { get; set; }
    public int CustomerId { get; set; }

    public ICollection<OrderDetail> OrderDetails { get; } = [];

    public decimal Subtotal => OrderDetails.Sum(d => d.LineTotal);

    public decimal Total => Math.Max(0, Subtotal - Discount);
}
