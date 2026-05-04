using LibraryManagementSystem.WPF.ViewModels.Base;

namespace LibraryManagementSystem.WPF.Services;

public interface INavigationService
{
    void NavigateTo<TViewModel>() where TViewModel : BaseViewModel;
    void NavigateTo<TViewModel>(Action<TViewModel> configure) where TViewModel : BaseViewModel;
}
