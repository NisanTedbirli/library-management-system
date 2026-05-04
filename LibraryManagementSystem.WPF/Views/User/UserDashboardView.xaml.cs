using System.Windows.Controls;
using LibraryManagementSystem.WPF.ViewModels.User;

namespace LibraryManagementSystem.WPF.Views.User;

public partial class UserDashboardView : UserControl
{
    public UserDashboardView() => InitializeComponent();

    private void UserControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is UserDashboardViewModel vm)
            vm.LoadCommand.Execute(null);
    }

    private void CurrentPasswordBox_Changed(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is UserDashboardViewModel vm)
            vm.CurrentPassword = ((PasswordBox)sender).Password;
    }

    private void NewPasswordBox_Changed(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is UserDashboardViewModel vm)
            vm.NewPassword = ((PasswordBox)sender).Password;
    }

    private void NewPasswordConfirmBox_Changed(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is UserDashboardViewModel vm)
            vm.NewPasswordConfirm = ((PasswordBox)sender).Password;
    }
}
