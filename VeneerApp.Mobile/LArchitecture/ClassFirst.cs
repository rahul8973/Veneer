using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Linde.LiMA_NG;
using Linde.LiMA_NG.Business;
using Linde.LiMA_NG.Common;
using Linde.LiMA_NG.Common.LNGUtility;
using Linde.LiMA_NG.HardwareAbstraction;
using Linde.LIMA_NG.MAUI.CustomControls;
using Linde.LIMA_NG.MAUI.Flows;
using Linde.LIMA_NG.MAUI.Handlers;
using Linde.LIMA_NG.MAUI.Interfaces;
using Linde.LIMA_NG.MAUI.Models;
using Linde.LIMA_NG.MAUI.Resources.Strings;
using Linde.LIMA_NG.MAUI.Services;
using Linde.LIMA_NG.MAUI.Utilities;
using Linde.LIMA_NG.MAUI.Views;
using Linde.LIMA_NG.MAUI.Views.PlantInventory;
using Linde.LIMA_NG.MAUI.Views.PopupPages;
using Linde.LIMA_NG.MAUI.Views.ReusableViews;
using Linde.LIMA_NG.MAUI.Views.TripDelivery;
using Mopups.Enums;
using Mopups.Interfaces;
using Mopups.Services;
using System.Collections.ObjectModel;
using static Linde.LiMA_NG.Common.ProcessFlowConstants;
using Constants = Linde.LiMA_NG.Common.Constants;
using System.Globalization;
using static Linde.LiMA_NG.Common.CommonBase;
using static Linde.LiMA_NG.LNGControllerFactory;
using CommunityToolkit.Maui;
using Linde.LIMA_NG.MAUI.ViewModels.Popups;
using Microsoft.Maui.Controls.Shapes;

namespace Linde.LIMA_NG.MAUI.ViewModels
{
    public partial class BaseViewModel : ObservableObject, IQueryAttributable, IAsyncDisposable, IPopUpDisplayService, IBarcodeScannerEnabled
    {
        protected Controllers controllerID = Controllers.Undefined;
        protected MainFlow mainFlow = null;
        protected activityRequestCode requestCode = 0;
        protected LNGActivityResultBundle bundle = null;
        public readonly IPopupNavigation popupNavigation;
        private IPopUpDisplayService popupDisplayService = null;
        private bool returnFromBarcodeScannerUI = false;
        private bool registeredForBarcode = false;
        public bool popupActive = false;
        public bool isProgressBarRunning = false;
        private readonly IPopupService _popupService;
        private IPopupOptions _popupOptions;

        [ObservableProperty]
        private double widthRequestSize;
        [ObservableProperty]
        private bool isUIBarcodeScanner;
        [ObservableProperty]
        private bool isFinaliseHamburgerVisible;
        [ObservableProperty]
        private ObservableCollection<HamburgerMenuItemModel> hambugerMenuItems;
        [ObservableProperty]
        private ObservableCollection<HamburgerMenuItemModel> finaliseHambugerMenuItems;
        public virtual int UserEventViewID { get { return -1; } }
        private bool toggleFullEmptyStatus = false;
        public BaseViewModel(IPopupNavigation _popupNavigation)
        {

            popupDisplayService = new PopUpDisplayServiceHandler();
            popupNavigation = _popupNavigation;
            HambugerMenuItems = [];
            FinaliseHambugerMenuItems = [];
            if (LNGBarcodeScanner.Instance != null)
            {
                IsUIBarcodeScanner = LNGBarcodeScanner.Instance.HasUI;
            }
            WidthRequestSize = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
        }

        public BaseViewModel(IPopupService popupService)
        {
            _popupService = popupService;
            HambugerMenuItems = [];
            FinaliseHambugerMenuItems = [];
            if (LNGBarcodeScanner.Instance != null)
            {
                IsUIBarcodeScanner = LNGBarcodeScanner.Instance.HasUI;
            }
            WidthRequestSize = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;

        }

        public BaseViewModel(IPopupNavigation _popupNavigation, IPopupService popupService)
        {
            popupDisplayService = new PopUpDisplayServiceHandler();
            popupNavigation = _popupNavigation;
            _popupService = popupService;
            HambugerMenuItems = [];
            FinaliseHambugerMenuItems = [];
            if (LNGBarcodeScanner.Instance != null)
            {
                IsUIBarcodeScanner = LNGBarcodeScanner.Instance.HasUI;
            }
            WidthRequestSize = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
            _popupOptions = new PopupOptions()
            {
                Shadow = null,
                PageOverlayColor = Color.FromArgb("#80000000"),
                CanBeDismissedByTappingOutsideOfPopup = false,
                Shape = new RoundRectangle
                {
                    CornerRadius = new CornerRadius(4),
                    BackgroundColor = Colors.White,
                    Stroke = Colors.Transparent,
                    StrokeThickness = 0
                }
            };
        }

