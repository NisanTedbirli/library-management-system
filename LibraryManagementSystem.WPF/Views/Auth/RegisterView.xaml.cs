using System.Windows.Controls;
using LibraryManagementSystem.WPF.ViewModels.Auth;

namespace LibraryManagementSystem.WPF.Views.Auth;

public partial class RegisterView : UserControl
{
    public RegisterView() => InitializeComponent();

    private void PasswordBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is RegisterViewModel vm)
            vm.Password = PasswordBox.Password;
    }

    private void PasswordConfirmBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is RegisterViewModel vm)
            vm.PasswordConfirm = PasswordConfirmBox.Password;
    }
}
