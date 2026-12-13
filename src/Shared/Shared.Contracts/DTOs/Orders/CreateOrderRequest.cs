using System.ComponentModel.DataAnnotations;

namespace Shared.Contracts.DTOs.Orders;

public class CreateOrderRequest
{
    [Range(1, int.MaxValue)]
    public int CustomerId { get; init; }

    [StringLength(40)]
    public string? CashierId { get; init; }

    [Range(0, double.MaxValue)]
    public decimal Discount { get; init; }

    [StringLength(500)]
    public string? Comments { get; init; }

    [Required]
    [MinLength(1, ErrorMessage = "An order must contain at least one line.")]
    public List<CreateOrderDetailRequest> Details { get; init; } = [];
}

public class CreateOrderDetailRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; init; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }

    [Range(0, double.MaxValue)]
    public decimal Discount { get; init; }
}
