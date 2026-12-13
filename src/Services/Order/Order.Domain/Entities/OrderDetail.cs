namespace Order.Domain.Entities;

public class OrderDetail : AuditableEntity
{
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Discount { get; set; }

    public int ProductId { get; set; }

    public int OrderId { get; set; }
    public CustomerOrder? Order { get; set; }

    public decimal LineTotal => Math.Max(0, UnitPrice * Quantity - Discount);
}
