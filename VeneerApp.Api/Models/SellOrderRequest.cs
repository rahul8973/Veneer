using VeneerApp.Shared.Enums;

namespace VeneerApp.Api.Models;

/// <summary>
/// Request payload for creating or updating a sell order.
/// The server owns the identifier and the computed total, so they are not accepted here.
/// </summary>
public record SellOrderRequest(
    string CustomerName,
    LogQuality Quality,
    decimal Quantity,
    UnitOfMeasure Unit,
    decimal UnitPrice,
    Currency Currency = Currency.NPR,
    DateOnly? OrderDate = null,
    string? Notes = null);
