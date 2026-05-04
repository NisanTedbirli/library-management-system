using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.WPF.Services;
using LibraryManagementSystem.WPF.ViewModels.Admin;
using LibraryManagementSystem.WPF.ViewModels.Base;

namespace LibraryManagementSystem.WPF.ViewModels.Auth;

public class AdminLoginViewModel : BaseViewModel
{
    private readonly IAuthService _auth;
    private readonly INavigationService _nav;

    public AdminLoginViewModel(IAuthService auth, INavigationService nav)
    {
        _auth = auth;
        _nav = nav;
    }

    private string _username = string.Empty;
    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    private string _password = string.Empty;
    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public AsyncRelayCommand LoginCommand => new(LoginAsync);
    public RelayCommand BackCommand => new(() => _nav.NavigateTo<RoleSelectionViewModel>());

    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Kullanıcı adı ve şifre gereklidir.";
            return;
        }

        IsBusy = true;
        var result = await _auth.LoginAdminAsync(Username, Password);
        IsBusy = false;

        if (!result.Success)
        {
            ErrorMessage = result.ErrorMessage ?? "Giriş başarısız.";
            return;
        }

        _nav.NavigateTo<AdminDashboardViewModel>(vm =>
        {
            vm.AdminId = result.UserId;
            vm.AdminFullName = result.FullName;
        });
    }
}
