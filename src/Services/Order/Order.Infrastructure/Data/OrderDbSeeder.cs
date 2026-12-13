using Microsoft.EntityFrameworkCore;
using Order.Domain.Entities;

namespace Order.Infrastructure.Data;

public static class OrderDbSeeder
{
    /// <summary>
    /// Seeds the demo orders the monolith used to create, referencing the monolith's seeded
    /// customers (1, 2) and products (1 = BMW M6, 2 = Nissan Patrol) by id.
    /// </summary>
    public static async Task SeedDemoDataAsync(OrderDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Orders.AnyAsync(cancellationToken))
            return;

        var order1 = new CustomerOrder { CustomerId = 1, Discount = 500 };
        order1.OrderDetails.Add(new OrderDetail { ProductId = 1, UnitPrice = 114234, Quantity = 1 });
        order1.OrderDetails.Add(new OrderDetail { ProductId = 2, UnitPrice = 86990, Quantity = 1 });

        var order2 = new CustomerOrder { CustomerId = 2 };
        order2.OrderDetails.Add(new OrderDetail { ProductId = 2, UnitPrice = 86990, Quantity = 1 });

        dbContext.Orders.AddRange(order1, order2);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
