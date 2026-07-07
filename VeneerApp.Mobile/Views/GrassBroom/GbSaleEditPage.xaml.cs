using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbSaleEditPage : ContentPage
{
    public GbSaleEditPage(GbSaleEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
