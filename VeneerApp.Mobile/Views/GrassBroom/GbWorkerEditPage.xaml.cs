using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbWorkerEditPage : ContentPage
{
    public GbWorkerEditPage(GbWorkerEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
