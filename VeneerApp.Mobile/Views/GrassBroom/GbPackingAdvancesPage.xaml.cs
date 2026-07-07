using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbPackingAdvancesPage : ContentPage
{
    public GbPackingAdvancesPage(GbPackingAdvancesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
