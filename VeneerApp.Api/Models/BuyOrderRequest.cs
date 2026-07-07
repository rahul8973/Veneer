using VeneerApp.Shared.Enums;

namespace VeneerApp.Api.Models;

/// <summary>
/// Request payload for creating or updating a buy order.
/// The server owns the identifier and the computed total, so they are not accepted here.
/// </summary>
public record BuyOrderRequest(
    string SupplierName,
    LogQuality Quality,
    decimal Quantity,
    UnitOfMeasure Unit,
    decimal UnitPrice,
    Currency Currency = Currency.NPR,
    DateOnly? OrderDate = null,
    string? Notes = null);
