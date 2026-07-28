using CommunityToolkit.Maui;
using Linde.LiMA_NG;
using Linde.LiMA_NG.Common;
using Linde.LiMA_NG.HardwareAbstraction;
using Linde.LIMA_NG.MAUI.CustomControls;
using Linde.LIMA_NG.MAUI.CustomControls.CustomDateTimeControl;
using Linde.LIMA_NG.MAUI.Handlers;
using Linde.LIMA_NG.MAUI.Interfaces;
#if ANDROID
using Android.Text.Method;
using Linde.LIMA_NG.MAUI.Platforms.Android.Handlers;
using Xamarin.Android.Net;
#endif
using Linde.LIMA_NG.MAUI.Services;
using Linde.LIMA_NG.MAUI.ViewModels;
using Linde.LIMA_NG.MAUI.ViewModels.Commom;
using Linde.LIMA_NG.MAUI.ViewModels.CustomerBlindAudit;
using Linde.LIMA_NG.MAUI.ViewModels.Initialisation;
using Linde.LIMA_NG.MAUI.ViewModels.MaterialMovement;
using Linde.LIMA_NG.MAUI.ViewModels.PlantInventory;
using Linde.LIMA_NG.MAUI.ViewModels.StreetFilling;
using Linde.LIMA_NG.MAUI.ViewModels.TripDelivery;
using Linde.LIMA_NG.MAUI.ViewModels.UGC;
using Linde.LIMA_NG.MAUI.Views;
using Linde.LIMA_NG.MAUI.Views.Common;
using Linde.LIMA_NG.MAUI.Views.CountrySelection;
using Linde.LIMA_NG.MAUI.Views.CustomerBlindAudit;
using Linde.LIMA_NG.MAUI.Views.Initialisation;
using Linde.LIMA_NG.MAUI.Views.Login;
using Linde.LIMA_NG.MAUI.Views.MaterialMovement;
using Linde.LIMA_NG.MAUI.Views.PlantInventory;
using Linde.LIMA_NG.MAUI.Views.ReusableViews;
using Linde.LIMA_NG.MAUI.Views.StreetFilling;
using Linde.LIMA_NG.MAUI.Views.TripDelivery;
using Linde.LIMA_NG.MAUI.Views.UGC;
using Mopups.Hosting;
using Mopups.Interfaces;
using Mopups.Services;
using Linde.LIMA_NG.MAUI.Views.SingleDelivery;
using Linde.LIMA_NG.MAUI.ViewModels.SingleDelivery;
using Linde.LIMA_NG.MAUI.Views.ViewTransactions;
using Linde.LIMA_NG.MAUI.ViewModels.ViewTransactions;
using Linde.LIMA_NG.MAUI.Views.DirectDelivery;
using Linde.LIMA_NG.MAUI.ViewModels.DirectDelivery;
using Linde.LIMA_NG.MAUI.ViewModels.Signature_Pad;
using Linde.LIMA_NG.MAUI.Views.Signature_Pad;
using Linde.LIMA_NG.MAUI.ViewModels.GoodsReceipt;
using Linde.LIMA_NG.MAUI.Views.GoodsReceipt;
using Linde.LIMA_NG.MAUI.ViewModels.Login;
using Linde.LIMA_NG.MAUI.ViewModels.CryoBatch;
using Linde.LIMA_NG.MAUI.Views.CryoBatch;
using Microsoft.Maui.Controls.Hosting;
using Linde.LIMA_NG.MAUI.Views.ShipmentControl;
using Linde.LIMA_NG.MAUI.ViewModels.ShipmentControl;
using Microsoft.Maui.Platform;
using System.Globalization;
using System.Text.RegularExpressions;
using Linde.LIMA_NG.MAUI.Core;
using Linde.LIMA_NG.MAUI.ViewModels.CountrySelection;
using Linde.LiMA_NG.Service.Interfaces.BusinessInterfaces;
using Linde.LiMA_NG.Service.Services.BusinessServices;
using Linde.LiMA_NG.Service.Interfaces.GlobalInterfaces;
using Linde.LiMA_NG.Service.Services.GlobalServices;
using Linde.LIMA_NG.MAUI.Views.PopupPages;
using Linde.LIMA_NG.MAUI.ViewModels.Popups;