        public virtual void SetHamburgerMenuData()
        {
            HambugerMenuItems.Clear();
            if (Shell.Current != null && Shell.Current.CurrentPage != null)
            {
                var currentPage = Shell.Current.CurrentPage.GetType();
                if (currentPage == typeof(DirectDeliveryPage))
                {
                    SetHamburgerForDDRefNumPage();
                }
                else
                {
                    SetDefaultBurgerMenu();
                }
            }
        }

        private void SetDefaultBurgerMenu()
        {
            AddBurgerItem(AppResources.About, BurgerMenuIdentifier.About);
        }

        private void SetHamburgerForDDRefNumPage()
        {
            AddBurgerItem(AppResources.PreferedLayoutTitle, BurgerMenuIdentifier.SelectPrintLayout);
            AddBurgerItem(AppResources.SearchDeliveryNumber, BurgerMenuIdentifier.SearchDeliveries);
            AddBurgerItem(AppResources.About, BurgerMenuIdentifier.About);
        }
        private void SetHamburgerForHomePage()
        {
            if (ConfigurationController.ConfiguredBackendType.IsImpress)
            {
                AddBurgerItem(AppResources.AdrLanguageTitle, BurgerMenuIdentifier.SelectADRLanguage);
            }
            AddBurgerItem(AppResources.ConfigurePrinter, BurgerMenuIdentifier.ConfigurePrinter);
            AddBurgerItem(AppResources.ResetAllLocalData, BurgerMenuIdentifier.ResetAllLocalData);
            AddBurgerItem(AppResources.About, BurgerMenuIdentifier.About);
            AddBurgerItem(AppResources.ExportAllLocalData, BurgerMenuIdentifier.ExportSystemStatus);

        }
        public virtual void SetHamburgerForDirectDeliveryMainPage()
        {
            AddBurgerItem(AppResources.ConfigurePrinterMenuTitle, BurgerMenuIdentifier.ConfigurePrinter);
            AddBurgerItem(AppResources.ExportAllLocalData, BurgerMenuIdentifier.ExportSystemStatus);
            AddBurgerItem(AppResources.About, BurgerMenuIdentifier.About);
            if (toggleFullEmptyStatus)
            {
                HambugerMenuItems.Append(new HamburgerMenuItemModel { ItemName = AppResources.FullEmptyMenuTitle, Identifier = BurgerMenuIdentifier.FullEmptyMenuTitle });
            }
            if (ConfigurationController.ConfiguredBackendType.IsNIPP)
            {
                AddBurgerItem(AppResources.PreferedLayoutTitle, BurgerMenuIdentifier.SelectPrintLayout);
            }
            if (ConfigurationController.ConfiguredBackendType.IsNIPP)
            {
                AddBurgerItem(AppResources.CancelDelivery, BurgerMenuIdentifier.CancelDelivery);
            }
            if (ConfigurationController.ConfiguredBackendType.IsImpress)
            {
                AddBurgerItem(AppResources.GetSerialMaterialCall, BurgerMenuIdentifier.CylinderLookupCall);
                AddBurgerItem(AppResources.FinalizeWithUnknowns, BurgerMenuIdentifier.FinalizeWithUnknowns);
            }
        }
        public void AddBurgerItem(string itemName, BurgerMenuIdentifier identifier, string flow = "")
        {
            HambugerMenuItems.Add(new HamburgerMenuItemModel { Identifier = identifier, ItemName = itemName, Flow = flow, IsItemVisible = true });
        }
        public void RemoveItem(BurgerMenuIdentifier identifier)
        {
            var itemToRemove = HambugerMenuItems.FirstOrDefault(item => item.Identifier == identifier);
            if (itemToRemove != null)
            {
                HambugerMenuItems.Remove(itemToRemove);
            }
        }
        public async Task ShowBurgerMenuErrorMessage()
        {
            await Toast.Make(AppResources.MenuMessage, ToastDuration.Long).Show();
        }

        [RelayCommand]
        public virtual async Task OnHamburgerMenuClick(HamburgerMenuItemModel obj)
        {
            await OnCloseHamburgerMenu(string.Empty);
            if (obj.Identifier == BurgerMenuIdentifier.About)
            {
                await OnClickOfAbout();
            }
        }

        public async Task OnClickOfAbout()
        {
            //AboutPopupPage aboutPopup = new AboutPopupPage(popupNavigation);
            //await popupNavigation.PushAsync(aboutPopup);
            await ShowPopupAsync<AboutPopupPageViewModel>();
        }

