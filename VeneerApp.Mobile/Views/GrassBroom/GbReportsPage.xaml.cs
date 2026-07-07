using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbReportsPage : ContentPage
{
    public GbReportsPage(GbReportsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
