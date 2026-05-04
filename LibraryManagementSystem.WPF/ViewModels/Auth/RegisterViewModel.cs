using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.WPF.Services;
using LibraryManagementSystem.WPF.ViewModels.Base;
using LibraryManagementSystem.WPF.ViewModels.User;

namespace LibraryManagementSystem.WPF.ViewModels.Auth;

public class RegisterViewModel : BaseViewModel
{
    private readonly IAuthService _auth;
    private readonly INavigationService _nav;

    public RegisterViewModel(IAuthService auth, INavigationService nav)
    {
        _auth = auth;
        _nav = nav;
    }

    private string _firstName = string.Empty;
    public string FirstName
    {
        get => _firstName;
        set => SetProperty(ref _firstName, value);
    }

    private string _lastName = string.Empty;
    public string LastName
    {
        get => _lastName;
        set => SetProperty(ref _lastName, value);
    }

    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    private string _phone = string.Empty;
    public string Phone
    {
        get => _phone;
        set => SetProperty(ref _phone, value);
    }

    public string Password { get; set; } = string.Empty;
    public string PasswordConfirm { get; set; } = string.Empty;

    public AsyncRelayCommand RegisterCommand => new(RegisterAsync);
    public RelayCommand BackCommand => new(() => _nav.NavigateTo<UserLoginViewModel>());

    private async Task RegisterAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
        { ErrorMessage = "Ad ve soyad zorunludur."; return; }

        var atIdx = Email.IndexOf('@');
        if (string.IsNullOrWhiteSpace(Email) || atIdx <= 0 || atIdx == Email.Length - 1
            || Email.Contains(' ') || !Email.Substring(atIdx + 1).Contains('.'))
        { ErrorMessage = "Geçerli bir e-posta adresi girin. (örn: ad@alan.com)"; return; }

        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 6)
        { ErrorMessage = "Şifre en az 6 karakter olmalıdır."; return; }

        if (Password != PasswordConfirm)
        { ErrorMessage = "Şifreler eşleşmiyor."; return; }

        IsBusy = true;
        var result = await _auth.RegisterMemberAsync(
            FirstName.Trim(), LastName.Trim(),
            Email.Trim().ToLowerInvariant(),
            Password,
            string.IsNullOrWhiteSpace(Phone) ? null : Phone.Trim());
        IsBusy = false;

        if (result.Success)
            _nav.NavigateTo<UserDashboardViewModel>(vm =>
            {
                vm.MemberId = result.UserId;
                vm.MemberFullName = result.FullName;
            });
        else
            ErrorMessage = result.ErrorMessage ?? "Kayıt başarısız.";
    }
}
