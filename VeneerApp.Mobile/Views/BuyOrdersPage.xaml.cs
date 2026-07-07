using VeneerApp.Mobile.ViewModels;

namespace VeneerApp.Mobile.Views;

public partial class BuyOrdersPage : ContentPage
{
    private readonly BuyOrdersViewModel _viewModel;

    public BuyOrdersPage(BuyOrdersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}
