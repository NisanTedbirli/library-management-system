using LibraryManagementSystem.WPF.Services;
using LibraryManagementSystem.WPF.ViewModels.Auth;
using LibraryManagementSystem.WPF.ViewModels.Base;

namespace LibraryManagementSystem.WPF.ViewModels.Auth;

public class RoleSelectionViewModel : BaseViewModel
{
    private readonly INavigationService _nav;

    public RoleSelectionViewModel(INavigationService nav) => _nav = nav;

    public RelayCommand SelectUserCommand => new(() => _nav.NavigateTo<UserLoginViewModel>());
    public RelayCommand SelectAdminCommand => new(() => _nav.NavigateTo<AdminLoginViewModel>());
}
