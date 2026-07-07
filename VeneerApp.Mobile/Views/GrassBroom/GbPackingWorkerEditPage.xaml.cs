using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbPackingWorkerEditPage : ContentPage
{
    public GbPackingWorkerEditPage(GbPackingWorkerEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
