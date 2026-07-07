using VeneerApp.Mobile.ViewModels;
using VeneerApp.Mobile.Views;

namespace VeneerApp.Mobile;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute(BuyOrderEditViewModel.Route, typeof(BuyOrderEditPage));
		Routing.RegisterRoute(SellOrderEditViewModel.Route, typeof(SellOrderEditPage));
	}
}
