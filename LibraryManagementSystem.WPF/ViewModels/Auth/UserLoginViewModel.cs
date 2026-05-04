using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.WPF.Services;
using LibraryManagementSystem.WPF.ViewModels.Base;
using LibraryManagementSystem.WPF.ViewModels.User;

namespace LibraryManagementSystem.WPF.ViewModels.Auth;

public class UserLoginViewModel : BaseViewModel
{
    private readonly IAuthService _auth;
    private readonly INavigationService _nav;

    public UserLoginViewModel(IAuthService auth, INavigationService nav)
    {
        _auth = auth;
        _nav = nav;
    }

    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    private string _password = string.Empty;
    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public AsyncRelayCommand LoginCommand => new(LoginAsync);
    public RelayCommand BackCommand => new(() => _nav.NavigateTo<RoleSelectionViewModel>());
    public RelayCommand RegisterCommand => new(() => _nav.NavigateTo<RegisterViewModel>());

    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "E-posta ve şifre gereklidir.";
            return;
        }

        IsBusy = true;
        var result = await _auth.LoginMemberAsync(Email, Password);
        IsBusy = false;

        if (!result.Success)
        {
            ErrorMessage = result.ErrorMessage ?? "Giriş başarısız.";
            return;
        }

        _nav.NavigateTo<UserDashboardViewModel>(vm =>
        {
            vm.MemberId = result.UserId;
            vm.MemberFullName = result.FullName;
        });
    }
}
