using Microsoft.Extensions.DependencyInjection;
using VeneerApp.Mobile.Services;

namespace VeneerApp.Mobile.Views;

/// <summary>
/// Landing page shown before sign-in. Lets the user choose which business vertical to work
/// in, records the choice in <see cref="BusinessContext"/>, then swaps the window to the
/// shared <see cref="LoginPage"/>. Both verticals reuse the same Azure authentication.
/// </summary>
public partial class BusinessTypePage : ContentPage
{
    private readonly BusinessContext _businessContext;

    public BusinessTypePage(BusinessContext businessContext)
    {
        InitializeComponent();
        _businessContext = businessContext;
    }

    private void OnVeneerSelected(object? sender, EventArgs e) => Continue(BusinessType.Veneer);

    private void OnGrassBroomSelected(object? sender, EventArgs e) => Continue(BusinessType.GrassBroom);

    private void Continue(BusinessType businessType)
    {
        _businessContext.Select(businessType);

        // Swap the root from this landing page to the shared login page. The login page
        // will in turn swap to the correct shell (Veneer or Grass Broom) on success.
        var services = Application.Current?.Handler?.MauiContext?.Services;
        var loginPage = services?.GetRequiredService<LoginPage>();

        if (loginPage is not null && Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = loginPage;
        }
    }
}
