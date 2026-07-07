using VeneerApp.Api.Data;
using VeneerApp.Api.Models;
using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Endpoints;

/// <summary>
/// Maps CRUD endpoints for <see cref="SellOrder"/> under the <c>/sellorders</c> route,
/// including optional customer filtering via <c>GET /sellorders?customer=</c>.
/// </summary>
public static class SellOrderEndpoints
{
    public static IEndpointRouteBuilder MapSellOrderEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/sellorders");

        group.MapGet("/", async (string? customer, ISellOrderStore store, CancellationToken cancellationToken) =>
            {
                var orders = string.IsNullOrWhiteSpace(customer)
                    ? await store.GetAllAsync(cancellationToken)
                    : await store.GetByCustomerAsync(customer, cancellationToken);

                return Results.Ok(orders);
            })
            .WithName("GetSellOrders");

        group.MapGet("/{id:guid}", async (Guid id, ISellOrderStore store, CancellationToken cancellationToken) =>
                await store.GetByIdAsync(id, cancellationToken) is { } order ? Results.Ok(order) : Results.NotFound())
            .WithName("GetSellOrderById");

        group.MapPost("/", async (SellOrderRequest request, ISellOrderStore store, CancellationToken cancellationToken) =>
            {
                if (Validate(request) is { } errors)
                {
                    return Results.ValidationProblem(errors);
                }

                var order = ToSellOrder(request);
                await store.AddAsync(order, cancellationToken);
                return Results.Created($"/sellorders/{order.Id}", order);
            })
            .WithName("CreateSellOrder");

        group.MapPut("/{id:guid}", async (Guid id, SellOrderRequest request, ISellOrderStore store, CancellationToken cancellationToken) =>
            {
                if (Validate(request) is { } errors)
                {
                    return Results.ValidationProblem(errors);
                }

                if (await store.GetByIdAsync(id, cancellationToken) is null)
                {
                    return Results.NotFound();
                }

                var order = ToSellOrder(request);
                order.Id = id;
                await store.UpdateAsync(order, cancellationToken);
                return Results.Ok(order);
            })
            .WithName("UpdateSellOrder");

        group.MapDelete("/{id:guid}", async (Guid id, ISellOrderStore store, CancellationToken cancellationToken) =>
                await store.RemoveAsync(id, cancellationToken) ? Results.NoContent() : Results.NotFound())
            .WithName("DeleteSellOrder");

        return routes;
    }

    private static SellOrder ToSellOrder(SellOrderRequest request) => new()
    {
        CustomerName = request.CustomerName,
        Quality = request.Quality,
        Quantity = request.Quantity,
        Unit = request.Unit,
        UnitPrice = request.UnitPrice,
        Currency = request.Currency,
        OrderDate = request.OrderDate ?? DateOnly.FromDateTime(DateTime.Today),
        Notes = request.Notes
    };

    private static Dictionary<string, string[]>? Validate(SellOrderRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            errors[nameof(request.CustomerName)] = ["Customer name is required."];
        }

        if (request.Quantity <= 0)
        {
            errors[nameof(request.Quantity)] = ["Quantity must be greater than zero."];
        }

        if (request.UnitPrice < 0)
        {
            errors[nameof(request.UnitPrice)] = ["Unit price cannot be negative."];
        }

        return errors.Count > 0 ? errors : null;
    }
}
