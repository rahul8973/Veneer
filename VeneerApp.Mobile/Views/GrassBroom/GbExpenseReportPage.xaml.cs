using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbExpenseReportPage : ContentPage
{
    private readonly GbExpenseReportViewModel _viewModel;

    public GbExpenseReportPage(GbExpenseReportViewModel viewModel)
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
