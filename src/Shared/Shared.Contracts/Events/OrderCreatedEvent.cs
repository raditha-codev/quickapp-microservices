namespace Shared.Contracts.Events;

/// <summary>
/// Integration event published by the Order service after an order is persisted.
/// Uses the integer identifiers shared with the QuickApp monolith (customers, products, users).
/// </summary>
public record OrderCreatedEvent(
    int OrderId,
    int CustomerId,
    string? CashierId,
    decimal TotalAmount,
    int LineCount,
    DateTime CreatedAt
);
