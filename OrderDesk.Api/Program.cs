using Microsoft.EntityFrameworkCore;
using OrderDesk.Application.Abstractions;
using OrderDesk.Application.DTOs;
using OrderDesk.Application.Services;
using OrderDesk.Infrastructure;
using OrderDesk.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Data Source=orderdesk.db";

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<DashboardService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<OrderDeskContext>();
    await context.Database.EnsureCreatedAsync();
    await SeedData.EnsureCreatedAsync(context);
}

app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "orderdesk-api" }));

var products = app.MapGroup("/api/products").WithTags("Products");
products.MapGet("/", async (IProductRepository repository, CancellationToken ct) =>
    Results.Ok((await repository.ListAsync(ct)).Select(ProductResponse.From)));

products.MapGet("/alerts", async (DashboardService service, CancellationToken ct) =>
    Results.Ok((await service.GetInventoryAlertsAsync(ct)).Select(ProductResponse.From)));

var customers = app.MapGroup("/api/customers").WithTags("Customers");
customers.MapGet("/", async (ICustomerRepository repository, CancellationToken ct) =>
    Results.Ok((await repository.ListAsync(ct)).Select(CustomerResponse.From)));

var orders = app.MapGroup("/api/orders").WithTags("Orders");
orders.MapGet("/", async (OrderService service, CancellationToken ct) =>
    Results.Ok(await service.ListRecentAsync(ct)));

orders.MapGet("/{id:guid}", async Task<IResult> (Guid id, IOrderRepository repository, CancellationToken ct) =>
{
    var order = await repository.GetByIdAsync(id, ct);
    return order is null ? Results.NotFound() : Results.Ok(OrderResponse.From(order));
});

orders.MapPost("/", async Task<IResult> (CreateOrderRequest request, OrderService service, CancellationToken ct) =>
{
    try
    {
        var response = await service.CreateAsync(request, ct);
        return Results.Created($"/api/orders/{response.Id}", response);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (KeyNotFoundException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
});

app.Run();
