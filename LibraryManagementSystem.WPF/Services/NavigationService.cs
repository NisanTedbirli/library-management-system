using LibraryManagementSystem.WPF.ViewModels.Base;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.WPF.Services;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _services;
    private readonly Action<BaseViewModel> _setCurrentViewModel;

    public NavigationService(IServiceProvider services, Action<BaseViewModel> setCurrentViewModel)
    {
        _services = services;
        _setCurrentViewModel = setCurrentViewModel;
    }

    public void NavigateTo<TViewModel>() where TViewModel : BaseViewModel
    {
        var vm = _services.GetRequiredService<TViewModel>();
        _setCurrentViewModel(vm);
    }

    public void NavigateTo<TViewModel>(Action<TViewModel> configure) where TViewModel : BaseViewModel
    {
        var vm = _services.GetRequiredService<TViewModel>();
        configure(vm);
        _setCurrentViewModel(vm);
    }
}
