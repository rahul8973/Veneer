using VeneerApp.Mobile.ViewModels.GrassBroom;

namespace VeneerApp.Mobile.Views.GrassBroom;

public partial class GbExpenseEditPage : ContentPage
{
    public GbExpenseEditPage(GbExpenseEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
