using Identity.API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Identity.Tests;

public class IdentityControllerTests
{
    [Fact]
    public void GetAll_ReturnsOkWithServiceName()
    {
        var controller = new IdentityController(NullLogger<IdentityController>.Instance);

        var result = controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        var service = okResult.Value.GetType().GetProperty("service")?.GetValue(okResult.Value);
        Assert.Equal("Identity", service);
    }

    [Fact]
    public void GetById_ReturnsOkWithRequestedId()
    {
        var controller = new IdentityController(NullLogger<IdentityController>.Instance);

        var result = controller.GetById(99);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        var id = okResult.Value.GetType().GetProperty("id")?.GetValue(okResult.Value);
        Assert.Equal(99, id);
    }
}
