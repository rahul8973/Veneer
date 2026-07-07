using VeneerApp.Mobile.ViewModels;

namespace VeneerApp.Mobile.Views;

public partial class BuyOrderEditPage : ContentPage
{
    public BuyOrderEditPage(BuyOrderEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
