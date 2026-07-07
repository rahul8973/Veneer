using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbPaymentsPage : ContentPage
{
    private readonly GbPaymentsViewModel _viewModel;

    public GbPaymentsPage(GbPaymentsViewModel viewModel)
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