        private void ProcessSerialMaterial(LNGControllerResult data)
        {
            var resultData = data as LNGControllerResult;
            //ShowPopupOk(Convert.ToString(result.Data));
            // AlertDialog dialog = null;
            ShowPopupYesNo(
                resultData.Data as string,
                async (s, e) =>
                {
                    ProcessControllerResult(await GetController().ProcessUserEvent(UserEventViewID, (int)Constants.DirectDeliveryEvents.AnswerYes, resultData.Owner));
                    //btnFinalize.Clickable = true;
                },
                async (s, e) =>
                {
                    if (ConfigurationManager.Instance.ConfiguredBackendType.IsImpress)
                    {
                        //DismissDialog(dialog);
                        //HideProgressBar();
                        //btnFinalize.Clickable = true;
                    }
                    else
                    {
                        //DismissDialog(dialog);
                        ProcessControllerResult(await GetController().ProcessUserEvent(UserEventViewID, (int)Constants.DirectDeliveryEvents.AnswerNo, resultData.Owner));
                    }
                });
        }

        [RelayCommand]
        private async Task OnOpenHamburgerMenu(object obj)
        {
            HamburgerMenu page = new HamburgerMenu();
            page.Animation = new Mopups.Animations.MoveAnimation(MoveAnimationOptions.Left, MoveAnimationOptions.Left);
            page.BindingContext = this;
            await popupNavigation.PushAsync(page);
        }
        [RelayCommand]
        protected async Task OnCloseHamburgerMenu(object obj)
        {
            await DismissDialog();
        }
        public void RegisterForOnResume()
        {
            LNGPlatformSpecific.Instance.OnResume += OnResume;
        }

        public void DeRegisterForOnResume()
        {
            LNGPlatformSpecific.Instance.OnResume -= OnResume;
        }
        private void OnResume(object? sender, EventArgs e)
        {
            ShowPopupOk("OnResumeCalled");
        }
        internal ILNGController GetController()
        {
            if (controllerID == Controllers.Undefined)
            {
                //throw new InvalidOperationException("No controller ID defined!");
            }
            return Instance.GetController(controllerID);
        }

        protected Controllers GetControllerId()
        {
            return controllerID;
        }
        protected virtual async Task ProcessControllerResult(LNGControllerResult result)
        {
            NGLog.Logger().Information($"Processing Controller result: Code=[{result.Result}] Owner=[{result.Owner}] Data=[{result.Data}]");

            if (result.Result == LNGControllerResult.ResultCode.Ok)
            {
                Finish((int)actionResultCode.OK);
            }
            else if (result.Result == LNGControllerResult.ResultCode.Cancel)
            {
                Finish(actionResultCode.CANCEL);
            }
            else if (result.Result == LNGControllerResult.ResultCode.FinishWithResult)
            {
                Finish((actionResultCode)result.Data);
            }
            else if (result.Result == LNGControllerResult.ResultCode.ShowError)
            {
                PlayRumble(CommonBase.Sound.FAILURE);
                ShowPopupOk(result.Data as string);

            }
            else if (result.Result == LNGControllerResult.ResultCode.ShowMessage)
            {
                PlayRumble(CommonBase.Sound.FAILURE);
                ShowPopupOk(Convert.ToString(result.Data));
            }
            else if (result.Result == LNGControllerResult.ResultCode.ShowQuestion)
            {
                ShowQuestion(result.Data as string, result.Owner);
            }
            else if (result.Result == LNGControllerResult.ResultCode.DoNothing)
            {
                // do nothing, stay where you are
            }
            else
            {
                ShowPopupOk("Unexpected controller result " + result.Result.ToString());
            }
        }


        protected void ShowQuestion(string msg, string owner)
        {
            ShowPopupYesNo(
                msg,
                async (s, e) =>
                {
                    await DismissDialog();
                    ProcessControllerResult(await GetController().ProcessUserEvent(UserEventViewID, (int)Constants.DirectDeliveryEvents.AnswerYes, owner));
                },
                async (s, e) =>
                {
                    await DismissDialog();
                    ProcessControllerResult(await GetController().ProcessUserEvent(UserEventViewID, (int)Constants.DirectDeliveryEvents.AnswerNo, owner));
                });
        }

        internal void Finish(actionResultCode resultCode, object data = null)
        {
            try
            {
                ILNGController controllerId = GetController();
                if (controllerId != Instance.GetController(Controllers.Undefined))
                {
                    controllerId.OnProgressUpdate -= Default_OnProgressUpdate;
                }
                mainFlow.DispatchEvent((int)requestCode, resultCode, data);

                if (resultCode == actionResultCode.EXIT)
                {
                    Application.Current.Quit();
                }

                if (resultCode == actionResultCode.RESTART)
                {
                    LNGPlatformSpecific.Instance.RestartApp();
                }
            }
            catch (Exception ex)
            {
                NGLog.Logger().Error(ex, string.Format("Exception while dispatching / processing of Activity Result: requestCode={0}, resultCode={1}", requestCode, resultCode));
            }
        }

