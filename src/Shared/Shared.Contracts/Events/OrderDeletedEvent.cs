namespace Shared.Contracts.Events;

public record OrderDeletedEvent(
    int OrderId,
    int CustomerId,
    DateTime DeletedAt
);
