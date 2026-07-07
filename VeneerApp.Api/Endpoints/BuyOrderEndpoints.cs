using VeneerApp.Api.Data;
using VeneerApp.Api.Models;
using VeneerApp.Api.Services;
using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Endpoints;

/// <summary>
/// Maps CRUD endpoints for <see cref="BuyOrder"/> under the <c>/buyorders</c> route,
/// plus GenAI-powered voice add (<c>POST /buyorders/voice</c>) and natural-language
/// query (<c>POST /buyorders/query</c>) endpoints.
/// </summary>
public static class BuyOrderEndpoints
{
    public static IEndpointRouteBuilder MapBuyOrderEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/buyorders");

        group.MapGet("/", async (string? supplier, IBuyOrderStore store, CancellationToken cancellationToken) =>
            {
                var orders = string.IsNullOrWhiteSpace(supplier)
                    ? await store.GetAllAsync(cancellationToken)
                    : await store.GetBySupplierAsync(supplier, cancellationToken);

                return Results.Ok(orders);
            })
            .WithName("GetBuyOrders");

        group.MapGet("/{id:guid}", async (Guid id, IBuyOrderStore store, CancellationToken cancellationToken) =>
                await store.GetByIdAsync(id, cancellationToken) is { } order ? Results.Ok(order) : Results.NotFound())
            .WithName("GetBuyOrderById");

        group.MapPost("/", async (BuyOrderRequest request, IBuyOrderStore store, CancellationToken cancellationToken) =>
            {
                if (Validate(request) is { } errors)
                {
                    return Results.ValidationProblem(errors);
                }

                var order = ToBuyOrder(request);
                await store.AddAsync(order, cancellationToken);
                return Results.Created($"/buyorders/{order.Id}", order);
            })
            .WithName("CreateBuyOrder");

        group.MapPut("/{id:guid}", async (Guid id, BuyOrderRequest request, IBuyOrderStore store, CancellationToken cancellationToken) =>
            {
                if (Validate(request) is { } errors)
                {
                    return Results.ValidationProblem(errors);
                }

                if (await store.GetByIdAsync(id, cancellationToken) is null)
                {
                    return Results.NotFound();
                }

                var order = ToBuyOrder(request);
                order.Id = id;
                await store.UpdateAsync(order, cancellationToken);
                return Results.Ok(order);
            })
            .WithName("UpdateBuyOrder");

        group.MapDelete("/{id:guid}", async (Guid id, IBuyOrderStore store, CancellationToken cancellationToken) =>
                await store.RemoveAsync(id, cancellationToken) ? Results.NoContent() : Results.NotFound())
            .WithName("DeleteBuyOrder");

        // GenAI: turn a spoken/typed instruction into a new buy order.
        group.MapPost("/voice", async (VoiceCommandRequest request, IBuyOrderStore store, IBuyOrderAiService ai, CancellationToken cancellationToken) =>
            {
                if (string.IsNullOrWhiteSpace(request.Text))
                {
                    return Results.ValidationProblem(new Dictionary<string, string[]>
                    {
                        [nameof(request.Text)] = ["Command text is required."]
                    });
                }

                var order = await ai.ParseBuyOrderAsync(request.Text, cancellationToken);

                if (ValidateOrder(order) is { } errors)
                {
                    return Results.ValidationProblem(errors);
                }

                await store.AddAsync(order, cancellationToken);
                return Results.Created($"/buyorders/{order.Id}", order);
            })
            .WithName("CreateBuyOrderFromVoice");

        // GenAI: interpret a natural-language query and return the matching orders.
        group.MapPost("/query", async (VoiceCommandRequest request, IBuyOrderStore store, IBuyOrderAiService ai, CancellationToken cancellationToken) =>
            {
                var intent = await ai.InterpretQueryAsync(request.Text ?? string.Empty, cancellationToken);

                var orders = string.IsNullOrWhiteSpace(intent.SupplierName)
                    ? await store.GetAllAsync(cancellationToken)
                    : await store.GetBySupplierAsync(intent.SupplierName, cancellationToken);

                var ordered = orders.OrderByDescending(o => o.OrderDate).ToList();

                var summary = string.IsNullOrWhiteSpace(intent.SupplierName)
                    ? $"Showing all {ordered.Count} buy order(s)."
                    : $"Found {ordered.Count} buy order(s) for supplier matching '{intent.SupplierName}'.";

                return Results.Ok(new BuyOrderQueryResponse(intent.SupplierName, summary, ordered));
            })
            .WithName("QueryBuyOrders");

        return routes;
    }

    private static BuyOrder ToBuyOrder(BuyOrderRequest request) => new()
    {
        SupplierName = request.SupplierName,
        Quality = request.Quality,
        Quantity = request.Quantity,
        Unit = request.Unit,
        UnitPrice = request.UnitPrice,
        Currency = request.Currency,
        OrderDate = request.OrderDate ?? DateOnly.FromDateTime(DateTime.Today),
        Notes = request.Notes
    };

    private static Dictionary<string, string[]>? Validate(BuyOrderRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.SupplierName))
        {
            errors[nameof(request.SupplierName)] = ["Supplier name is required."];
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

    private static Dictionary<string, string[]>? ValidateOrder(BuyOrder order)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(order.SupplierName))
        {
            errors[nameof(order.SupplierName)] = ["Could not determine a supplier from the command."];
        }

        if (order.Quantity <= 0)
        {
            errors[nameof(order.Quantity)] = ["Could not determine a valid quantity from the command."];
        }

        if (order.UnitPrice < 0)
        {
            errors[nameof(order.UnitPrice)] = ["Unit price cannot be negative."];
        }

        return errors.Count > 0 ? errors : null;
    }
}
