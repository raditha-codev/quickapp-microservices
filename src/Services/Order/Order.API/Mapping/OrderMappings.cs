using Order.Domain.Entities;
using Shared.Contracts.DTOs.Orders;

namespace Order.API.Mapping;

public static class OrderMappings
{
    public static OrderDto ToDto(this CustomerOrder order) => new(
        order.Id,
        order.CustomerId,
        order.CashierId,
        order.Discount,
        order.Comments,
        order.Subtotal,
        order.Total,
        order.CreatedDate,
        order.UpdatedDate,
        order.OrderDetails.OrderBy(d => d.Id).Select(d => d.ToDto()).ToList());

    public static OrderDetailDto ToDto(this OrderDetail detail) => new(
        detail.Id,
        detail.ProductId,
        detail.UnitPrice,
        detail.Quantity,
        detail.Discount,
        detail.LineTotal);
}
