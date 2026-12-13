namespace Shared.Contracts.DTOs.Orders;

public record OrderDto(
    int Id,
    int CustomerId,
    string? CashierId,
    decimal Discount,
    string? Comments,
    decimal Subtotal,
    decimal Total,
    DateTime CreatedDate,
    DateTime UpdatedDate,
    IReadOnlyList<OrderDetailDto> Details
);

public record OrderDetailDto(
    int Id,
    int ProductId,
    decimal UnitPrice,
    int Quantity,
    decimal Discount,
    decimal LineTotal
);
