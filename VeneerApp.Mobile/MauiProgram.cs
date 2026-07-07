using Microsoft.Extensions.Logging;
using VeneerApp.Mobile.Data;
using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Mobile.Services;
using VeneerApp.Mobile.ViewModels;
using VeneerApp.Mobile.ViewModels.GrassBroom;
using VeneerApp.Mobile.Views;
using VeneerApp.Mobile.Views.GrassBroom;

namespace VeneerApp.Mobile;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Offline-first data layer: local SQLite is the source of truth for the UI, and a
		// sync service reconciles pending changes with the API when connectivity is available.
		builder.Services.AddSingleton(Connectivity.Current);
		builder.Services.AddSingleton<AppDatabase>();
		builder.Services.AddSingleton<LocalBuyOrderStore>();
		builder.Services.AddSingleton<LocalSellOrderStore>();

		// Grass broom business: offline-only SQLite stores (no sync).
		builder.Services.AddSingleton<GbSupplierStore>();
		builder.Services.AddSingleton<GbPurchaseStore>();
		builder.Services.AddSingleton<GbBuyerStore>();
		builder.Services.AddSingleton<GbSaleStore>();
		builder.Services.AddSingleton<GbWorkerStore>();
		builder.Services.AddSingleton<GbWorkEntryStore>();
		builder.Services.AddSingleton<GbWorkerAdvanceStore>();
		builder.Services.AddSingleton<GbPackingWorkerStore>();
		builder.Services.AddSingleton<GbPackingEntryStore>();
		builder.Services.AddSingleton<GbPackingAdvanceStore>();
		builder.Services.AddSingleton<GbInventoryStore>();
		builder.Services.AddSingleton<GbExpenseStore>();
		builder.Services.AddSingleton<GbPaymentStore>();

		// Remote HTTP transport (registered as concrete types; the sync service and offline
		// facades depend on these to reach the API).
		builder.Services.AddSingleton(_ =>
			new BuyOrderApiClient(ApiConfig.CreateClient()));
		builder.Services.AddSingleton(_ =>
			new SellOrderApiClient(ApiConfig.CreateClient()));

		builder.Services.AddSingleton<ISyncService, SyncService>();

		// The view models consume these interfaces; the offline facades serve them from the
		// local cache and push to the server through the sync service.
		builder.Services.AddSingleton<IBuyOrderApiClient, OfflineBuyOrderApiClient>();
		builder.Services.AddSingleton<ISellOrderApiClient, OfflineSellOrderApiClient>();

		builder.Services.AddSingleton<ISpeechService, SpeechService>();

		// Business-type selection: the landing page lets the user pick Veneer or Grass Broom
		// before sign-in; BusinessContext carries that choice for the session.
		builder.Services.AddSingleton<BusinessContext>();
		builder.Services.AddTransient<BusinessTypePage>();

		// Authentication: real MSAL when Azure AD B2B/B2C details are supplied in AuthConfig,
		// otherwise a mock sign-in so the app runs without an Azure subscription.
		builder.Services.AddSingleton<SessionState>();
		if (AuthConfig.Admin.IsConfigured || AuthConfig.Customer.IsConfigured)
		{
			builder.Services.AddSingleton<IAuthService, MsalAuthService>();
		}
		else
		{
			builder.Services.AddSingleton<IAuthService, MockAuthService>();
		}

		// Authentication shell
		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<LoginPage>();

		// Main app pages
		builder.Services.AddSingleton<AppShell>();
		builder.Services.AddSingleton<GrassBroomShell>();

		// Grass broom module pages and view models (offline-only).
		builder.Services.AddTransient<GbDashboardViewModel>();
		builder.Services.AddTransient<GbDashboardPage>();

		builder.Services.AddTransient<GbSuppliersViewModel>();
		builder.Services.AddTransient<GbSuppliersPage>();
		builder.Services.AddTransient<GbSupplierEditViewModel>();
		builder.Services.AddTransient<GbSupplierEditPage>();

		builder.Services.AddTransient<GbPurchasesViewModel>();
		builder.Services.AddTransient<GbPurchasesPage>();
		builder.Services.AddTransient<GbPurchaseEditViewModel>();
		builder.Services.AddTransient<GbPurchaseEditPage>();

		builder.Services.AddTransient<GbBuyersViewModel>();
		builder.Services.AddTransient<GbBuyersPage>();
		builder.Services.AddTransient<GbBuyerEditViewModel>();
		builder.Services.AddTransient<GbBuyerEditPage>();

		builder.Services.AddTransient<GbSalesViewModel>();
		builder.Services.AddTransient<GbSalesPage>();
		builder.Services.AddTransient<GbSaleEditViewModel>();
		builder.Services.AddTransient<GbSaleEditPage>();

		// Daily Labour (Module 3): worker master, attendance register, and advance ledger.
		builder.Services.AddTransient<GbWorkersViewModel>();
		builder.Services.AddTransient<GbWorkersPage>();
		builder.Services.AddTransient<GbWorkerEditViewModel>();
		builder.Services.AddTransient<GbWorkerEditPage>();
		builder.Services.AddTransient<GbAttendanceViewModel>();
		builder.Services.AddTransient<GbAttendancePage>();
		builder.Services.AddTransient<GbWorkerAdvancesViewModel>();
		builder.Services.AddTransient<GbWorkerAdvancesPage>();

		// Packing Labour (Module 4): piece-rate worker master, daily packing register, and
		// a separate advance ledger.
		builder.Services.AddTransient<GbPackingWorkersViewModel>();
		builder.Services.AddTransient<GbPackingWorkersPage>();
		builder.Services.AddTransient<GbPackingWorkerEditViewModel>();
		builder.Services.AddTransient<GbPackingWorkerEditPage>();
		builder.Services.AddTransient<GbPackingEntryViewModel>();
		builder.Services.AddTransient<GbPackingEntryPage>();
		builder.Services.AddTransient<GbPackingAdvancesViewModel>();
		builder.Services.AddTransient<GbPackingAdvancesPage>();

		// Inventory (Module 5): manual packed-bundle stock ledger.
		builder.Services.AddTransient<GbInventoryViewModel>();
		builder.Services.AddTransient<GbInventoryPage>();

		// Expenses (Module 8): manual operational expense ledger with list + edit pages.
		builder.Services.AddTransient<GbExpensesViewModel>();
		builder.Services.AddTransient<GbExpensesPage>();
		builder.Services.AddTransient<GbExpenseEditViewModel>();
		builder.Services.AddTransient<GbExpenseEditPage>();

		// Payments (Module 9): standalone cash/bank book with list + edit pages.
		builder.Services.AddTransient<GbPaymentsViewModel>();
		builder.Services.AddTransient<GbPaymentsPage>();
		builder.Services.AddTransient<GbPaymentEditViewModel>();
		builder.Services.AddTransient<GbPaymentEditPage>();

		// Reports (Module 10): read-only financial reports hub plus the four report pages.
		builder.Services.AddTransient<GbReportsViewModel>();
		builder.Services.AddTransient<GbReportsPage>();
		builder.Services.AddTransient<GbProfitLossViewModel>();
		builder.Services.AddTransient<GbProfitLossPage>();
		builder.Services.AddTransient<GbPurchaseRegisterViewModel>();
		builder.Services.AddTransient<GbPurchaseRegisterPage>();
		builder.Services.AddTransient<GbSalesRegisterViewModel>();
		builder.Services.AddTransient<GbSalesRegisterPage>();
		builder.Services.AddTransient<GbExpenseReportViewModel>();
		builder.Services.AddTransient<GbExpenseReportPage>();

		builder.Services.AddTransient<HomeViewModel>();
		builder.Services.AddTransient<HomePage>();

		builder.Services.AddTransient<DashboardViewModel>();
		builder.Services.AddTransient<DashboardPage>();

		builder.Services.AddSingleton<BuyOrdersViewModel>();
		builder.Services.AddSingleton<BuyOrdersPage>();

		builder.Services.AddTransient<BuyOrderEditViewModel>();
		builder.Services.AddTransient<BuyOrderEditPage>();

		builder.Services.AddSingleton<SellOrdersViewModel>();
		builder.Services.AddSingleton<SellOrdersPage>();

		builder.Services.AddTransient<SellOrderEditViewModel>();
		builder.Services.AddTransient<SellOrderEditPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		var app = builder.Build();

		// Begin listening for connectivity changes so pending offline changes sync automatically.
		app.Services.GetRequiredService<ISyncService>().Start();

		return app;
	}
}
