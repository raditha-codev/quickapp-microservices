using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Product.API.Controllers;
using Xunit;

namespace Product.Tests;

public class ProductControllerTests
{
    [Fact]
    public void GetAll_ReturnsOkWithServiceName()
    {
        var controller = new ProductController(NullLogger<ProductController>.Instance);

        var result = controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        var service = okResult.Value.GetType().GetProperty("service")?.GetValue(okResult.Value);
        Assert.Equal("Product", service);
    }

    [Fact]
    public void GetById_ReturnsOkWithRequestedId()
    {
        var controller = new ProductController(NullLogger<ProductController>.Instance);

        var result = controller.GetById(15);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        var id = okResult.Value.GetType().GetProperty("id")?.GetValue(okResult.Value);
        Assert.Equal(15, id);
    }
}
