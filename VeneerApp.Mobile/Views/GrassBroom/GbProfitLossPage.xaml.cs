using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbProfitLossPage : ContentPage
{
    private readonly GbProfitLossViewModel _viewModel;

    public GbProfitLossPage(GbProfitLossViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.GenerateAsync();
    }
}
