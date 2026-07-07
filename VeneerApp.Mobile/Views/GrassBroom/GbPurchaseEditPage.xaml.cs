using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbPurchaseEditPage : ContentPage
{
    public GbPurchaseEditPage(GbPurchaseEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
