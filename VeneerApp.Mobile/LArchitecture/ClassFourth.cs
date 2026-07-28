using Linde.LIMA_NG.MAUI.ViewModels;

namespace Linde.LIMA_NG.MAUI.Views;

public class BaseContentPage<TViewModel> : ContentPage where TViewModel : BaseViewModel
{
    protected TViewModel ViewModel { get; }
    public BaseContentPage(TViewModel viewModel)
    {
        ViewModel = viewModel;
        BindingContext = viewModel;
        HideSoftInputOnTapped = true;
        BackgroundColor = Colors.White;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        ViewModel.OnAppearingAsync();
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        ViewModel.OnDisappearingAsync();
    }

    protected override bool OnBackButtonPressed()
    {
        ViewModel.OnBackButtonPressed();
        return true;
    }
}