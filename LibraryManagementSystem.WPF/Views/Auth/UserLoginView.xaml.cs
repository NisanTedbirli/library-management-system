using System.Windows.Controls;
using LibraryManagementSystem.WPF.ViewModels.Auth;

namespace LibraryManagementSystem.WPF.Views.Auth;

public partial class UserLoginView : UserControl
{
    public UserLoginView() => InitializeComponent();

    private void PasswordBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is UserLoginViewModel vm)
            vm.Password = PasswordBox.Password;
    }
}