        protected void Finish(int resultCode, object data = null)
        {
            try
            {
                GetController().OnProgressUpdate -= Default_OnProgressUpdate;

                mainFlow.DispatchEvent((int)requestCode, (actionResultCode)resultCode, data);
            }
            catch (Exception ex)
            {
                NGLog.Logger().Error(ex, string.Format("Exception while dispatching / processing of Activity Result: requestCode={0}, resultCode={1}", requestCode, resultCode));
            }
        }

        protected void ChangeCultureForUser(string appLanguage)
        {
            try
            {
                var culture = new CultureInfo(appLanguage);

                //Thread.CurrentThread.CurrentCulture = culture;
                //Thread.CurrentThread.CurrentUICulture = culture;

                //CultureInfo.DefaultThreadCurrentCulture = culture;
                //CultureInfo.DefaultThreadCurrentUICulture = culture;
                LocalizationResourceManager.Instance.SetCulture(culture);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task ShowProgressBar(string message = "")
        {
            try
            {
                if (!isProgressBarRunning)
                {
                    isProgressBarRunning = true;
                    SetProgressBarMessage(message);
                    CustomProgressBar progressPage = (CustomProgressBar)popupNavigation.PopupStack?.FirstOrDefault(x => x.GetType() == typeof(CustomProgressBar));
                    if (progressPage == null)
                    {
                        await popupNavigation.PushAsync(LNGProgressBar.Instance.ProgressBar as CustomProgressBar);
                    }
                }
            }
            catch (Exception ex)
            {
                NGLog.Logger().Error(ex, "exception on ShowProgressBar");
            }
        }

        internal async Task HideProgressBar()
        {
            try
            {
                if (isProgressBarRunning)
                {
                    isProgressBarRunning = false;
                    await popupNavigation.RemovePageAsync(LNGProgressBar.Instance.ProgressBar as CustomProgressBar);
                }
            }
            catch (Exception ex)
            {
                NGLog.Logger().Error(ex, "Exception on HideProgressBar");
            }
        }

        protected void SetProgressBarMessage(string message)
        {
            LNGProgressBar.Instance.SetProgressText(message);
        }

        public virtual void ShowPopupOk(int msgid, EventHandler onOK = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;


            popupDisplayService.ShowPopupOk(msgid, async (s, e) => { await DismissDialog(); onOK?.Invoke(s, e); });

        }

        public virtual void ShowPopupOk(string msg, EventHandler onOK = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;


            popupDisplayService.ShowPopupOk(msg, async (s, e) => { await DismissDialog(); onOK?.Invoke(s, e); });

        }
        public virtual async void ShowPopupOk(List<string> messages, EventHandler onOK = null)
        {
            if (messages == null || messages.Count == 0)
                return;

            foreach (var msg in messages)
            {
                if (BarcodeScannerEnabled())
                {
                    DeregisterForBarcodes();
                }

                popupActive = true;

                var tcs = new TaskCompletionSource<bool>();
                popupDisplayService.ShowPopupOk(msg, async (s, e) =>
                {
                    await DismissDialog(); // re-registers scanner if enabled
                    tcs.TrySetResult(true);
                });

                await tcs.Task; // wait until user dismisses the current alert
            }

            onOK?.Invoke(this, EventArgs.Empty);
        }
        public virtual void ShowPopupOkNoRumble(int msgid, EventHandler onOK = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;


            popupDisplayService.ShowPopupOkNoRumble(msgid, async (s, e) => { await DismissDialog(); onOK?.Invoke(s, e); });

        }
        public virtual void ShowPopupOkNoRumble(string msg, EventHandler onOK = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupOkNoRumble(msg, async (s, e) => { await DismissDialog(); onOK?.Invoke(s, e); });

        }

        public virtual void ShowPopupOkNotNow(string msg, EventHandler onOK = null, EventHandler onNo = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupOkNotNow(msg, async (s, e) => { await DismissDialog(); onOK?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onNo?.Invoke(s, e); });

        }

        public virtual void ShowPopupOkNotNow(int msgid, EventHandler onOK = null, EventHandler onNo = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupOkNotNow(msgid, async (s, e) => { await DismissDialog(); onOK?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onNo?.Invoke(s, e); });

        }
        public virtual void ShowPopupYesNo(int msgid, EventHandler onYesOk = null, EventHandler onNo = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupYesNo(msgid, async (s, e) => { await DismissDialog(); onYesOk?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onNo?.Invoke(s, e); });

        }

        public virtual void ShowPopupBreakCancel(string msg, EventHandler onBreak = null, EventHandler onCancel = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupBreakCancel(msg, async (s, e) => { await DismissDialog(); onBreak?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onCancel?.Invoke(s, e); });

        }

        public virtual void ShowPopupBreakCancel(int msgid, EventHandler onBreak = null, EventHandler onCancel = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupBreakCancel(msgid, async (s, e) => { await DismissDialog(); onBreak?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onCancel?.Invoke(s, e); });

        }

        public virtual void ShowPopupOkCancel(int msgid, EventHandler onOk = null, EventHandler onCancel = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }
            popupActive = true;
            popupDisplayService.ShowPopupOkCancel(msgid, async (s, e) => { await DismissDialog(); onOk.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onCancel?.Invoke(s, e); });

        }

        public void ShowPopupOkCancel(string msg, EventHandler onOk = null, EventHandler onCancel = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupOkCancel(msg, async (s, e) => { await DismissDialog(); onOk?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onCancel?.Invoke(s, e); });

        }

        public virtual void ShowPopupAssignAll(int msgid, EventHandler onAssignAll = null, EventHandler onBreak = null, EventHandler onCancel = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupAssignAll(msgid, async (s, e) => { await DismissDialog(); onAssignAll?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onBreak?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onCancel?.Invoke(s, e); });
        }

        public virtual void ShowPopupAssignAll(string msg, EventHandler onAssignAll = null, EventHandler onBreak = null, EventHandler onCancel = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupAssignAll(msg,
                async (s, e) => { await DismissDialog(); onAssignAll?.Invoke(s, e); },
                async (s, e) => { await DismissDialog(); onBreak?.Invoke(s, e); },
                async (s, e) => { await DismissDialog(); onCancel?.Invoke(s, e); });
        }

        public virtual void ShowPopupRemoveAll(int msgid, EventHandler onRemoveAll = null, EventHandler onRemove = null, EventHandler onCancel = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupRemoveAll(msgid, async (s, e) => { await DismissDialog(); onRemoveAll?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onRemove?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onCancel?.Invoke(s, e); });
        }

        public virtual void ShowPopupRemoveAll(string msg, EventHandler onRemoveAll = null, EventHandler onRemove = null, EventHandler onCancel = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupRemoveAll(msg, async (s, e) => { await DismissDialog(); onRemoveAll?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onRemove?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onCancel?.Invoke(s, e); });
        }

        public async Task DismissDialog()
        {
            popupActive = false;
            await popupDisplayService.DismissDialog();

            if (BarcodeScannerEnabled())
            {
                RegisterForBarcodes();
            }
        }

        protected virtual bool BarcodeScannerEnabled() => false;

        public bool DeregisterForBarcodes()
        {
            bool result = registeredForBarcode;
            if (registeredForBarcode)
            {

                NGLog.Logger().Debug("Deregistered for barcode");
                LNGBarcodeScanner.Instance.OnBarcode -= LNGBarcodeScanner_OnBarcode;
                LNGBarcodeScanner.Instance.OnDeviceHardwareButton -= Instance_OnDeviceHardwareButton;
                registeredForBarcode = false;
            }

            return result;
        }

        public void RegisterForBarcodes()
        {
            if (!registeredForBarcode)
            {
                NGLog.Logger().Debug("Registered for barcode");
                LNGBarcodeScanner.Instance.OnBarcode += LNGBarcodeScanner_OnBarcode;
                LNGBarcodeScanner.Instance.OnDeviceHardwareButton += Instance_OnDeviceHardwareButton;
                registeredForBarcode = true;
            }
        }

        private void Instance_OnDeviceHardwareButton(object sender, EventArgs e)
        {
            Scan();
        }

        public void Scan()
        {
            try
            {
                LNGBarcodeScanner.Instance.Scan();
            }
            catch (Exception ex)
            {
                NGLog.Logger().Error(ex, "Exception while starting barcode scanning");
            }
        }

        public void ContinueWithBarcodeScanning()
        {
            try
            {
                LNGBarcodeScanner.Instance.Continue();
            }
            catch (Exception ex)
            {
                NGLog.Logger().Error(ex, "Exception while re-starting barcode scanning after barcode processing");
            }
        }

        public bool ShowScanButton()
        {
            return LNGBarcodeScanner.Instance.HasUI;
        }

        protected virtual Task ProcessBarcode(LNGBarcode barcode) { throw new NotImplementedException("Barcode processing is not implemented in barcode scanning enable activity!"); }

        protected void LNGBarcodeScanner_OnBarcode(object sender, LNGBarcodeAvailableEventArgs e)
        {
            try
            {
                ProcessBarcode(e.Barcode);
            }
            catch (Exception ex)
            {
                NGLog.Logger().Error(ex, string.Format("Exception while processing the barcode [{0}] of type {1}", e.Barcode.Content, e.Barcode.LabelType));
            }
        }

        public void ShowPopupYesNo(string msg, EventHandler onYesOk = null, EventHandler onNo = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupYesNo(msg, async (s, e) => { await DismissDialog(); onYesOk?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onNo?.Invoke(s, e); });

        }
        public async Task<bool> ShowPopupYesNoAsync(string msg, EventHandler onYesOk = null, EventHandler onNo = null)
        {
            if (BarcodeScannerEnabled())
                DeregisterForBarcodes();

            popupActive = true;

            var tcs = new TaskCompletionSource<bool>();

            popupDisplayService.ShowPopupYesNo(
                msg,
                async (s, e) =>
                {
                    await DismissDialog();
                    tcs.TrySetResult(true); // Yes
                },
                async (s, e) =>
                {
                    await DismissDialog();
                    tcs.TrySetResult(false); // No
                });

            return await tcs.Task;
        }
        public void ShowPopupCancel(int msgid, EventHandler onCancel = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupYesNo(msgid, async (s, e) => { await DismissDialog(); onCancel?.Invoke(s, e); });

        }

        public void ShowPopupCancel(string msg, EventHandler onCancel = null)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupYesNo(msg, async (s, e) => { await DismissDialog(); onCancel?.Invoke(s, e); });

        }

