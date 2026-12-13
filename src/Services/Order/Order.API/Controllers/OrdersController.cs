using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order.API.Mapping;
using Order.Domain.Entities;
using Order.Domain.Interfaces;
using Shared.Contracts.DTOs.Orders;

namespace Order.API.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController(IOrderService orderService, ILogger<OrdersController> logger) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrders([FromQuery] int? customerId, [FromQuery] string? cashierId,
        CancellationToken cancellationToken)
    {
        var orders = await orderService.GetOrdersAsync(customerId, cashierId, cancellationToken);
        return Ok(orders.Select(o => o.ToDto()));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrder(int id, CancellationToken cancellationToken)
    {
        var order = await orderService.GetOrderAsync(id, cancellationToken);
        return order == null ? NotFound() : Ok(order.ToDto());
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Details.Any(d => d is null))
        {
            ModelState.AddModelError(nameof(request.Details), "Order lines cannot be null.");
            return ValidationProblem(ModelState);
        }

        var order = new CustomerOrder
        {
            CustomerId = request.CustomerId,
            CashierId = request.CashierId,
            Discount = request.Discount,
            Comments = request.Comments,
            CreatedBy = request.CashierId,
            UpdatedBy = request.CashierId
        };

        foreach (var detail in request.Details)
        {
            order.OrderDetails.Add(new OrderDetail
            {
                ProductId = detail.ProductId,
                UnitPrice = detail.UnitPrice,
                Quantity = detail.Quantity,
                Discount = detail.Discount,
                CreatedBy = request.CashierId,
                UpdatedBy = request.CashierId
            });
        }

        var created = await orderService.CreateOrderAsync(order, cancellationToken);
        logger.LogInformation("Order {OrderId} created for customer {CustomerId}", created.Id, created.CustomerId);

        return CreatedAtAction(nameof(GetOrder), new { id = created.Id }, created.ToDto());
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateOrder(int id, [FromBody] UpdateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var order = await orderService.UpdateOrderAsync(id, request.Discount, request.Comments, cancellationToken);
        return order == null ? NotFound() : Ok(order.ToDto());
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteOrder(int id, CancellationToken cancellationToken)
    {
        return await orderService.DeleteOrderAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
