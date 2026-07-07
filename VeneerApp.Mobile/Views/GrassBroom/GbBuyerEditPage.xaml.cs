using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbBuyerEditPage : ContentPage
{
    public GbBuyerEditPage(GbBuyerEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
