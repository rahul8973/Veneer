using System.Windows.Input;
using VeneerApp.Mobile.Services;

namespace VeneerApp.Mobile.ViewModels;

/// <summary>
/// Backs the home page shown after a successful login. Provides navigation tiles for the
/// main business functions, a quick voice-add entry point, and sign-out.
/// </summary>
public class HomeViewModel : ObservableObject
{
    private readonly SessionState _sessionState;
    private readonly IAuthService _authService;
    private readonly ISpeechService _speechService;
    private readonly IBuyOrderApiClient _buyOrderApiClient;
    private readonly ISyncService _syncService;
    private bool _isBusy;
    private string? _statusMessage;
    private string? _errorMessage;

    public HomeViewModel(
        SessionState sessionState,
        IAuthService authService,
        ISpeechService speechService,
        IBuyOrderApiClient buyOrderApiClient,
        ISyncService syncService)
    {
        _sessionState = sessionState;
        _authService = authService;
        _speechService = speechService;
        _buyOrderApiClient = buyOrderApiClient;
        _syncService = syncService;

        GoToBuyOrdersCommand = new Command(async () => await Shell.Current.GoToAsync("//BuyOrdersPage"));
        GoToSellOrdersCommand = new Command(async () => await Shell.Current.GoToAsync("//SellOrdersPage"));
        GoToDashboardCommand = new Command(async () => await Shell.Current.GoToAsync("//DashboardPage"));
        VoiceAddCommand = new Command(async () => await VoiceAddAsync(), () => !IsBusy);
        SyncNowCommand = new Command(async () => await SyncNowAsync(), () => !IsBusy);
        LogoutCommand = new Command(async () => await LogoutAsync());

        _sessionState.Changed += (_, _) => RaiseUserChanged();
        _syncService.Changed += (_, _) => RaiseSyncChanged();
    }

    /// <summary>Raised when the user signs out so the host page can return to login.</summary>
    public event EventHandler? LoggedOut;

    public ICommand GoToBuyOrdersCommand { get; }

    public ICommand GoToSellOrdersCommand { get; }

    public ICommand GoToDashboardCommand { get; }

    public ICommand VoiceAddCommand { get; }

    public ICommand SyncNowCommand { get; }

    public ICommand LogoutCommand { get; }

    public string WelcomeMessage =>
        _sessionState.CurrentUser is { } user ? $"Welcome, {user.DisplayName}" : "Welcome";

    public string RoleLabel =>
        _sessionState.CurrentUser is { } user ? $"Signed in as {user.RoleLabel}" : string.Empty;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                (VoiceAddCommand as Command)?.ChangeCanExecute();
                (SyncNowCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string? StatusMessage
    {
        get => _statusMessage;
        set
        {
            if (SetProperty(ref _statusMessage, value))
            {
                OnPropertyChanged(nameof(HasStatus));
            }
        }
    }

    public bool HasStatus => !string.IsNullOrEmpty(StatusMessage);

    public string? ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (SetProperty(ref _errorMessage, value))
            {
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool IsOnline => _syncService.IsOnline;

    public int PendingCount => _syncService.PendingCount;

    public bool HasPending => _syncService.PendingCount > 0;

    public string SyncStatus
    {
        get
        {
            if (!_syncService.IsOnline)
            {
                return PendingCount > 0
                    ? $"Offline · {PendingCount} change(s) waiting to sync"
                    : "Offline · working locally";
            }

            return PendingCount > 0
                ? $"Online · syncing {PendingCount} change(s)"
                : "Online · all changes synced";
        }
    }

    private void RaiseUserChanged()
    {
        OnPropertyChanged(nameof(WelcomeMessage));
        OnPropertyChanged(nameof(RoleLabel));
    }

    private void RaiseSyncChanged()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            OnPropertyChanged(nameof(IsOnline));
            OnPropertyChanged(nameof(PendingCount));
            OnPropertyChanged(nameof(HasPending));
            OnPropertyChanged(nameof(SyncStatus));
        });
    }

    /// <summary>Refreshes the pending count when the page appears so the sync banner is current.</summary>
    public Task RefreshSyncStatusAsync() => _syncService.RefreshPendingCountAsync();

    private async Task SyncNowAsync()
    {
        if (!_syncService.IsOnline)
        {
            StatusMessage = null;
            ErrorMessage = "You are offline. Changes will sync automatically when the connection is back.";
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = null;
            StatusMessage = "Syncing...";

            var result = await _syncService.SyncAsync();

            StatusMessage = result.Failed > 0
                ? $"Synced with {result.Failed} item(s) still pending. They will retry automatically."
                : "All changes are synced.";
        }
        catch (Exception ex)
        {
            StatusMessage = null;
            ErrorMessage = $"Sync failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task VoiceAddAsync()
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;
            StatusMessage = "Listening...";

            var speech = await _speechService.ListenAsync();
            if (!speech.IsSuccess)
            {
                StatusMessage = null;
                ErrorMessage = speech.ErrorMessage;
                return;
            }

            StatusMessage = $"Heard: \"{speech.Text}\". Saving...";
            var created = await _buyOrderApiClient.CreateFromVoiceAsync(speech.Text!);

            StatusMessage = created is not null
                ? $"Added buy order for {created.SupplierName}."
                : null;

            if (created is null)
            {
                ErrorMessage = "The voice command could not be turned into a buy order.";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = null;
            ErrorMessage = $"Voice add failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LogoutAsync()
    {
        try
        {
            await _authService.SignOutAsync();
        }
        catch
        {
            // Sign-out failures should not block returning to the login screen.
        }

        _sessionState.SignOut();
        LoggedOut?.Invoke(this, EventArgs.Empty);
    }
}
