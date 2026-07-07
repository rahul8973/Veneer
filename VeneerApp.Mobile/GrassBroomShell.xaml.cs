using VeneerApp.Mobile.ViewModels.GrassBroom;
using VeneerApp.Mobile.Views.GrassBroom;

namespace VeneerApp.Mobile;

/// <summary>
/// Navigation shell for the Grass Broom business vertical. Hosts the dashboard and the
/// module pages. Route registration is finalized alongside the dashboard and module pages.
/// </summary>
public partial class GrassBroomShell : Shell
{
    public GrassBroomShell()
    {
        InitializeComponent();

        // Detail/edit routes navigated to from the module list pages.
        Routing.RegisterRoute(GbSupplierEditViewModel.Route, typeof(GbSupplierEditPage));
        Routing.RegisterRoute(GbPurchaseEditViewModel.Route, typeof(GbPurchaseEditPage));
        Routing.RegisterRoute(GbBuyerEditViewModel.Route, typeof(GbBuyerEditPage));
        Routing.RegisterRoute(GbSaleEditViewModel.Route, typeof(GbSaleEditPage));

        // Daily Labour (Module 3) detail routes: worker edit, attendance register, advance ledger.
        Routing.RegisterRoute(GbWorkerEditViewModel.Route, typeof(GbWorkerEditPage));
        Routing.RegisterRoute(GbAttendanceViewModel.Route, typeof(GbAttendancePage));
        Routing.RegisterRoute(GbWorkerAdvancesViewModel.Route, typeof(GbWorkerAdvancesPage));

        // Packing Labour (Module 4) detail routes: worker edit, packing register, advance ledger.
        Routing.RegisterRoute(GbPackingWorkerEditViewModel.Route, typeof(GbPackingWorkerEditPage));
        Routing.RegisterRoute(GbPackingEntryViewModel.Route, typeof(GbPackingEntryPage));
        Routing.RegisterRoute(GbPackingAdvancesViewModel.Route, typeof(GbPackingAdvancesPage));

        // Expenses (Module 8) detail route: expense add/edit form.
        Routing.RegisterRoute(GbExpenseEditViewModel.Route, typeof(GbExpenseEditPage));

        // Payments (Module 9) detail route: cash/bank-book payment add/edit form.
        Routing.RegisterRoute(GbPaymentEditViewModel.Route, typeof(GbPaymentEditPage));

        // Reports (Module 10) detail routes: the four financial report pages opened from the hub.
        Routing.RegisterRoute(GbProfitLossViewModel.Route, typeof(GbProfitLossPage));
        Routing.RegisterRoute(GbPurchaseRegisterViewModel.Route, typeof(GbPurchaseRegisterPage));
        Routing.RegisterRoute(GbSalesRegisterViewModel.Route, typeof(GbSalesRegisterPage));
        Routing.RegisterRoute(GbExpenseReportViewModel.Route, typeof(GbExpenseReportPage));
    }
}
