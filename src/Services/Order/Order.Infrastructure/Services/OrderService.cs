using Microsoft.EntityFrameworkCore;
using Order.Domain.Entities;
using Order.Domain.Interfaces;
using Order.Infrastructure.Data;
using Shared.Contracts.Events;

namespace Order.Infrastructure.Services;

public class OrderService(OrderDbContext dbContext, IIntegrationEventPublisher eventPublisher) : IOrderService
{
    public async Task<IReadOnlyList<CustomerOrder>> GetOrdersAsync(int? customerId, string? cashierId,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Orders.Include(o => o.OrderDetails).AsNoTracking();

        if (customerId.HasValue)
            query = query.Where(o => o.CustomerId == customerId.Value);

        if (!string.IsNullOrWhiteSpace(cashierId))
            query = query.Where(o => o.CashierId == cashierId);

        return await query.OrderBy(o => o.Id).ToListAsync(cancellationToken);
    }

    public Task<CustomerOrder?> GetOrderAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Orders.Include(o => o.OrderDetails).AsNoTracking()
            .SingleOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<CustomerOrder> CreateOrderAsync(CustomerOrder order, CancellationToken cancellationToken = default)
    {
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(cancellationToken);

        await eventPublisher.PublishAsync(new OrderCreatedEvent(
            order.Id, order.CustomerId, order.CashierId, order.Total, order.OrderDetails.Count, order.CreatedDate),
            cancellationToken);

        return order;
    }

    public async Task<CustomerOrder?> UpdateOrderAsync(int id, decimal discount, string? comments,
        CancellationToken cancellationToken = default)
    {
        var order = await dbContext.Orders.Include(o => o.OrderDetails)
            .SingleOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order == null)
            return null;

        order.Discount = discount;
        order.Comments = comments;
        await dbContext.SaveChangesAsync(cancellationToken);

        return order;
    }

    public async Task<bool> DeleteOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await dbContext.Orders.SingleOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order == null)
            return false;

        dbContext.Orders.Remove(order);
        await dbContext.SaveChangesAsync(cancellationToken);

        await eventPublisher.PublishAsync(new OrderDeletedEvent(order.Id, order.CustomerId, DateTime.UtcNow),
            cancellationToken);

        return true;
    }
}
