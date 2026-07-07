using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbPurchaseRegisterPage : ContentPage
{
    private readonly GbPurchaseRegisterViewModel _viewModel;

    public GbPurchaseRegisterPage(GbPurchaseRegisterViewModel viewModel)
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
