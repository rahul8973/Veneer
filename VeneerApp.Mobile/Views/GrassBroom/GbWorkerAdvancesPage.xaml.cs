using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbWorkerAdvancesPage : ContentPage
{
    public GbWorkerAdvancesPage(GbWorkerAdvancesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
