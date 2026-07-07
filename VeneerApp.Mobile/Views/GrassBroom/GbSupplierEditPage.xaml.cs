using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbSupplierEditPage : ContentPage
{
    public GbSupplierEditPage(GbSupplierEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
