using System.Net;
using System.Net.Http.Json;
using Shared.Contracts.DTOs.Orders;
using Shared.Contracts.Events;

namespace Order.Tests;

public class OrdersApiTests : IClassFixture<OrderApiFactory>
{
    private readonly OrderApiFactory _factory;
    private readonly HttpClient _client;

    public OrdersApiTests(OrderApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateAuthenticatedClient();
    }

    private static CreateOrderRequest NewOrder(int customerId, string? cashierId = "cashier-1") => new()
    {
        CustomerId = customerId,
        CashierId = cashierId,
        Discount = 100,
        Comments = "Smoke order",
        Details =
        [
            new() { ProductId = 1, UnitPrice = 114234, Quantity = 2, Discount = 34 },
            new() { ProductId = 2, UnitPrice = 86990, Quantity = 1 }
        ]
    };

    [Fact]
    public async Task CreateOrder_PersistsOrderComputesTotalsAndPublishesEvent()
    {
        var response = await _client.PostAsJsonAsync("/api/orders", NewOrder(customerId: 10));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<OrderDto>();
        Assert.NotNull(created);
        Assert.Equal(10, created.CustomerId);
        Assert.Equal("cashier-1", created.CashierId);
        Assert.Equal(2, created.Details.Count);
        Assert.Equal(114234m * 2 - 34 + 86990, created.Subtotal);
        Assert.Equal(created.Subtotal - 100, created.Total);
        Assert.Equal($"/api/orders/{created.Id}", response.Headers.Location?.AbsolutePath);

        var fetched = await _client.GetFromJsonAsync<OrderDto>($"/api/orders/{created.Id}");
        Assert.Equal(created.Total, fetched!.Total);

        var evt = Assert.Single(_factory.Events.Published.OfType<OrderCreatedEvent>(), e => e.OrderId == created.Id);
        Assert.Equal(created.Total, evt.TotalAmount);
        Assert.Equal(2, evt.LineCount);
    }

    [Fact]
    public async Task GetOrders_FiltersByCustomerAndCashier()
    {
        await _client.PostAsJsonAsync("/api/orders", NewOrder(customerId: 21, cashierId: "cashier-a"));
        await _client.PostAsJsonAsync("/api/orders", NewOrder(customerId: 22, cashierId: "cashier-b"));

        var byCustomer = await _client.GetFromJsonAsync<List<OrderDto>>("/api/orders?customerId=21");
        Assert.All(byCustomer!, o => Assert.Equal(21, o.CustomerId));
        Assert.NotEmpty(byCustomer!);

        var byCashier = await _client.GetFromJsonAsync<List<OrderDto>>("/api/orders?cashierId=cashier-b");
        Assert.All(byCashier!, o => Assert.Equal("cashier-b", o.CashierId));
        Assert.NotEmpty(byCashier!);
    }

    [Fact]
    public async Task CreateOrder_WithoutLines_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/orders",
            new CreateOrderRequest { CustomerId = 1, Details = [] });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateAndDeleteOrder_RoundTrip()
    {
        var created = await (await _client.PostAsJsonAsync("/api/orders", NewOrder(customerId: 30)))
            .Content.ReadFromJsonAsync<OrderDto>();

        var updateResponse = await _client.PutAsJsonAsync($"/api/orders/{created!.Id}",
            new UpdateOrderRequest { Discount = 0, Comments = "No discount" });
        var updated = await updateResponse.Content.ReadFromJsonAsync<OrderDto>();
        Assert.Equal("No discount", updated!.Comments);
        Assert.Equal(updated.Subtotal, updated.Total);

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/orders/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/orders/{created.Id}")).StatusCode);
        Assert.Contains(_factory.Events.Published.OfType<OrderDeletedEvent>(), e => e.OrderId == created.Id);
    }

    [Fact]
    public async Task CreateOrder_WithNullLine_ReturnsBadRequest()
    {
        var response = await _client.PostAsync("/api/orders", JsonContent.Create(new
        {
            customerId = 1,
            details = new object?[] { null }
        }));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetOrder_ReturnsSameAmountsAndUtcTimestampsAsCreate()
    {
        var request = new CreateOrderRequest
        {
            CustomerId = 40,
            Discount = 0.125m,
            Details = [new() { ProductId = 1, UnitPrice = 10.555m, Quantity = 3, Discount = 0.005m }]
        };

        var created = await (await _client.PostAsJsonAsync("/api/orders", request)).Content.ReadFromJsonAsync<OrderDto>();
        var fetched = await _client.GetFromJsonAsync<OrderDto>($"/api/orders/{created!.Id}");

        Assert.Equal(created.Total, fetched!.Total);
        Assert.Equal(created.Details[0].UnitPrice, fetched.Details[0].UnitPrice);
        Assert.Equal(DateTimeKind.Utc, fetched.CreatedDate.Kind);
        Assert.Equal(created.CreatedDate, fetched.CreatedDate);
    }

    [Fact]
    public async Task Orders_RequireAToken()
    {
        var anonymous = _factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/orders")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await anonymous.PostAsJsonAsync("/api/orders", NewOrder(customerId: 50))).StatusCode);
    }

    [Theory]
    [InlineData("another-api", OrderApiFactory.Issuer)]
    [InlineData(OrderApiFactory.Audience, "https://attacker.test/")]
    public async Task Orders_RejectTokensForOtherAudiencesOrIssuers(string audience, string issuer)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", OrderApiFactory.CreateToken(audience, issuer));

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/orders")).StatusCode);
    }

    [Fact]
    public async Task HealthCheck_ReportsHealthy()
    {
        var response = await _factory.CreateClient().GetAsync("/healthz");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
