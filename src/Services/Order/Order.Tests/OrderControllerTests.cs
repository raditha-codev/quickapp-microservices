using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Order.API.Controllers;
using Xunit;

namespace Order.Tests;

public class OrderControllerTests
{
    [Fact]
    public void GetAll_ReturnsOkWithServiceName()
    {
        var controller = new OrderController(NullLogger<OrderController>.Instance);

        var result = controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        var service = okResult.Value.GetType().GetProperty("service")?.GetValue(okResult.Value);
        Assert.Equal("Order", service);
    }

    [Fact]
    public void GetById_ReturnsOkWithRequestedId()
    {
        var controller = new OrderController(NullLogger<OrderController>.Instance);

        var result = controller.GetById(42);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        var id = okResult.Value.GetType().GetProperty("id")?.GetValue(okResult.Value);
        Assert.Equal(42, id);
    }
}