        public void ShowPopupOkBack(int msgid, EventHandler onOk, EventHandler onBack)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupYesNo(msgid, async (s, e) => { await DismissDialog(); onOk?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onBack?.Invoke(s, e); });

        }

        public void ShowPopupOkBack(string msg, EventHandler onOk, EventHandler onBack)
        {
            if (BarcodeScannerEnabled())
            {
                DeregisterForBarcodes();
            }

            popupActive = true;
            popupDisplayService.ShowPopupYesNo(msg, async (s, e) => { await DismissDialog(); onOk?.Invoke(s, e); }, async (s, e) => { await DismissDialog(); onBack?.Invoke(s, e); });

        }

        internal void PlayRumble(Sound type)
        {
            Vibration.Default.Vibrate(1000);//For Vibration of phone

            PlatformServices platformService = new PlatformServices();// For playing of sound
            platformService.PlaySound(type);
        }

        async Task IPopUpDisplayService.DismissDialog()
        {
            await popupDisplayService.DismissDialog();
        }



        protected async void Default_OnProgressUpdate(object sender, EventArgs e)
        {
            string message = (e as ProgressUpdateEventArgs).Data as string;

            if (!isProgressBarRunning && (!string.IsNullOrEmpty(message)))
            {
                await ShowProgressBar(message);
            }
            else if (string.IsNullOrEmpty(message))
            {
                await HideProgressBar();
            }
            else
            {
                SetProgressBarMessage(message);
            }
        }

