using System.Globalization;
using System.Text.RegularExpressions;
using VeneerApp.Shared.Enums;
using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Services;

/// <summary>
/// Shared text-to-model parsing helpers. Provides enum mapping used by the Azure OpenAI
/// service and a fully offline heuristic parser used as a fallback when Azure OpenAI is
/// not configured, so voice add/query still work without a subscription.
/// </summary>
public static class BuyOrderTextParser
{
    private static readonly Regex SupplierRegex = new(
        @"\b(?:from|by|supplier|seller)\s+(?<supplier>[A-Za-z][A-Za-z0-9 &'\-\.]*?)(?:\s+(?:at|for|with|priced)\b|\s*[@,\.]|$)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex QuantityRegex = new(
        @"(?<qty>\d+(?:\.\d+)?)\s*(?:cubic\s*met(?:er|re)s?|m3|cubic|kilograms?|kilos?|kgs?|logs?|units?)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex PriceRegex = new(
        @"(?:at|@|price(?:\s+of)?|rate(?:\s+of)?|rupees?|rs\.?)\s*(?:rs\.?\s*)?(?<price>\d+(?:\.\d+)?)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex NumberRegex = new(@"\d+(?:\.\d+)?", RegexOptions.Compiled);
    /// <summary>Builds a best-effort <see cref="BuyOrder"/> from free-form text without any LLM.</summary>
    public static BuyOrder HeuristicParse(string text)
    {
        text ??= string.Empty;

        var (quantity, unit) = ExtractQuantityAndUnit(text);

        return new BuyOrder
        {
            SupplierName = ExtractSupplier(text) ?? string.Empty,
            Quality = ParseQuality(text),
            Quantity = quantity,
            Unit = unit,
            UnitPrice = ExtractUnitPrice(text),
            Currency = ParseCurrency(text),
            OrderDate = DateOnly.FromDateTime(DateTime.Today),
            Notes = null
        };
    }

    /// <summary>Extracts a supplier name from a free-form query such as "orders from Ram Timber".</summary>
    public static string? ExtractSupplier(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var match = SupplierRegex.Match(text);
        if (match.Success)
        {
            var supplier = match.Groups["supplier"].Value.Trim().TrimEnd('.', ',');
            return supplier.Length > 0 ? supplier : null;
        }

        return null;
    }

    public static LogQuality ParseQuality(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return LogQuality.High;
        }

        var value = text.ToLowerInvariant();

        if (value.Contains("medium") || value.Contains("grade b") || value.Contains("b grade") || value.Contains("second"))
        {
            return LogQuality.Medium;
        }

        if (value.Contains("low") || value.Contains("grade c") || value.Contains("c grade") || value.Contains("third"))
        {
            return LogQuality.Low;
        }

        return LogQuality.High;
    }

    public static UnitOfMeasure ParseUnit(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return UnitOfMeasure.CubicMeter;
        }

        var value = text.ToLowerInvariant();
        return value.Contains("kg") || value.Contains("kilo") || value.Contains("weight")
            ? UnitOfMeasure.Kg
            : UnitOfMeasure.CubicMeter;
    }

    public static Currency ParseCurrency(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Currency.NPR;
        }

        var value = text.ToLowerInvariant();
        return value.Contains("inr") || value.Contains("indian")
            ? Currency.INR
            : Currency.NPR;
    }

    private static (decimal Quantity, UnitOfMeasure Unit) ExtractQuantityAndUnit(string text)
    {
        var unit = ParseUnit(text);

        var match = QuantityRegex.Match(text);
        if (match.Success && decimal.TryParse(match.Groups["qty"].Value, NumberStyles.Number, CultureInfo.InvariantCulture, out var qty))
        {
            return (qty, unit);
        }

        // Fall back to the first number in the text.
        var first = NumberRegex.Match(text);
        if (first.Success && decimal.TryParse(first.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out var fallback))
        {
            return (fallback, unit);
        }

        return (0m, unit);
    }

    private static decimal ExtractUnitPrice(string text)
    {
        var match = PriceRegex.Match(text);
        if (match.Success && decimal.TryParse(match.Groups["price"].Value, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
        {
            return price;
        }

        return 0m;
    }
}
