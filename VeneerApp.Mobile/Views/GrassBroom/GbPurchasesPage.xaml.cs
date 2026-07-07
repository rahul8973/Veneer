using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbPurchasesPage : ContentPage
{
    private readonly GbPurchasesViewModel _viewModel;

    public GbPurchasesPage(GbPurchasesViewModel viewModel)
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