        public static object GetCurrentWindow()
        {
#if ANDROID
            return Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
#elif IOS
            return UIKit.UIApplication.SharedApplication.KeyWindow;
#else
            return null;
#endif
        }

        public LNGActivityResultBundle GetBundle()
        {
            return bundle;
        }
        public virtual Task OnAppearingAsync()
        {
            PlatformServices platformServices = new();
            if (platformServices.IsLocationTrackingStarted())
            {
                try
                {
                    GetController().OnControllerStartStop += LNGActivity_OnControllerStartStop;
                    GetController().OnParagonEventCapture += LNGActivity_OnStartTripEventCapture;
                }
                catch (Exception ex)
                {

                }
            }
            return Task.CompletedTask;
        }
        //private void SetInvariantCulture()
        //{
        //    CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        //}
        private void LNGActivity_OnStartTripEventCapture(object sender, EventArgs e)
        {
            PlatformServices platformServices = new();
            var status = e as StatusUpdateEventArgs;
            if (status != null && status.status)
            {
                NGLog.Logger("Position capturing started now");
                platformServices.StartCapturingGeoLocation(true);
            }
            else
            {
                NGLog.Logger("Position capturing disabled now");
                platformServices.StartCapturingGeoLocation(false);
            }
        }
        private void LNGActivity_OnControllerStartStop(object sender, EventArgs e)
        {
            PlatformServices platformServices = new();
            platformServices.StopLocationService();
        }
        public virtual void OnDisappearingAsync()
        {
            PlatformServices platformServices = new();
            if (platformServices.IsLocationTrackingStarted())
            {
                try
                {
                    GetController().OnControllerStartStop -= LNGActivity_OnControllerStartStop;
                    GetController().OnParagonEventCapture -= LNGActivity_OnStartTripEventCapture;
                }
                catch (Exception ex)
                {

                }
            }
        }
        public virtual Task OnBackButtonPressed()
        {
            return Task.CompletedTask;
        }
        public virtual void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            try
            {
                //SetInvariantCulture();
                mainFlow = query[nameof(MainFlow)] as MainFlow;
                requestCode = (activityRequestCode)query[nameof(activityRequestCode)];
                controllerID = (Controllers)query["controllerID"];
                bundle = (LNGActivityResultBundle)query[nameof(LNGActivityResultBundle)];
                GetController().OnProgressUpdate += Default_OnProgressUpdate;
            }
            catch (Exception ex)
            {
                NGLog.Logger().Error(ex, "Exception in ApplyQueryAttributes of BaseViewModel");
            }
        }

        #region LiMANavigation
        /// <summary>
        /// Navigates to a page registered for the specified ViewModel type. The page should be registered in the RouteRegistry beforehand. This method uses Shell navigation to navigate to the page.
        /// </summary>
        /// <typeparam name="TPage"></typeparam>
        /// <returns></returns>
        public async Task NavigateToAsync<TPage>() where TPage : Page
        {
            if (Shell.Current.CurrentPage?.BindingContext is IAsyncDisposable disposable)
            {
                await disposable.DisposeAsync(); // already on the target page, no need to navigate
            }
            await Shell.Current.GoToAsync(typeof(TPage).Name);
        }
        /// <summary>        /// Navigates to a page registered for the specified ViewModel type, with the provided parameters. The page should be registered in the RouteRegistry beforehand. This method uses Shell navigation to navigate to the page.
        /// </summary>        /// <typeparam name="TPage"></typeparam>
        /// <param name="parameters">The parameters to pass to the target page</param>      /// <returns></returns>             
        public async Task NavigateToAsync<TPage>(IDictionary<string, object>? parameters = null) where TPage : Page
        {
            if (Shell.Current.CurrentPage?.BindingContext is IAsyncDisposable disposable)
            {
                await disposable.DisposeAsync(); // already on the target page, no need to navigate
            }
            await Shell.Current.GoToAsync(typeof(TPage).Name, parameters);
        }
        /// <summary>
        /// Navigates to a page registered for the specified ViewModel type and clears the navigation history. The page should be registered in the RouteRegistry beforehand. This method uses Shell navigation to navigate to the page, then it removes all previous pages from the navigation stack and forces garbage collection to free up memory. Use this for navigating to pages that should not return to the previous page (e.g. after logout or when navigating to a main page after completing a flow).
        /// </summary>
        /// <typeparam name="TPage"></typeparam>
        /// <returns></returns>
        public async Task NavigateToGlobalAsync<TPage>() where TPage : Page
        {
            if (Shell.Current.CurrentPage?.BindingContext is IAsyncDisposable disposable)
            {
                await disposable.DisposeAsync(); // already on the target page, no need to navigate
            }
            // Use normal navigation first, then hard-clear history and collect memory.
            await Shell.Current.GoToAsync(typeof(TPage).Name);
            await ClearNavigationHistoryAndCollectAsync();
        }
        /// <summary>
        /// Navigates to a page registered for the specified ViewModel type with the provided parameters and clears the navigation history. The page should be registered in the RouteRegistry beforehand. This method uses Shell navigation to navigate to the page, then it removes all previous pages from the navigation stack and forces garbage collection to free up memory. Use this for navigating to pages that should not return to the previous page (e.g. after logout or when navigating to a main page after completing a flow).
        /// </summary>
        /// <typeparam name="TPage"></typeparam>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task NavigateToGlobalAsync<TPage>(IDictionary<string, object>? parameters = null) where TPage : Page
        {
            if (Shell.Current.CurrentPage?.BindingContext is IAsyncDisposable disposable)
            {
                await disposable.DisposeAsync(); // already on the target page, no need to navigate
            }
            // Use normal navigation first, then hard-clear history and collect memory.
            await Shell.Current.GoToAsync(typeof(TPage).Name, parameters);
            await ClearNavigationHistoryAndCollectAsync();
        }
        /// <summary>
        /// Navigates back to the root page in the navigation stack. This method uses Shell navigation to pop to the root page.
        /// </summary>
        /// <returns></returns>
        public async Task NavigateToRootAsync()
        {
            if (Shell.Current.CurrentPage?.BindingContext is IAsyncDisposable disposable)
            {
                await disposable.DisposeAsync(); // already on the target page, no need to navigate
            }
            await Shell.Current.Navigation.PopToRootAsync();
        }
        /// <summary>
        /// Navigates back to the previous page in the navigation stack. This method uses Shell navigation to go back one page.
        /// </summary>
        /// <returns></returns>
        public async Task NavigateBackAsync()
        {
            if (Shell.Current.CurrentPage?.BindingContext is IAsyncDisposable disposable)
            {
                await disposable.DisposeAsync(); // already on the target page, no need to navigate
            }
            await Shell.Current.GoToAsync("..");
        }
        /// <summary>
        /// Navigates back to the previous page in the navigation stack with the provided parameters. This method uses Shell navigation to go back one page and passes the parameters to the previous page.
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task NavigateBackAsync(IDictionary<string, object>? parameters = null)
        {
            if (Shell.Current.CurrentPage?.BindingContext is IAsyncDisposable disposable)
            {
                await disposable.DisposeAsync(); // already on the target page, no need to navigate
            }
            await Shell.Current.GoToAsync("..", parameters);
        }
        /// <summary>
        /// Removes all previous pages from the navigation stack and forces garbage collection to free up memory. Use this after navigating to a page that should not return to the previous page (e.g. after logout or when navigating to a main page after completing a flow).
        /// </summary>
        /// <returns></returns>
        private static async Task ClearNavigationHistoryAndCollectAsync()
        {
            var navigation = Shell.Current?.Navigation;
            if (navigation == null)
            {
                return;
            }

            while (navigation.ModalStack.Count > 0)
            {
                await navigation.PopModalAsync(false);
            }

            // Keep only the current page and release references from removed pages.
            var pagesToRemove = navigation.NavigationStack
                .Take(Math.Max(0, navigation.NavigationStack.Count - 1))
                .OfType<Page>()
                .ToList();

            foreach (var page in pagesToRemove)
            {
                if (page.BindingContext is IAsyncDisposable pageDisposable)
                {
                    await pageDisposable.DisposeAsync();
                }
                page.BindingContext = null;
                navigation.RemovePage(page);
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }
        /// <summary>
        /// Shows a popup page registered for the specified ViewModel type. The popup page should be registered in the RouteRegistry beforehand. This method uses the injected IPopupDisplayService to show the popup.
        /// </summary>
        /// <typeparam name="TViewModel"></typeparam>
        /// <returns></returns>
        public async Task ShowPopupAsync<TViewModel>() where TViewModel : class
        {
            await _popupService.ShowPopupAsync<TViewModel>(
                Shell.Current, _popupOptions);
        }
        /// <summary>
        /// Shows a popup page registered for the specified ViewModel type with the provided parameters. The popup page should be registered in the RouteRegistry beforehand. This method uses the injected IPopupDisplayService to show the popup and passes the parameters to the popup page.
        /// </summary>
        /// <typeparam name="TViewModel"></typeparam>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task ShowPopupAsync<TViewModel>(IDictionary<string, object> parameters) where TViewModel : class
        {
            await _popupService.ShowPopupAsync<TViewModel>(
                Shell.Current,
                _popupOptions,
                parameters);
        }
        /// <summary>
        /// Shows a popup page registered for the specified ViewModel type and returns a result. The popup page should be registered in the RouteRegistry beforehand. This method uses the injected IPopupDisplayService to show the popup and waits for the result from the popup page.
        /// </summary>        /// <typeparam name="TViewModel"></typeparam>
        /// <typeparam name="TResult"></typeparam>      /// <returns>The result from the popup page</returns>   
        public async Task<TResult?> ShowPopupAsync<TViewModel, TResult>() where TViewModel : class
        {
            var result = await _popupService
                .ShowPopupAsync<TViewModel, TResult>(
                    Shell.Current, _popupOptions);

            return result.Result;
        }
        /// <summary>
        /// Shows a popup page registered for the specified ViewModel type with the provided parameters and returns a result. The popup page should be registered in the RouteRegistry beforehand. This method uses the injected IPopupDisplayService to show the popup, passes the parameters to the popup page, and waits for the result from the popup page.
        /// </summary>
        /// <typeparam name="TViewModel"></typeparam>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task<TResult?> ShowPopupAsync<TViewModel, TResult>(IDictionary<string, object> parameters) where TViewModel : class
        {
            var result = await _popupService
                .ShowPopupAsync<TViewModel, TResult>(
                    Shell.Current,
                    _popupOptions,
                    parameters);

            return result.Result;
        }
        /// <summary>
        /// Closes the currently displayed popup page. This method uses the injected IPopupDisplayService to close the popup. If the popup was shown with ShowPopupAsync that returns a result, this method can also pass the result back to the caller.
        /// </summary>
        /// <returns></returns>
        public async Task ClosePopupAsync()
        {
            await _popupService.ClosePopupAsync(
                Shell.Current);
        }
        /// <summary>
        /// Closes the currently displayed popup page and passes a result back to the caller. This method uses the injected IPopupDisplayService to close the popup and passes the result back to the caller if the popup was shown with ShowPopupAsync that returns a result.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="result"></param>
        /// <returns></returns>
        public async Task ClosePopupAsync<TResult>(TResult result)
        {
            await _popupService.ClosePopupAsync(
                Shell.Current,
                result);
        }
        /// <summary>
        /// Disposes the ViewModel asynchronously. This method can be used to clean up any resources or subscriptions when the ViewModel is no longer needed. The default implementation throws NotImplementedException, so it should be overridden in derived classes if asynchronous disposal is needed.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public virtual async ValueTask DisposeAsync()
        {
            await Task.CompletedTask;
        }
        #endregion
    }
}

