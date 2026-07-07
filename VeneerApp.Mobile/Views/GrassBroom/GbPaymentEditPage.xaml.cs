using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbPaymentEditPage : ContentPage
{
    public GbPaymentEditPage(GbPaymentEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
