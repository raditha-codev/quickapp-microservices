using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Notification.API.Controllers;
using Notification.Infrastructure.Data;
using Xunit;

namespace Notification.Tests;

public class OrderPlacedEventEndpointTests : IClassFixture<OrderPlacedEventEndpointTests.NotificationApiFactory>
{
    private readonly HttpClient _client;

    public OrderPlacedEventEndpointTests(NotificationApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostOrderPlacedEvent_ValidPayload_Returns201WithPreviewUrl()
    {
        var dto = new OrderPlacedEventDto(
            OrderId: Guid.NewGuid(),
            CustomerId: Guid.NewGuid(),
            TotalAmount: 149.99m,
            PlacedAt: new DateTime(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc));

        var response = await _client.PostAsJsonAsync("/api/notification/events/order-placed", dto);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<OrderPlacedResponse>();
        Assert.NotNull(body);
        Assert.NotEqual(Guid.Empty, body.Id);
        Assert.Equal($"/api/notification/{body.Id}/preview", body.PreviewUrl);

        var previewResponse = await _client.GetAsync(body.PreviewUrl);
        Assert.Equal(HttpStatusCode.OK, previewResponse.StatusCode);
        Assert.Equal("text/html", previewResponse.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("""{"orderId":"not-a-guid","customerId":"bad","totalAmount":"invalid","placedAt":"not-a-date"}""")]
    [InlineData("{malformed json")]
    public async Task PostOrderPlacedEvent_InvalidPayload_Returns400(string invalidJson)
    {
        using var content = new StringContent(invalidJson, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/notification/events/order-placed", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private sealed record OrderPlacedResponse(Guid Id, string PreviewUrl);

    public sealed class NotificationApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _databaseName = $"NotificationTests-{Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var descriptorsToRemove = services
                    .Where(d =>
                        d.ServiceType == typeof(DbContextOptions<NotificationDbContext>) ||
                        d.ServiceType == typeof(IDbContextOptionsConfiguration<NotificationDbContext>))
                    .ToList();

                foreach (var descriptor in descriptorsToRemove)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<NotificationDbContext>(options =>
                    options.UseInMemoryDatabase(_databaseName));
            });
        }
    }
}
