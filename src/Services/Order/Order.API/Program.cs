using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Order.Domain.Interfaces;
using Order.Infrastructure.Data;
using Order.Infrastructure.Services;
using Shared.Contracts.Events;
using Shared.Infrastructure.Messaging;
using Shared.Infrastructure.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks().AddDbContextCheck<OrderDbContext>();

builder.Services.AddDbContext<OrderDbContext>((sp, options) =>
    options.UseSqlite(sp.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.")));

// Callers forward the access token issued by the QuickApp monolith (OpenIddict) for the order-service audience.
var auth = builder.Configuration.GetSection("Auth");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = auth["Authority"];
        options.Audience = auth["Audience"] ?? "order-service";
        options.RequireHttpsMetadata = auth.GetValue("RequireHttpsMetadata", true);
        options.MapInboundClaims = false;

        // The issuer in tokens is the monolith's public URL, which can differ from the Authority used for discovery.
        if (!string.IsNullOrWhiteSpace(auth["ValidIssuer"]))
            options.TokenValidationParameters.ValidIssuer = auth["ValidIssuer"];
    });
builder.Services.AddAuthorization();

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddSingleton<IIntegrationEventPublisher, LoggingIntegrationEventPublisher>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/healthz");

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    await dbContext.Database.MigrateAsync();

    if (app.Configuration.GetValue<bool>("SeedDemoData"))
        await OrderDbSeeder.SeedDemoDataAsync(dbContext);
}

app.Run();

public partial class Program;
