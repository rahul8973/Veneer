using Microsoft.Extensions.DependencyInjection;
using VeneerApp.Mobile.Services;
using VeneerApp.Mobile.ViewModels;

namespace VeneerApp.Mobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly LoginViewModel _viewModel;
    private readonly BusinessContext _businessContext;

    public LoginPage(LoginViewModel viewModel, BusinessContext businessContext)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _businessContext = businessContext;
        _viewModel.SignedIn += OnSignedIn;
    }

    private void OnSignedIn(object? sender, UserSession session)
    {
        // Swap the root from the login page to the authenticated shell for the selected
        // business vertical. Veneer keeps its existing shell; Grass Broom uses its own.
        var services = Application.Current?.Handler?.MauiContext?.Services;

        Page shell = _businessContext.Selected == BusinessType.GrassBroom
            ? services?.GetService<GrassBroomShell>() ?? new GrassBroomShell()
            : services?.GetService<AppShell>() ?? new AppShell();

        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = shell;
        }
    }
}
