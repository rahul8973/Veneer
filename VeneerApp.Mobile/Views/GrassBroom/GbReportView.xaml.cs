namespace VeneerApp.Mobile.Views.GrassBroom;

/// <summary>
/// Reusable report surface (Reports module): the period filter, column headers, and the report
/// rows. Bound to a <see cref="ViewModels.GrassBroom.GbReportBaseViewModel"/> supplied by the host
/// page, so all four financial reports share one layout.
/// </summary>
public partial class GbReportView : ContentView
{
    public GbReportView()
    {
        InitializeComponent();
    }
}
