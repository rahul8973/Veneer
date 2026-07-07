namespace VeneerApp.Shared.Enums;

/// <summary>
/// Category of an operational expense in the grass broom business (Module 8). These are manual
/// cash/bank outflows that are not already captured by Purchases (grass), Daily Labour, or Packing
/// Labour — worker wages, advances, and supplier purchase payments live in their own modules and
/// are deliberately excluded here to keep expense reporting clean and avoid double-counting.
/// Persisted as the integer value of the enum.
/// </summary>
public enum ExpenseCategory
{
    /// <summary>Vehicle hire, freight, and transport charges.</summary>
    Transport,

    /// <summary>Loading labour and charges.</summary>
    Loading,

    /// <summary>Unloading labour and charges.</summary>
    Unloading,

    /// <summary>Food, tea, and refreshments for the crew.</summary>
    Food,

    /// <summary>Electricity bills for the premises.</summary>
    Electricity,

    /// <summary>Rent for premises, godown, or equipment.</summary>
    Rent,

    /// <summary>Fuel for vehicles or machinery.</summary>
    Fuel,

    /// <summary>Repairs and maintenance of tools, machinery, or premises.</summary>
    Maintenance,

    /// <summary>Any other expense that does not fit a specific category.</summary>
    Miscellaneous
}
