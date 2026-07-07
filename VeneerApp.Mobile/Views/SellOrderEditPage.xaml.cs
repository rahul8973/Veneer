using VeneerApp.Mobile.ViewModels;

namespace VeneerApp.Mobile.Views;

public partial class SellOrderEditPage : ContentPage
{
    public SellOrderEditPage(SellOrderEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
