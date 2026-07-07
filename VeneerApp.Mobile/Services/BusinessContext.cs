namespace VeneerApp.Mobile.Services;

/// <summary>
/// Holds the <see cref="BusinessType"/> the user selected on the landing page for the
/// lifetime of the app session. Registered as a singleton so the login flow and shells can
/// branch on the active business without threading the value through navigation parameters.
/// </summary>
public sealed class BusinessContext
{
    /// <summary>The currently selected business vertical. Defaults to <see cref="BusinessType.Veneer"/>.</summary>
    public BusinessType Selected { get; private set; } = BusinessType.Veneer;

    /// <summary>Raised whenever <see cref="Selected"/> changes.</summary>
    public event EventHandler? Changed;

    /// <summary>Records the business the user picked on the landing page.</summary>
    public void Select(BusinessType businessType)
    {
        if (Selected == businessType)
        {
            return;
        }

        Selected = businessType;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