namespace Linde.LIMA_NG.MAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .RegisterPopups()
                .RegisterBusinessServices()
                .RegisterServices()
                .RegisterViewModels()
                .RegisterViews()
                .UseMauiMaps()
                .ConfigureMopups()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("Arimo-Bold.ttf", "ArimoBold");
                    fonts.AddFont("Arimo-Medium.ttf", "ArimoMedium");
                    fonts.AddFont("Arimo-Regular.ttf", "ArimoRegular");
                })
                .ConfigureMauiHandlers(handlers =>
                {
                    handlers.AddHandler<CustomWebView, CustomWebViewHandler>();
#if ANDROID
                    Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping(nameof(BorderlessEntry), (handler, view) =>
                    {
                        if (!(view is CustomLoginEntry cust_entry))
                        {
                            handler.PlatformView.Background = null;
                            handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                        }
                    });
                    handlers.AddHandler<CustomLoginEntry, CustomEntryHandler>();
                    handlers.AddHandler<CustomDateTimePicker, DatePickerWheelHandler>();
                    handlers.AddHandler<CustomTimePicker, TimePickerWheelHandler>();
#endif
                });
            builder.Services.AddSingleton<HttpClient>(sp =>
            {
#if ANDROID
                var handler = new AndroidMessageHandler();
#else
                var handler = new HttpClientHandler();
#endif

                return new HttpClient(handler)
                {
                    Timeout = TimeSpan.FromMinutes(3)
                };
            });

            Handlers.HandlerMapper.HandlerMapperContainer();
            return builder.Build();
        }

        public static MauiAppBuilder RegisterPopups(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddTransientPopup<AboutPopupPage, AboutPopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<BarcodeManualPage, BarcodeManualPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<AddNonIccPopupPage, AddNonIccPopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<AddMaterialBatchPopupPage, AddMaterialBatchPopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<AddVehicleManualPopupPage, AddVehicleManualPopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<CommonBarcodePage, CommonBarcodePageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<CustomerDetailsPopupPage, CustomerDetailsPopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<AddBarcodePopupPage, AddBarcodePopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<MMEnterICCManuallyPopupPage, MMEnterICCManuallyPopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<ShipmentControlMaterialPopup, ShipmentControlMaterialPopupViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<ChangePONumberPopupPage, ChangePONumberPopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<DifotReasonCodePopupPage, DifotReasonCodePopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<DriverSignaturePopupPage, DriverSignaturePopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<PopupOk, PopupOkViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<PopupYesNo, PopupYesNoViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<ReasonCodePopupPage, ReasonCodePopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<SelectMaterialPopupPage, SelectMaterialPopupPageViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<ShipmentControlAddICCPopup, ShipmentControlAddICCPopupViewModel>();
            mauiAppBuilder.Services.AddTransientPopup<ShipmentControlAddNICCPopupPage, ShipmentControlAddNICCPopupPageViewModel>();
            return mauiAppBuilder;
        }
        public static MauiAppBuilder RegisterBusinessServices(this MauiAppBuilder mauiAppBuilder)
        {
            // Register business services here
            mauiAppBuilder.Services.AddScoped<ITripDeliveryService, TripDeliveryService>();
            return mauiAppBuilder;
        }
        public static MauiAppBuilder RegisterServices(this MauiAppBuilder mauiAppBuilder)
        {
            //mauiAppBuilder.Services.AddTransient<ILoggingService, LoggingService>();
#if ANDROID
            mauiAppBuilder.Services.AddTransient<IAssets, Platforms.Android.Assets>();
            mauiAppBuilder.Services.AddTransient<LiMA_NG.Common.LNGFileManager, Platforms.Android.FileProcessing.LNGFileManagerDroid>();
            mauiAppBuilder.Services.AddTransient<LNGUIManager, Platforms.Android.Navigation.LNGUIManagerDroid>();
            mauiAppBuilder.Services.AddTransient<LNGResourceManager, Platforms.Android.ResourcesHandling.LNGResourceManagerDroid>();
            mauiAppBuilder.Services.AddTransient<LNGPlatformSpecific, Platforms.Android.PlatformSpecific>();
            mauiAppBuilder.Services.AddTransient<HardwareAbstractionManager, Platforms.Android.HardwareSpecific>();
            DependencyService.Register<ISpeechRecognizer, Platforms.Android.SpeechRecognizerImplementation>();
            DependencyService.Register<ICameraService, Platforms.Android.CameraService>();

#endif
            mauiAppBuilder.Services.AddSingleton<IPopupNavigation>(MopupService.Instance);
            mauiAppBuilder.Services.AddSingleton<ILimaNavigationService, LimaNavigationService>();
            mauiAppBuilder.Services.AddSingleton<IGlobalVariableService, GlobalVariableService>();
            mauiAppBuilder.Services.AddTransient<PlatformServices>();
            return mauiAppBuilder;
        }

        public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddTransient<SampleViewModel>();
            mauiAppBuilder.Services.AddTransient<InitialisationPageViewModel>();
            mauiAppBuilder.Services.AddTransient<CountrySelectionPageViewModel>();
            mauiAppBuilder.Services.AddTransient<HomePageViewModel>();
            mauiAppBuilder.Services.AddTransient<BasicLoginPageViewModel>();
            mauiAppBuilder.Services.AddTransient<LoginOptionPageViewModel>();
            mauiAppBuilder.Services.AddTransient<DirectDeliveryMainPageViewModel>();
            mauiAppBuilder.Services.AddTransient<DirectDeliveryQuantityPageViewModel>();
            mauiAppBuilder.Services.AddTransient<DirectDeliveryPageViewModel>();
            mauiAppBuilder.Services.AddTransient<PrintPreviewPageViewModel>();
            mauiAppBuilder.Services.AddTransient<ViewDeliveryDetailsPageViewModel>();
            mauiAppBuilder.Services.AddTransient<RSPDifotPageViewModel>();
            mauiAppBuilder.Services.AddTransient<RspVehicleEnterPageViewModel>();
            //Trip Delivery Pages Registration
            mauiAppBuilder.Services.AddTransient<DownloadTripByDatePageViewModel>();
            mauiAppBuilder.Services.AddTransient<TripDeliveryStartPageViewModel>();
            mauiAppBuilder.Services.AddTransient<SelectVehiclePageViewModel>();
            mauiAppBuilder.Services.AddTransient<TripSelectionPageViewModel>();
            mauiAppBuilder.Services.AddTransient<TripMemoViewPageViewModel>();
            mauiAppBuilder.Services.AddTransient<TripMemoReplyPageViewModel>();
            mauiAppBuilder.Services.AddTransient<TripMemoCreatePageViewModel>();
            mauiAppBuilder.Services.AddTransient<TripPreviewPageViewModel>();
            mauiAppBuilder.Services.AddTransient<OdometerEntryPageViewModel>();
            mauiAppBuilder.Services.AddTransient<ShiftDateTimePageViewModel>();
            mauiAppBuilder.Services.AddTransient<TripSchedulePageViewModel>();
            mauiAppBuilder.Services.AddTransient<DecisionTreeFormPageViewModel>();
            mauiAppBuilder.Services.AddTransient<HomeCareDetailsPageViewModel>();
            mauiAppBuilder.Services.AddTransient<CustomerHoldingPageViewModel>();
            mauiAppBuilder.Services.AddTransient<DeliveryDetailsPageViewModel>();
            mauiAppBuilder.Services.AddTransient<TripProcessingPageViewModel>();
            mauiAppBuilder.Services.AddTransient<AmendLoadTablePageViewModel>();
            mauiAppBuilder.Services.AddTransient<CommentPopupPageViewModel>();
            mauiAppBuilder.Services.AddTransient<QuestionnairesFormPageViewModel>();
            mauiAppBuilder.Services.AddTransient<DifotSummaryPageViewModel>();
            mauiAppBuilder.Services.AddTransient<UkLifeLinePageViewModel>();
            mauiAppBuilder.Services.AddTransient<PrinterConfigurationPageViewModel>();
            mauiAppBuilder.Services.AddTransient<SelectPrintLayoutPageViewModel>();
            mauiAppBuilder.Services.AddTransient<InitiateCustomerBlindAuditPageViewModel>();
            mauiAppBuilder.Services.AddTransient<AddDeliveryToTripPageViewModel>();
            mauiAppBuilder.Services.AddTransient<TripDebrifingPageViewModel>();
            mauiAppBuilder.Services.AddTransient<CreateManualDeliveryPageViewModel>();
            mauiAppBuilder.Services.AddTransient<ConfigurableFormsPageViewModel>();
            //Single Delivery Pages Registration
            mauiAppBuilder.Services.AddTransient<SingleDeliveryDownloadPageViewModel>();
            //ViewTransactions Page Registration
            mauiAppBuilder.Services.AddTransient<ViewTransactionsPageViewModel>();

            mauiAppBuilder.Services.AddTransient<EnterCustomerNumberPageViewModel>();
            mauiAppBuilder.Services.AddTransient<CustomerBlindAuditProcessingPageViewModel>();
            mauiAppBuilder.Services.AddTransient<FinalizeAuditPageViewModel>();
            mauiAppBuilder.Services.AddTransient<ProcessingNippAuditPageViewModel>();
            mauiAppBuilder.Services.AddTransient<SearchLocationActivityPageViewModel>();
            mauiAppBuilder.Services.AddTransient<PlantInventoryMainStatePageViewModel>();
            mauiAppBuilder.Services.AddTransient<MaterialMovementDtlsPageViewModel>();
            mauiAppBuilder.Services.AddTransient<MaterialMovementTypePageViewModel>();
            mauiAppBuilder.Services.AddTransient<ListingSummaryPageViewModel>();
            mauiAppBuilder.Services.AddTransient<DriverFeedBackPageViewModel>();
            mauiAppBuilder.Services.AddTransient<UGCPageViewModel>();
            mauiAppBuilder.Services.AddTransient<UGCPageViewModel>();
            mauiAppBuilder.Services.AddTransient<DeliveryNumberActivityPageViewModel>();
            mauiAppBuilder.Services.AddTransient<ProcessingActivityPageViewModel>();
            mauiAppBuilder.Services.AddTransient<EnterDeliveryNumberPageViewModel>();
            mauiAppBuilder.Services.AddTransient<CaptureSignatureActivityPageViewModel>();
            mauiAppBuilder.Services.AddTransient<GoodsReceiptActivityPageViewModel>();
            mauiAppBuilder.Services.AddTransient<ChangePasswordActivityPageViewModel>();
            mauiAppBuilder.Services.AddTransient<CryoBatchActivityPageViewModel>();

            mauiAppBuilder.Services.AddTransient<EnterShipmentNumberViewModel>();
            mauiAppBuilder.Services.AddTransient<ShipmentControlProcessingViewModel>();
            return mauiAppBuilder;
        }

        public static MauiAppBuilder RegisterViews(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddTransient<SamplePage>();
            mauiAppBuilder.Services.AddTransient<InitialisationPage>();
            mauiAppBuilder.Services.AddTransient<CountrySelectionPage>();
            mauiAppBuilder.Services.AddTransient<HomePage>();
            mauiAppBuilder.Services.AddTransient<BasicLoginPage>();
            mauiAppBuilder.Services.AddTransient<LoginOptionPage>();
            mauiAppBuilder.Services.AddTransient<DirectDeliveryMainPage>();
            mauiAppBuilder.Services.AddTransient<DirectDeliveryQuantityPage>();
            mauiAppBuilder.Services.AddTransient<DirectDeliveryPage>();
            mauiAppBuilder.Services.AddTransient<PrintPreviewPage>();
            mauiAppBuilder.Services.AddTransient<ViewDeliveryDetailsPage>();
            mauiAppBuilder.Services.AddTransient<RSPDifotPage>();
            mauiAppBuilder.Services.AddTransient<RspVehicleEnterPage>();
            //Trip Delivery Pages Registration
            mauiAppBuilder.Services.AddTransient<DownloadTripByDatePage>();
            mauiAppBuilder.Services.AddTransient<TripDeliveryStartPage>();
            mauiAppBuilder.Services.AddTransient<TripMemoViewPage>();
            mauiAppBuilder.Services.AddTransient<TripMemoCreatePage>();
            mauiAppBuilder.Services.AddTransient<TripMemoReplyPage>();
            mauiAppBuilder.Services.AddTransient<TripSelectionPage>();
            mauiAppBuilder.Services.AddTransient<TripPreviewPage>();
            mauiAppBuilder.Services.AddTransient<OdometerEntryPage>();
            mauiAppBuilder.Services.AddTransient<SelectVehiclePage>();
            mauiAppBuilder.Services.AddTransient<ShiftDateTimePage>();
            mauiAppBuilder.Services.AddTransient<TripSchedulePage>();
            mauiAppBuilder.Services.AddTransient<DecisionTreeFormPage>();
            mauiAppBuilder.Services.AddTransient<HomeCareDetailsPage>();
            mauiAppBuilder.Services.AddTransient<CustomerHoldingPage>();
            mauiAppBuilder.Services.AddTransient<DeliveryDetailsPage>();
            mauiAppBuilder.Services.AddTransient<TripProcessingPage>();
            mauiAppBuilder.Services.AddTransient<AmendLoadTablePage>();
            mauiAppBuilder.Services.AddTransient<CommentPopupPage>();
            mauiAppBuilder.Services.AddTransient<QuestionnairesFormPage>();
            mauiAppBuilder.Services.AddTransient<DifotSummaryPage>();
            mauiAppBuilder.Services.AddTransient<UkLifeLinePage>();
            mauiAppBuilder.Services.AddTransient<PrinterConfigurationPage>();
            mauiAppBuilder.Services.AddTransient<SelectPrintLayoutPage>();
            mauiAppBuilder.Services.AddTransient<InitiateCustomerBlindAuditPage>();
            mauiAppBuilder.Services.AddTransient<AddDeliveryToTripPage>();
            mauiAppBuilder.Services.AddTransient<TripDebrifingPage>();
            mauiAppBuilder.Services.AddTransient<CreateManualDeliveryPage>();
            mauiAppBuilder.Services.AddTransient<ConfigurableFormsPage>();
            //Single Delivery Pages Registration
            mauiAppBuilder.Services.AddTransient<SingleDeliveryDownloadPage>();
            //ViewTransactions Page Registration
            mauiAppBuilder.Services.AddTransient<ViewTransactionsPage>();

            mauiAppBuilder.Services.AddTransient<EnterCustomerNumberPage>();
            mauiAppBuilder.Services.AddTransient<CustomerBlindAuditProcessingPage>();
            mauiAppBuilder.Services.AddTransient<FinalizeAuditPage>();
            mauiAppBuilder.Services.AddTransient<ProcessingNippAuditPage>();
            mauiAppBuilder.Services.AddTransient<SearchLocationActivityPage>();
            mauiAppBuilder.Services.AddTransient<PlantInventoryMainStatePage>();
            mauiAppBuilder.Services.AddTransient<DriverFeedbackPage>();
            mauiAppBuilder.Services.AddTransient<MaterialMovementDtlsPage>();
            mauiAppBuilder.Services.AddTransient<MaterialMovementTypePage>();
            mauiAppBuilder.Services.AddTransient<ListingSummaryPage>();
            mauiAppBuilder.Services.AddTransient<UGCPage>();
            mauiAppBuilder.Services.AddTransient<DeliveryNumberActivityPage>();
            mauiAppBuilder.Services.AddTransient<ProcessingActivityPage>();

            mauiAppBuilder.Services.AddTransient<EnterDeliveryNumberPage>();
            mauiAppBuilder.Services.AddTransient<CaptureSignatureActivityPage>();
            mauiAppBuilder.Services.AddTransient<GoodsReceiptActivityPage>();
            mauiAppBuilder.Services.AddTransient<ChangePasswordActivityPage>();
            mauiAppBuilder.Services.AddTransient<CryoBatchActivityPage>();
            mauiAppBuilder.Services.AddTransient<EnterShipmentNumberPage>();
            mauiAppBuilder.Services.AddTransient<ShipmentControlProcessingPage>();

            return mauiAppBuilder;
        }
    }
}