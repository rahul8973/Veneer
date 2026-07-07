using VeneerApp.Mobile.ViewModels;

namespace VeneerApp.Mobile.Views;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _viewModel;

    public HomePage(HomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.LoggedOut += OnLoggedOut;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.RefreshSyncStatusAsync();
    }

    private void OnLoggedOut(object? sender, EventArgs e)
    {
        // Return to the login page after signing out.
        var services = Application.Current?.Handler?.MauiContext?.Services;
        var loginPage = services?.GetService<LoginPage>();

        if (loginPage is not null && Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = loginPage;
        }
    }
}
