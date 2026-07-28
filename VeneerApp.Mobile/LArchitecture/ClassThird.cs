using Android.Widget;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Linde.LiMA_NG.Business;
using Linde.LiMA_NG.Common;
using Linde.LiMA_NG.Model;
using Linde.LIMA_NG.MAUI.Core.Network;
using Linde.LIMA_NG.MAUI.CustomControls;
using Linde.LIMA_NG.MAUI.Services;
using Linde.LIMA_NG.MAUI.Views.CountrySelection;
using Linde.LIMA_NG.MAUI.Views.Login;
using Microsoft.Maui.Controls.Platform.Compatibility;
using System;
using System.Threading.Tasks;
using VeneerApp.Mobile;

namespace Linde.LIMA_NG.MAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            AppConfig.Instance.IsMaui = true;
            //SetBorderlessEntry();
            SetBorderlessEditor();
            SetBorderlessPicker();
            SetSelectedLabel();
            SetBorderlessDateAndTimePicker();
            AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;
            TaskScheduler.UnobservedTaskException += TaskSchedulerOnUnobservedTaskException;
            Connectivity.ConnectivityChanged += Connectivity_ConnectivityChanged;
            if (Current != null)
            {
                Current.UserAppTheme = AppTheme.Light;
                this.RequestedThemeChanged += (s, e) => { Application.Current.UserAppTheme = AppTheme.Light; };
            }
        }

        private void SetBorderlessDateAndTimePicker()
        {
#if ANDROID
            Microsoft.Maui.Handlers.DatePickerHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
            {
                handler.PlatformView.Background = null;
            });

            // Remove underline for TimePicker
            Microsoft.Maui.Handlers.TimePickerHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
            {
                handler.PlatformView.Background = null;
            });
#endif
        }

        private DateTime _lastTrigger = DateTime.MinValue;
        private readonly TimeSpan _debounce = TimeSpan.FromSeconds(20);

        private bool _isRunning;
        private readonly object _lock = new();

        /// <summary>
        /// Handles the connectivity changed event to check for internet availability and display appropriate messages.
        /// If the device is connected to WiFi, it retrieves WiFi information and checks for VPN status on Android devices.
        /// If the device is offline, it displays an offline message.   
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Connectivity_ConnectivityChanged(object? sender, ConnectivityChangedEventArgs e)
        {
            if (await NetworkManager.IsInternetValidatedAsync())
            {
                if (e.ConnectionProfiles.Contains(ConnectionProfile.WiFi))
                {
                    try
                    {
                        #region Wifi Info
                        if (OperatingSystem.IsAndroidVersionAtLeast(31))
                        {
                            await NetworkManager.GetWifiInfoApi31Async();
                        }
                        else
                        {
                            await NetworkManager.GetWifiInfoLegacy();
                        }
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        NGLog.Logger().Error(ex, "Error getting WiFi info or VPN Status");
                    }
                }
                await Toast.Make("🟢 You are Online", ToastDuration.Long, 14).Show();
                NGLog.Logger().Information("Connectivity_ConnectivityChanged - Online : Internet connection available.");
            }
            else
            {
                await Toast.Make("🔴 You are Offline", ToastDuration.Long, 14).Show();
                NGLog.Logger().Information("Connectivity_ConnectivityChanged - Offline : No internet connection.");
            }

            // Only care about INTERNET
            // if (e.NetworkAccess != NetworkAccess.Internet)
            //     return;

            // if (!ConfigurationManager.Instance.ConfiguredBackendType.IsImpress)
            //     return;

            // lock (_lock)
            // {
            //     // Prevent multiple parallel calls
            //     if (_isRunning)
            //         return;

            //     //Ignore rapid reconnect storms
            //     if (DateTime.UtcNow - _lastTrigger < _debounce)
            //         return;

            //     _lastTrigger = DateTime.UtcNow;
            //     _isRunning = true;
            // }

            // // Delay to allow network stabilization
            // _ = Task.Run(async () =>
            // {
            //     try
            //     {
            //         // WAIT before calling API
            //         await Task.Delay(5000);

            //         await ServerManagerFactory.Instance.Manager.RegisterDeviceForCylinderStatusPush(true);
            //     }
            //     catch (Exception ex)
            //     { 
            //         NGLog.Logger().Error(ex, "Error registering for cylinder status push on connectivity change");
            //     }

            //     finally
            //     {
            //         lock (_lock)
            //         {
            //             _isRunning = false;
            //         }
            //     }
            // });
        }
        private void TaskSchedulerOnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            NGLog.Logger().Fatal(e.Exception, "Unobserved task exception!");
        }

        private void CurrentDomainOnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            NGLog.Logger().Fatal(e.ExceptionObject as Exception, "Unhandled exception!");
        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        protected override void OnStart()
        {
            base.OnStart();
            //AppSessionManager.Instance.StartSession(); // Because ANR analysis commented ref Task 266693: MAUI: Fix for Device crash issue
        }

        protected override void OnResume()
        {
            base.OnResume();
        }

        protected override void OnSleep()
        {
            base.OnSleep();
        }
        private void SetSelectedLabel()
        {
            Microsoft.Maui.Handlers.LabelHandler.Mapper.AppendToMapping(nameof(CustomLable), (handler, view) =>
            {
#if ANDROID
                if (view is CustomLable)
                {
                    handler.PlatformView.SetTextIsSelectable(true);
                }
#endif

            });
        }
        //        private void SetBorderlessEntry()
        //        {
        //            Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping(nameof(BorderlessEntry), (handler, view) =>
        //            {
        //#if ANDROID
        //                handler.PlatformView.Background = null;
        //                handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
        //                if (view is CustomLoginEntry cust_entry)
        //                {
        //                    handler.PlatformView.InputType = Android.Text.InputTypes.ClassText
        //                        | Android.Text.InputTypes.TextFlagNoSuggestions
        //                        | Android.Text.InputTypes.TextVariationVisiblePassword;

        //                    handler.PlatformView.Typeface = Android.Graphics.Typeface.Create("ArimoRegular", Android.Graphics.TypefaceStyle.Normal);
        //                    if (!cust_entry.IsTextVisible)
        //                    {
        //                        handler.PlatformView.TransformationMethod = PasswordTransformationMethod.Instance;
        //                    }
        //                }
        //#elif IOS
        //                handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
        //                handler.PlatformView.Layer.BorderWidth = 0;
        //                handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
        //#endif
        //            });
        //        }

        private void SetBorderlessEditor()
        {
            Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping(nameof(BorderlessEditor), (handler, view) =>
            {
#if ANDROID
                handler.PlatformView.Background = null;
                handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
#elif IOS
                handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
                handler.PlatformView.Layer.BorderWidth = 0;
                //handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#endif
            });
        }

        private void SetBorderlessPicker()
        {
            Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping(nameof(BorderlessPicker), (handler, view) =>
            {
#if ANDROID
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#elif IOS
                handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
                handler.PlatformView.Layer.BorderWidth = 0;
                handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#endif
            });
        }
    }
}