using Order.Domain.Entities;

namespace Order.Domain.Interfaces;

public interface IOrderService
{
    Task<IReadOnlyList<CustomerOrder>> GetOrdersAsync(int? customerId, string? cashierId,
        CancellationToken cancellationToken = default);
    Task<CustomerOrder?> GetOrderAsync(int id, CancellationToken cancellationToken = default);
    Task<CustomerOrder> CreateOrderAsync(CustomerOrder order, CancellationToken cancellationToken = default);
    Task<CustomerOrder?> UpdateOrderAsync(int id, decimal discount, string? comments,
        CancellationToken cancellationToken = default);
    Task<bool> DeleteOrderAsync(int id, CancellationToken cancellationToken = default);
}
