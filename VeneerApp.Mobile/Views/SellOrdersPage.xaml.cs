using VeneerApp.Mobile.ViewModels;

namespace VeneerApp.Mobile.Views;

public partial class SellOrdersPage : ContentPage
{
    private readonly SellOrdersViewModel _viewModel;

    public SellOrdersPage(SellOrdersViewModel viewModel)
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
