using Customer.API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Customer.Tests;

public class CustomerControllerTests
{
    [Fact]
    public void GetAll_ReturnsOkWithServiceName()
    {
        var controller = new CustomerController(NullLogger<CustomerController>.Instance);

        var result = controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        var service = okResult.Value.GetType().GetProperty("service")?.GetValue(okResult.Value);
        Assert.Equal("Customer", service);
    }

    [Fact]
    public void GetById_ReturnsOkWithRequestedId()
    {
        var controller = new CustomerController(NullLogger<CustomerController>.Instance);

        var result = controller.GetById(7);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        var id = okResult.Value.GetType().GetProperty("id")?.GetValue(okResult.Value);
        Assert.Equal(7, id);
    }
}
