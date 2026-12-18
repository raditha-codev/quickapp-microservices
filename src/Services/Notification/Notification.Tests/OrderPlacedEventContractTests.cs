using System.Text.Json;
using Notification.API.Controllers;
using Shared.Contracts.Events;
using Xunit;

namespace Notification.Tests;

public class OrderPlacedEventContractTests
{
    private static readonly JsonSerializerOptions WebJsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public void OrderPlacedEventDto_DeserializesFromOrderServiceJsonShape()
    {
        var orderId = Guid.Parse("11111111-2222-3333-4444-555555555555");
        var customerId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
        var placedAt = new DateTime(2026, 12, 18, 15, 30, 0, DateTimeKind.Utc);

        var orderServiceJson = $$"""
            {
              "orderId": "{{orderId}}",
              "customerId": "{{customerId}}",
              "totalAmount": 249.50,
              "placedAt": "2026-12-18T15:30:00Z"
            }
            """;

        var dto = JsonSerializer.Deserialize<OrderPlacedEventDto>(orderServiceJson, WebJsonOptions);

        Assert.NotNull(dto);
        Assert.Equal(orderId, dto.OrderId);
        Assert.Equal(customerId, dto.CustomerId);
        Assert.Equal(249.50m, dto.TotalAmount);
        Assert.Equal(placedAt, dto.PlacedAt.ToUniversalTime());
    }

    [Fact]
    public void OrderPlacedEventDto_MatchesSerializedSharedOrderPlacedEvent()
    {
        var sharedEvent = new OrderPlacedEvent(
            OrderId: Guid.NewGuid(),
            CustomerId: Guid.NewGuid(),
            TotalAmount: 99.95m,
            PlacedAt: new DateTime(2026, 12, 18, 10, 15, 30, DateTimeKind.Utc));

        var json = JsonSerializer.Serialize(sharedEvent, WebJsonOptions);
        var dto = JsonSerializer.Deserialize<OrderPlacedEventDto>(json, WebJsonOptions);

        Assert.NotNull(dto);
        Assert.Equal(sharedEvent.OrderId, dto.OrderId);
        Assert.Equal(sharedEvent.CustomerId, dto.CustomerId);
        Assert.Equal(sharedEvent.TotalAmount, dto.TotalAmount);
        Assert.Equal(sharedEvent.PlacedAt, dto.PlacedAt.ToUniversalTime());
    }

    [Fact]
    public void OrderPlacedEvent_RoundTripsThroughJsonSerialization()
    {
        var original = new OrderPlacedEvent(
            OrderId: Guid.NewGuid(),
            CustomerId: Guid.NewGuid(),
            TotalAmount: 1234.56m,
            PlacedAt: new DateTime(2026, 12, 18, 18, 45, 0, DateTimeKind.Utc));

        var json = JsonSerializer.Serialize(original, WebJsonOptions);
        var roundTripped = JsonSerializer.Deserialize<OrderPlacedEvent>(json, WebJsonOptions);

        Assert.NotNull(roundTripped);
        Assert.Equal(original, roundTripped);
    }
}
