using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbSalesRegisterPage : ContentPage
{
    private readonly GbSalesRegisterViewModel _viewModel;

    public GbSalesRegisterPage(GbSalesRegisterViewModel viewModel)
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
