using Linde.LIMA_NG.MAUI.ViewModels.TripDelivery;

namespace Linde.LIMA_NG.MAUI.Views.TripDelivery;

public partial class TripSchedulePage : BaseContentPage<TripSchedulePageViewModel>
{
    public TripSchedulePage(TripSchedulePageViewModel viewModel) : base(viewModel)
    {
        InitializeComponent();
    }
}