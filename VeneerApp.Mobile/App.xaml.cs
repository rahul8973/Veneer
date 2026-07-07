using Microsoft.Extensions.DependencyInjection;
using VeneerApp.Mobile.Views;

namespace VeneerApp.Mobile;

public partial class App : Application
{
	private readonly IServiceProvider _services;

	public App(IServiceProvider services)
	{
		InitializeComponent();
		_services = services;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		// Start at the business-type landing page; it swaps the window to the shared
		// LoginPage, which in turn swaps to the correct shell (Veneer or Grass Broom).
		var landingPage = _services.GetRequiredService<BusinessTypePage>();
		return new Window(landingPage);
	}
}