using System.Windows.Input;
using VeneerApp.Mobile.Services;

namespace VeneerApp.Mobile.ViewModels;

/// <summary>
/// Backs the login page. Offers two sign-in paths — Admin (Azure AD B2B) and Customer
/// (Azure AD B2C) — and raises <see cref="SignedIn"/> when authentication succeeds so
/// the app can swap to the main shell.
/// </summary>
public class LoginViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly SessionState _sessionState;
    private bool _isBusy;
    private string? _errorMessage;

    public LoginViewModel(IAuthService authService, SessionState sessionState)
    {
        _authService = authService;
        _sessionState = sessionState;
        AdminLoginCommand = new Command(async () => await SignInAsync(LoginRole.Admin), () => !IsBusy);
        CustomerLoginCommand = new Command(async () => await SignInAsync(LoginRole.Customer), () => !IsBusy);
    }

    /// <summary>Raised after a successful sign-in.</summary>
    public event EventHandler<UserSession>? SignedIn;

    public ICommand AdminLoginCommand { get; }

    public ICommand CustomerLoginCommand { get; }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                OnPropertyChanged(nameof(IsNotBusy));
                (AdminLoginCommand as Command)?.ChangeCanExecute();
                (CustomerLoginCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public bool IsNotBusy => !IsBusy;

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

    private async Task SignInAsync(LoginRole role)
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var result = role == LoginRole.Admin
                ? await _authService.SignInAdminAsync()
                : await _authService.SignInCustomerAsync();

            if (result.IsSuccess && result.Session is not null)
            {
                _sessionState.SignIn(result.Session);
                SignedIn?.Invoke(this, result.Session);
            }
            else
            {
                ErrorMessage = result.ErrorMessage ?? "Sign-in failed. Please try again.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Sign-in failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
